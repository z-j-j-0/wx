using Microsoft.AspNetCore.DataProtection;
using StackExchange.Redis;
using Zlink.Model.Services;
using Zlink.ViewModel.Services;
using System.Security.Cryptography.X509Certificates;
using Elsa.Retention.Extensions;
using NodaTime;
using Zlink.ViewModel;
using Quartz;
using Zlink.Web.Filters;
using Quartz.AspNetCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using Senparc.Weixin.RegisterServices;
using Zlink.ViewModel.Message.Tasks;
using Senparc.Weixin.Entities;
using Elsa.Persistence.EntityFramework.Core;

namespace Zlink.Web
{
    public class Startup
    {
        public IConfiguration ConfigRoot { get; }
        public IWebHostEnvironment Env { get; }
        public Startup(IWebHostEnvironment env, IConfiguration config)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            ConfigRoot = config;
            Env = env;
        }


        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            if(Environment.CommandLine.ToLower().Contains(@"\ef.dll")==false)
            {
                services.AddWtmWorkflow(ConfigRoot);
                services.AddRetentionServices(options =>
                {
                    // Bind options from configuration.
                    options.SweepInterval = Duration.FromHours(1);
                    options.BatchSize = 500;
                    // Configure a custom specification filter pipeline that deletes cancelled, faulted and completed workflows.
                    options.ConfigureSpecificationFilter = filter => filter.AddAndSpecification(
                        new WorkflowStatusFilterSpecification(null, ""))
                    ;
                });
            }
            var siteName = ConfigRoot.GetSection("AppSettings").GetValue<string>("SystemName", "SystemName");
            var redisCache = ConfigRoot.GetSection("redis").GetValue<bool>("Enable", false);
            var redisConnection = ConfigRoot.GetSection("redis").GetValue<string>("ConnectionString", "");
            var redisInstanceName = ConfigRoot.GetSection("redis").GetValue<string>("InstanceName", "zlinkticketRedis");
            var redisPkey = ConfigRoot.GetSection("redis").GetValue<string>("RedisPkey", "");
            var redisPkeyPassword = ConfigRoot.GetSection("redis").GetValue<string>("RedisPkeyPassword", "");
            if (redisCache && !string.IsNullOrWhiteSpace(redisConnection))
            {
                if (!string.IsNullOrWhiteSpace(redisPkey))
                {
                    var configurationOptions = ConfigurationOptions.Parse(redisConnection);
                    configurationOptions.CertificateSelection += delegate
                    {
                        var cert = new X509Certificate2(redisPkey, redisPkeyPassword);
                        return cert;
                    };
                    configurationOptions.CertificateValidation += delegate
                    {
                        return true;
                    };
                    var multiplexer = ConnectionMultiplexer.Connect(configurationOptions);
                    services.AddSingleton<IConnectionMultiplexer>(multiplexer);
                    services.AddDataProtection()
                        .SetApplicationName($"zlink_{siteName}")
                        .ProtectKeysWithCertificate(new X509Certificate2(redisPkey, redisPkeyPassword));

                    services.AddStackExchangeRedisCache(option =>
                    {
                        option.Configuration = redisConnection;
                        option.InstanceName = redisInstanceName;
                        option.ConfigurationOptions = configurationOptions;
                    });
                }
                else
                {
                    services.AddStackExchangeRedisCache(option =>
                    {
                        option.Configuration = redisConnection;
                        option.InstanceName = redisInstanceName;
                    });
                    services.AddDataProtection()
                        .SetApplicationName($"zlink_{siteName}")
                        .PersistKeysToStackExchangeRedis(ConnectionMultiplexer.Connect(redisConnection), "zlinkTicketDataProtection-Keys");
                    //.ProtectKeysWithCertificate("zlinkTicket")
                }


                //});
                //services.AddDataProtection()
                //    .SetApplicationName($"zlink_{siteName}")
                //    .PersistKeysToStackExchangeRedis(ConnectionMultiplexer.Connect(redisConnection), "zlinkTicketDataProtection-Keys")
                //    .ProtectKeysWithCertificate(new X509Certificate2(redisPkey, redisPkeyPassword))
                ////.ProtectKeysWithCertificate("zlinkTicket")
                // ;
            }
            else
            {
                services.AddDistributedMemoryCache();
            }
            //盛派 微信配置
            services.AddSenparcWeixinServices(ConfigRoot);
            services.AddWtmSession(3600, ConfigRoot);
            services.AddWtmCrossDomain(ConfigRoot);
            services.AddWtmAuthentication(ConfigRoot);
            services.AddWtmHttpClient(ConfigRoot);
            services.AddWtmSwagger();
            services.AddWtmMultiLanguages(ConfigRoot);

            services.AddMvc(options =>
            {
                options.UseWtmMvcOptions();
                options.Filters.Add(new WeaPasswordCheckAttribute());//弱口令检测
                options.Filters.Add(new DuplicateLoginAtrrubute());//重复登录检测,防止网络抖动的重复提交，同一个用户同一个接口限制1秒一次请求
            })
            .AddJsonOptions(options => {
                options.UseWtmJsonOptions();
                //options.JsonSerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.Strict;
            })
            
            .ConfigureApiBehaviorOptions(options =>
            {
                options.UseWtmApiOptions();
            })
            .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
            .AddWtmDataAnnotationsLocalization(typeof(Program));
            
            services.AddWtmContext(ConfigRoot, (options)=> {
                options.DataPrivileges = DataPrivilegeSettings();
                options.CsSelector = CSSelector;
                options.FileSubDirSelector = SubDirSelector;
                options.ReloadUserFunc = ReloadUser;
            });
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IKVConfService, KVConfService>();

            services.AddQuartz(q =>
            {
                //每天早上8点提醒拜访任务，今天和明天
                q.ScheduleJob<AutoDaiBanTiFyTask>(trigger => trigger
                .WithIdentity($"AutoDaiBanTiFyTask-", "提醒明天待拜访")
                .WithDescription($"提醒明天待拜访自动提醒处理")
                .StartAt(DateBuilder.EvenSecondDate(DateTimeOffset.UtcNow.AddSeconds(20)))
                .WithCronSchedule("0 0 8 * * ? ")
                );
                //q.UseMicrosoftDependencyInjectionJobFactory();
#if DEBUG
                //q.ScheduleJob<DemoTask>(trigger => trigger
                //    .WithIdentity("demoTask", "system")
                //    .WithDescription("测试的调度")
                //    .StartAt(DateTimeOffset.Now.AddSeconds(-10))
                //    .WithSimpleSchedule(c => c.WithRepeatCount(10).WithIntervalInSeconds(10))
                //    );
                //q.ScheduleJob<DemoTask>(trigger => trigger
                //   .WithIdentity("demoTask2", "system2")
                //   .WithDescription("测试的调度")
                //   .StartAt(DateTimeOffset.Now.AddSeconds(-15))
                //   .WithSimpleSchedule(c => c.WithRepeatCount(0))
                //   );
                //q.ScheduleJob<DemoTask>(trigger => trigger
                //   .WithIdentity("demoTask23", "system23")
                //   .WithDescription("测试的调度")
                //   .StartAt(DateTimeOffset.Now.AddSeconds(-20))
                //   .WithSimpleSchedule(c => c.WithRepeatCount(0))
                //   );
                //q.ScheduleJob<DemoTask>(trigger => trigger
                // .WithIdentity("demoTask23112", "system23")
                // .WithDescription("测试的调度")
                // .StartAt(DateTimeOffset.Now.AddSeconds(20))
                // .WithSimpleSchedule(c => c.WithRepeatCount(2).WithIntervalInSeconds(10))
                // );
#endif

            });
            services.AddQuartzServer(options =>
            {
                options.WaitForJobsToComplete = true;
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IOptionsMonitor<Configs> configs)
        {
            IconFontsHelper.GenerateIconFont();

            app.UseExceptionHandler(configs.CurrentValue.ErrorHandler);
            app.UseStaticFiles();
            app.UseWtmStaticFiles();
            app.UseRouting();
            app.UseWtmMultiLanguages();
            app.UseWtmCrossDomain();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();
            app.UseWtmSwagger(false);
            app.UseWtm();
            app.UseHttpActivities();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                   name: "areaRoute",
                   pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

            });
            app.UseWtmContext();
            var senparcWeixinSetting = app.ApplicationServices.GetService<IOptions<SenparcWeixinSetting>>()!.Value;
        }

        /// <summary>
        /// Wtm will call this function to dynamiclly set connection string
        /// 框架会调用这个函数来动态设定每次访问需要链接的数据库
        /// </summary>
        /// <param name="context">ActionContext</param>
        /// <returns>Connection string key name</returns>
        public string CSSelector(ActionExecutingContext context)
        {
            //To override the default logic of choosing connection string,
            //change this function to return different connection string key
            //根据context返回不同的连接字符串的名称
            return null;
        }

        /// <summary>
        /// Set data privileges that system supports
        /// 设置系统支持的数据权限
        /// </summary>
        /// <returns>data privileges list</returns>
        public List<IDataPrivilege> DataPrivilegeSettings()
        {
            List<IDataPrivilege> pris = new List<IDataPrivilege>();
            //Add data privilege to specific type
            //指定哪些模型需要数据权限
            //pris.Add(pris.Add(new DataPrivilegeInfo<FrameworkUser>("系统人员",x=>x.)))
            return pris;
        }

        /// <summary>
        /// Set sub directory of uploaded files
        /// 动态设置上传文件的子目录
        /// </summary>
        /// <param name="fh">IWtmFileHandler</param>
        /// <returns>subdir name</returns>
        public string SubDirSelector(IWtmFileHandler fh)
        {
            return null;
        }

        /// <summary>
        /// Custom Reload user process when cache is not available
        /// 设置自定义的方法重新读取用户信息，这个方法会在用户缓存失效的时候调用
        /// </summary>
        /// <param name="context"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public LoginUserInfo ReloadUser(WTMContext context, string account)
        {
            var user = context.BaseUserQuery.FirstOrDefault(x => x.ITCode == account);
            if (user == null)
            {
                return null;
            }
            LoginUserInfo info = new LoginUserInfo
            {
                ITCode = user.ITCode,
                TenantCode = user.TenantCode,
            };
            info.LoadBasicInfoAsync(context).Wait();
            var authService = context.ServiceProvider.GetService(typeof(ITokenService)) as ITokenService;
            if (authService != null)
            {
                var token = authService.IssueTokenAsync(info).Result;
                info.RemoteToken = token.AccessToken;
            }
            return info;
        }
    }
}

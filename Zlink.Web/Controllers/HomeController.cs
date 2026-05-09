using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using WalkingTec.Mvvm.Core.Auth;
using Zlink.Model.Company;
using Zlink.ViewModel.Company.CustomerVisitsTableVMs;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;
using Zlink.ViewModel.ProjectManager.HomeDaiBanManager;

namespace Zlink.Web.Controllers
{
    public class HomeController : BaseController
    {
        [AllRights]
        public IActionResult Index()
        {
            ViewData["title"] = "WTM";
            return View();
        }

        [AllowAnonymous]
        public IActionResult PIndex()
        {
            return View();
        }

        [AllRights]
        [ActionDescription("FrontPage")]
        public IActionResult FrontPage()
        {
            var list = new List<FrontPageData>();
            Guid? uId = null;
            //在列表上做权限判断，就不用角色来了?，毕竟人少
            if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
            {
                uId = new Guid(Wtm.LoginUserInfo.UserId);
            }
            //待拜访
            if (Wtm.IsAccessable("/company/VisitsTable"))
            {
                var vm = Wtm.CreateVM<CustomerVisitsTableListVM>();
                //在列表上做权限判断，就不用角色来了?，毕竟人少
                if (Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "003" && Wtm.LoginUserInfo.Roles.FirstOrDefault()?.RoleCode != "001")
                {
                    vm.Searcher.UserId = new Guid(Wtm.LoginUserInfo.UserId);
                }
                vm.Searcher.Today = true;
                var count = vm.GetSearchQuery().Count();
                var stus = new FrontPageData { Name = "待拜访", Url = $"#/company/customervisitstable/Index?Today=true", Value = count, Icon = "icon-rate" };//icon-face-smile-fine
                list.Add(stus);
            }
            //待推进
            if (Wtm.IsAccessable("/company/businessopportunity"))
            {
                var vm = Wtm.CreateVM<IndustryOpportunityListVM>();
                //vm.Searcher.UserId = uId;
                vm.Searcher.Flag = 4;
                var count = vm.GetSearchQuery().Count();
                var stus = new FrontPageData { Name = "待推进", Url = $"#/company/businessopportunity/Index?Flag=4", Value = count, Icon = "icon-rate" };//icon-face-smile-fine
                list.Add(stus);
            }
            //待调查机会
            //（待调查）
            if (Wtm.IsAccessable("/company/businessopportunity"))
            {
                var vm = Wtm.CreateVM<IndustryOpportunityListVM>();
                vm.Searcher.Type = ProjectStatic.Objective;
                //vm.Searcher.UserId = uId;
                var count = vm.GetSearchQuery().Count();
                var stus = new FrontPageData { Name = "待调查", Url = $"#/company/businessopportunity/Index?Type=Objective", Value = count, Icon = "icon-rate" };//icon-face-smile-fine
                list.Add(stus);
            }
            //未来机会预计开始时间（前三个月提醒）
            //--机会阶段为未来机会，且预计开始时间在当前时间的3个月内
            if (Wtm.IsAccessable("/company/businessopportunity"))
            {
                var vm = Wtm.CreateVM<IndustryOpportunityListVM>();
                vm.Searcher.Type = ProjectStatic.End;
                vm.Searcher.Flag = 3;
                //vm.Searcher.UserId = uId;
                var count = vm.GetSearchQuery().Count();
                var stus = new FrontPageData { Name = "未来机会", Url = $"#/company/businessopportunity/Index?Type=End&Flag=3", Value = count, Icon = "icon-rate" };//icon-face-smile-fine
                list.Add(stus);
            }
            //未计划机会
            //（可争取、可跟进、可落地这个三个类型的项目，没有做推进记录，或者推进记录已过期的）
            //机会阶段不是待调查和已落地，且没有未执行的推进计划
            if (Wtm.IsAccessable("/company/businessopportunity"))
            {
                var vm = Wtm.CreateVM<IndustryOpportunityListVM>();
                vm.Searcher.Flag = 1;
                //vm.Searcher.UserId = uId;
                var count = vm.GetSearchQuery().Count();
                var stus = new FrontPageData { Name = "未计划", Url = $"#/company/businessopportunity/Index?Flag=1", Value = count, Icon = "icon-rate" };//icon-face-smile-fine
                list.Add(stus);
            }
            ViewBag.Items = list;
            return PartialView();
        }

        public IActionResult GetActionChart()
        {
            var areas = GlobaInfo.AllModule.Select(x => x.Area).Distinct();
            var data = new List<ChartData>();

            foreach (var area in areas)
            {
                var controllers = GlobaInfo.AllModule.Where(x => x.Area == area);
                data.Add(new ChartData
                {
                    Category = "Controllers",
                    Value = controllers.Count(),
                    Series = area?.AreaName ?? "Default"
                });
                data.Add(new ChartData
                {
                    Category = "Actions",
                    Value = controllers.SelectMany(x=>x.Actions).Count(),
                    Series = area?.AreaName ?? "Default"
                });
            }
            var rv = data.ToChartData();
            return Json(rv);
        }

        public IActionResult GetModelChart()
        {
            var models = new List<Type>();

            var pros = Wtm.ConfigInfo.Connections.SelectMany(x => x.DcConstructor.DeclaringType.GetProperties(BindingFlags.Default | BindingFlags.Public | BindingFlags.Instance));
            if (pros != null)
            {
                foreach (var pro in pros)
                {
                    if (pro.PropertyType.IsGeneric(typeof(DbSet<>)))
                    {
                        models.Add(pro.PropertyType.GetGenericArguments()[0]);
                    }
                }
            }
            var data = new List<ChartData>();

            foreach (var m in models)
            {
                data.Add(new ChartData
                {
                    Value = m.GetProperties().Count(),
                    Category = m.GetPropertyDisplayName(),
                    Series = "Model"
                }) ;
            }
            var rv = data.ToChartData();
            return Json(rv);
        }

        public IActionResult GetSampleChart()
        {
            var data = new List<ChartData>();
            Random r = new Random();
            int maxi = r.Next(3, 10);
            int maxy = r.Next(3, 10);
            for (int i = 0; i < maxi; i++)
            {
                for (int j = 0; j < maxy; j++)
                {
                    data.Add(new ChartData
                    {
                        Category = "x" + i,
                        Value = r.Next(100, 1000),
                        ValueX = r.Next(200, 2000),
                        Series = "y" + j,
                        Addition = r.Next(100, 1000),

                    });
                }
            }
            var rv = data.ToChartData();
            return Json(rv);
        }


        [AllRights]
        [ActionDescription("Layout")]
        public IActionResult Layout()
        {
            ViewData["debug"] = Wtm.ConfigInfo.IsQuickDebug;
            return PartialView();
        }

        [AllRights]
        public IActionResult UserInfo()
        {
            if (HttpContext.Request.Cookies.TryGetValue(CookieAuthenticationDefaults.CookiePrefix + AuthConstants.CookieAuthName, out string cookieValue))
            {
                var protectedData = Base64UrlTextEncoder.Decode(cookieValue);
                var dataProtectionProvider = HttpContext.RequestServices.GetRequiredService<IDataProtectionProvider>();
                var _dataProtector = dataProtectionProvider
                                        .CreateProtector(
                                            "Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationMiddleware",
                                            CookieAuthenticationDefaults.AuthenticationScheme,
                                            "v2");
                var unprotectedData = _dataProtector.Unprotect(protectedData);

                string cookieData = Encoding.UTF8.GetString(unprotectedData);
                return JsonMore(cookieData);
            }
            else
                return JsonMore("No Data");
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 3600)]
        public Github GetGithubInfo()
        {
            var rv = Wtm.ReadFromCache<Github>("githubinfo", () =>
            {
                var s = Wtm.CallAPI<Github>("github", "repos/dotnetcore/wtm", 60).Result;
                return s.Data;
            }, 1800);

            return rv;
        }

        public class Github
        {
            public int stargazers_count { get; set; }
            public int forks_count { get; set; }
            public int subscribers_count { get; set; }
            public int open_issues_count { get; set; }
        }
        public class FrontPageData
        {
            public string Name { get; set; }
            public string Url { get; set; }
            public decimal Value { get; set; }
            public string Icon { get; set; } = "dingdan";
        }
    }

}

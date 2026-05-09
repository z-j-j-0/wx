using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using WalkingTec.Mvvm.Core;
using Zlink.Model.Accounts;
using Zlink.Model.Contents;
using Zlink.Model.Payment;
using Zlink.Model;
using Zlink.Model.Account;
using System;
using System.Collections.Generic;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Core.Support.Json;
using Zlink.Model.Company;
using Zlink.Model.Activity;
using ModelActivity = Zlink.Model.Activity.Activity;

namespace Zlink.Web.DataAccess
{
    public class DataContext : FrameworkContext
    {
        public DbSet<FrameworkUser> FrameworkUsers { get; set; }
        public DbSet<KVConf> KVConfs { get; set; }
        public DbSet<MemberUser> MemberUsers { get; set; }

        public DbSet<Content> Contents { get; set; }
        public DbSet<ContentCategory> ContentCategories { get; set; }
        public DbSet<PaymentLog> PaymentLogs { get; set; }
        public DbSet<Oauth> Oauths { get; set; }

        public DbSet<Likes> Likes { get; set; }
        public DbSet<Comments> Comments { get; set; }
        public DbSet<WorkflowDemo> WorkflowDemos { get; set; }
        /// <summary>
        /// 行业机会
        /// </summary>
        public DbSet<IndustryOpportunity> IndustryOpportunitys { get; set; }
        public DbSet<IndustryOpportunityLog> IndustryOpportunityLogs { get; set; }
        /// <summary>
        /// 客户管理表
        /// </summary>
        public DbSet<CustomerTable> CustomerTables { get; set; }
        /// <summary>
        /// 拜访管理表
        /// </summary>
        public DbSet<VisitsTable> VisitsTables { get; set; }
        /// <summary>
        /// 单位表
        /// </summary>
        public DbSet<CompanyInfo> CompanyInfos { get; set; }
        /// <summary>
        /// 客户管理留痕表
        /// </summary>
        public DbSet<CustomerHistoryData> CustomerHistoryDatas { get; set; }
        /// <summary>
        /// 活动信息表
        /// </summary>
        public DbSet<ModelActivity> Activities { get; set; }
        public DbSet<ActivityFile> ActivityFiles { get; set; }
        public DbSet<ActivityGrabRecord> ActivityGrabRecords { get; set; }
        public DbSet<ActivityFavorite> ActivityFavorites { get; set; }

        public DataContext(CS cs)
             : base(cs)
        {
        }

        public DataContext(string cs, DBTypeEnum dbtype)
            : base(cs, dbtype)
        {
        }

        public DataContext(string cs, DBTypeEnum dbtype, string version = null)
            : base(cs, dbtype, version)
        {
        }

        
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FrameworkUserBase>(x =>
            {
                x.HasIndex(cx => new { cx.ITCode, cx.TenantCode }).IsUnique();
            });
            modelBuilder.Entity<KVConf>(x =>
            {
                x.HasIndex(cx => new { cx.Key, cx.Group }).IsUnique();
            });
            modelBuilder.Entity<Oauth>(x =>
            {
                x.HasIndex(cx => new { cx.Source, cx.OpenId }).IsUnique();
            });
            base.OnModelCreating(modelBuilder);
        }

        public override async Task<bool> DataInit(object allModules, bool IsSpa)
        {
            var state = await base.DataInit(allModules, IsSpa);
            bool emptydb = false;
            try
            {
                emptydb = Set<FrameworkUser>().Count() == 0 && Set<FrameworkUserRole>().Count() == 0;
            }
            catch { }
            if (state == true || emptydb == true)
            {
                //when state is true, means it's the first time EF create database, do data init here
                //当state是true的时候，表示这是第一次创建数据库，可以在这里进行数据初始化
                var user = new FrameworkUser
                {
                    ITCode = "admin",
                    Password = Utils.GetMD5String("000000"),
                    IsValid = true,
                    Name = "Admin"
                };

                var userrole = new FrameworkUserRole
                {
                    UserCode = user.ITCode,
                    RoleCode = "001"
                };
                
                Set<FrameworkUser>().Add(user);
                Set<FrameworkUserRole>().Add(userrole);
                await SaveChangesAsync();
            }
            try
            {
                emptydb = emptydb && Set<FrameworkMenu>().Count() == 0;
            }
            catch { emptydb = true; }

            if (emptydb == true)
            {
                var AllModules = allModules as List<SimpleModule>;
                var roles = new FrameworkRole[]
                {
                    new FrameworkRole{ ID = Guid.NewGuid(), RoleCode = "001", RoleName = CoreProgram._localizer?["Sys.Admin"], TenantCode=TenantCode},
                    new FrameworkRole{ ID = Guid.NewGuid(), RoleCode = "002", RoleName = CoreProgram._localizer?["_Admin.User"], TenantCode=TenantCode},
                    new FrameworkRole{ ID = Guid.NewGuid(), RoleCode = "003", RoleName = "领导", TenantCode=TenantCode},
                };

                var adminRole = roles[0];
                if (Set<FrameworkMenu>().Any() == false && TenantCode == null)
                {
                    var systemManagement = GetFolderMenu("SystemManagement");
                    var logList = IsSpa ? GetMenu2(AllModules, "ActionLog", "MenuKey.ActionLog", 1) : GetMenu(AllModules, "_Admin", "ActionLog", "Index", "MenuKey.ActionLog", 1);
                    var userList = IsSpa ? GetMenu2(AllModules, "FrameworkUser", "MenuKey.UserManagement", 2) : GetMenu(AllModules, "_Admin", "FrameworkUser", "Index", "MenuKey.UserManagement", 2);
                    var roleList = IsSpa ? GetMenu2(AllModules, "FrameworkRole", "MenuKey.RoleManagement", 3) : GetMenu(AllModules, "_Admin", "FrameworkRole", "Index", "MenuKey.RoleManagement", 3);
                    var groupList = IsSpa ? GetMenu2(AllModules, "FrameworkGroup", "MenuKey.GroupManagement", 4) : GetMenu(AllModules, "_Admin", "FrameworkGroup", "Index", "MenuKey.GroupManagement", 4);
                    var menuList = IsSpa ? GetMenu2(AllModules, "FrameworkMenu", "MenuKey.MenuMangement", 5) : GetMenu(AllModules, "_Admin", "FrameworkMenu", "Index", "MenuKey.MenuMangement", 5);
                    var dpList = IsSpa ? GetMenu2(AllModules, "DataPrivilege", "MenuKey.DataPrivilege", 6) : GetMenu(AllModules, "_Admin", "DataPrivilege", "Index", "MenuKey.DataPrivilege", 6);
                    var tenantList = IsSpa ? GetMenu2(AllModules, "FrameworkTenant", "MenuKey.FrameworkTenant", 6) : GetMenu(AllModules, "_Admin", "FrameworkTenant", "Index", "MenuKey.FrameworkTenant", 7);
                    if (logList != null)
                    {
                        var menus = new FrameworkMenu[] { logList, userList, roleList, groupList, menuList, dpList, tenantList };
                        foreach (var item in menus)
                        {
                            if (item != null)
                            {
                                systemManagement.Children.Add(item);
                            }
                        }
                        systemManagement.Children.Add(GetMenu(AllModules, "_Admin", "Workflow", "Index", "MenuKey.Workflow", 8));
                        systemManagement.Children.Add(GetMenu(AllModules,null, "SystemConfig", "Index", "参数设置", 9));
                        Set<FrameworkMenu>().Add(systemManagement);
                        Set<FunctionPrivilege>().AddRange(systemManagement.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "001", MenuItemId = x.ID, Allowed = true }));

                        if (IsSpa == false)
                        {
                            systemManagement.Icon = "layui-icon layui-icon-set";
                            logList?.SetPropertyValue("Icon", "layui-icon layui-icon-form");
                            userList?.SetPropertyValue("Icon", "layui-icon layui-icon-friends");
                            roleList?.SetPropertyValue("Icon", "layui-icon layui-icon-user");
                            groupList?.SetPropertyValue("Icon", "layui-icon layui-icon-group");
                            menuList?.SetPropertyValue("Icon", "layui-icon layui-icon-menu-fill");
                            dpList?.SetPropertyValue("Icon", "layui-icon layui-icon-auz");
                            tenantList?.SetPropertyValue("Icon", " layui-icon layui-icon-share");

                            var apifolder = GetFolderMenu("Api");
                            apifolder.ShowOnMenu = false;
                            apifolder.DisplayOrder = 100;
                            var logList2 = GetMenu2(AllModules, "ActionLog", "MenuKey.ActionLog", 1);
                            var userList2 = GetMenu2(AllModules, "FrameworkUser", "MenuKey.UserManagement", 2);
                            var roleList2 = GetMenu2(AllModules, "FrameworkRole", "MenuKey.RoleManagement", 3);
                            var groupList2 = GetMenu2(AllModules, "FrameworkGroup", "MenuKey.GroupManagement", 4);
                            var menuList2 = GetMenu2(AllModules, "FrameworkMenu", "MenuKey.MenuMangement", 5);
                            var dpList2 = GetMenu2(AllModules, "DataPrivilege", "MenuKey.DataPrivilege", 6);
                            var tenantList2 = GetMenu2(AllModules, "FrameworkTenant", "MenuKey.FrameworkTenant", 7);
                            var apis = new FrameworkMenu[] { logList2, userList2, roleList2, groupList2, menuList2, dpList2, tenantList2 };
                            //apis.ToList().ForEach(x => { x.ShowOnMenu = false;x.PageName += $"({Program._localizer["BuildinApi"]})"; });
                            foreach (var item in apis)
                            {
                                if (item != null)
                                {
                                    item.ModuleName += "Api";
                                    item.ShowOnMenu = false;
                                    apifolder.Children.Add(item);

                                }
                            }
                            Set<FrameworkMenu>().Add(apifolder);
                            Set<FunctionPrivilege>().AddRange(apifolder.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "001", MenuItemId = x.ID, Allowed = true }));
                        }
                        else
                        {
                            systemManagement.Icon = " _wtmicon _wtmicon-icon_shezhi";
                            logList?.SetPropertyValue("Icon", " _wtmicon _wtmicon-chaxun");
                            userList?.SetPropertyValue("Icon", " _wtmicon _wtmicon-zhanghaoquanxianguanli");
                            roleList?.SetPropertyValue("Icon", " _wtmicon _wtmicon-quanxianshenpi");
                            groupList?.SetPropertyValue("Icon", " _wtmicon _wtmicon-zuzhiqunzu");
                            menuList?.SetPropertyValue("Icon", " _wtmicon _wtmicon--lumingpai");
                            dpList?.SetPropertyValue("Icon", " _wtmicon _wtmicon-anquan");
                            tenantList?.SetPropertyValue("Icon", " _wtmicon _wtmicon-fenxiangfangshi");
                        }
                    }
                
                    var payments=GetFolderMenu("Payments");
                    payments.PageName = "支付管理";
                    payments.Icon = "_wtmicon _wtmicon--lumingpai";
                    payments.Children.Add(GetMenu(AllModules, "payment", "PaymentLog","Index","付款单据",1));
                    Set<FrameworkMenu>().Add(payments);
                    Set<FunctionPrivilege>().AddRange(payments.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "001", MenuItemId = x.ID, Allowed = true }));
                    var account = GetFolderMenu("account");
                    account.PageName = "会员管理";
                    account.Icon = "_wtmicon _wtmicon--lumingpai";
                    account.Children.Add(GetMenu(AllModules, "account", "MemberUser", "Index", "会员列表", 1));
                    account.Children.Add(GetMenu(AllModules, "account", "Oauth", "Index", "第三方授权", 1));
                    Set<FrameworkMenu>().Add(account);
                    Set<FunctionPrivilege>().AddRange(account.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "001", MenuItemId = x.ID, Allowed = true }));

                    var contents =GetFolderMenu("contents");
                    contents.PageName = "资讯管理";
                    contents.Icon = "_wtmicon _wtmicon--lumingpai";
                    contents.Children.Add(GetMenu(AllModules, "content", "ContentCategory", "Index", "资讯分类", 1));
                    contents.Children.Add(GetMenu(AllModules, "content", "Content", "Index", "资讯列表", 1));
                    Set<FrameworkMenu>().Add(contents);
                    Set<FunctionPrivilege>().AddRange(contents.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "001", MenuItemId = x.ID, Allowed = true }));

                    var workflows = GetFolderMenu("workflows");
                    workflows.PageName = "审批演示";
                    workflows.Icon = "_wtmicon _wtmicon--lumingpai";
                    workflows.Children.Add(GetMenu(AllModules, "demo", "WorkflowDemo", "Index", "请假管理", 1));
                    Set<FrameworkMenu>().Add(workflows);

                    Set<FunctionPrivilege>().AddRange(workflows.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "001", MenuItemId = x.ID, Allowed = true }));
                    //客户管理
                    var customers = GetFolderMenu("Company");
                    customers.PageName = "客户管理";
                    customers.Icon = "_wtmicon _wtmicon--lumingpai";
                    customers.Children.Add(GetMenu(AllModules, "Company", "CompanyInfo", "Index", "单位列表", 1));
                    customers.Children.Add(GetMenu(AllModules, "Company", "CustomerTable", "Index", "客户列表", 2));
                    customers.Children.Add(GetMenu(AllModules, "Company", "CustomerVisitsTable", "Index", "拜访客户列表", 3, false));
                    customers.Children.Add(GetMenu(AllModules, "Company", "VisitsTable", "Index", "拜访列表", 4));//隐藏形式，不然拜访列表会没有权限的
                    Set<FrameworkMenu>().Add(customers);
                    Set<FunctionPrivilege>().AddRange(customers.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "001", MenuItemId = x.ID, Allowed = true }));
                    Set<FunctionPrivilege>().AddRange(customers.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "002", MenuItemId = x.ID, Allowed = true }));
                    Set<FunctionPrivilege>().AddRange(customers.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "003", MenuItemId = x.ID, Allowed = true }));
                    //机会管理
                    var companys = GetFolderMenu("Company");
                    companys.PageName = "机会管理";
                    companys.Icon = "_wtmicon _wtmicon--lumingpai";
                    companys.Children.Add(GetMenu(AllModules, "Company", "BusinessOpportunity", "Index", "机会列表", 12));
                    companys.Children.Add(GetMenu(AllModules, "Company", "IndustryOpportunityLog", "Index", "推进记录", 13));
                    Set<FrameworkMenu>().Add(companys);

                    Set<FunctionPrivilege>().AddRange(companys.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "001", MenuItemId = x.ID, Allowed = true }));
                    Set<FunctionPrivilege>().AddRange(companys.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "002", MenuItemId = x.ID, Allowed = true }));
                    Set<FunctionPrivilege>().AddRange(companys.FlatTree().Select(x => new FunctionPrivilege { RoleCode = "003", MenuItemId = x.ID, Allowed = true }));
                }
                Set<FrameworkRole>().AddRange(roles);
                await SaveChangesAsync();
            }
            return state;
        }

        private FrameworkMenu GetFolderMenu(string FolderText, bool isShowOnMenu = true, bool isInherite = false)
        {
            FrameworkMenu menu = new FrameworkMenu
            {
                PageName = "MenuKey." + FolderText,
                Children = new List<FrameworkMenu>(),
                ShowOnMenu = isShowOnMenu,
                IsInside = true,
                FolderOnly = true,
                IsPublic = false,
                TenantAllowed = true,
                DisplayOrder = 1
            };
            return menu;
        }

        private FrameworkMenu GetMenu(List<SimpleModule> allModules, string areaName, string controllerName, string actionName, string pageKey, int displayOrder, bool ShowOnMenu = true)
        {
            var acts = allModules.Where(x => x.ClassName == controllerName && (areaName == null || x.Area?.Prefix?.ToLower() == areaName.ToLower())).SelectMany(x => x.Actions).ToList();
            var act = acts.Where(x => x.MethodName == actionName).SingleOrDefault();
            var rest = acts.Where(x => x.MethodName != actionName && x.IgnorePrivillege == false).ToList();
            bool allowtenant = controllerName != "FrameworkMenu";
            FrameworkMenu menu = GetMenuFromAction(act, true, displayOrder, allowtenant);
            if (act?.Module?.IsApi == true)
            {
                menu.ModuleName += "Api";
            }
            if (menu != null)
            {
                menu.PageName = pageKey;
                menu.ShowOnMenu = ShowOnMenu;//设置可以隐藏菜单
                for (int i = 0; i < rest.Count; i++)
                {
                    if (rest[i] != null)
                    {
                        var sub = GetMenuFromAction(rest[i], false, (i + 1), allowtenant);
                        sub.PageName = pageKey;
                        if (rest[i].Module.IsApi == true)
                        {
                            sub.ModuleName += "Api";
                        }
                        menu.Children.Add(sub);
                    }
                }
            }
            return menu;
        }

        private FrameworkMenu GetMenu2(List<SimpleModule> allModules, string controllerName, string pageKey, int displayOrder)
        {
            bool allowtenant = controllerName != "FrameworkMenu";
            var acts = allModules.Where(x => (x.FullName == $"WalkingTec.Mvvm.Admin.Api,{controllerName}") && x.IsApi == true).SelectMany(x => x.Actions).ToList();
            var rest = acts.Where(x => x.IgnorePrivillege == false).ToList();
            SimpleAction act = null;
            if (acts.Count > 0)
            {
                act = acts[0];
            }
            FrameworkMenu menu = GetMenuFromAction(act, true, displayOrder, allowtenant);
            if (menu != null)
            {
                menu.PageName = pageKey;
                menu.Url = "/" + acts[0].Module.ClassName.ToLower();
                menu.ActionName = "MainPage";
                menu.ClassName = acts[0].Module.FullName;
                menu.MethodName = null;
                for (int i = 0; i < rest.Count; i++)
                {
                    if (rest[i] != null)
                    {
                        var sub = GetMenuFromAction(rest[i], false, (i + 1), allowtenant);
                        sub.PageName = pageKey;
                        menu.Children.Add(sub);
                    }
                }
            }
            return menu;
        }

        private FrameworkMenu GetMenuFromAction(SimpleAction act, bool isMainLink, int displayOrder = 1, bool allowtenant = true)
        {
            if (act == null)
            {
                return null;
            }
            FrameworkMenu menu = new FrameworkMenu
            {
                //ActionId = act.ID,
                //ModuleId = act.ModuleId,
                ClassName = act.Module.FullName,
                MethodName = act.MethodName,
                Url = act.Url,
                ShowOnMenu = isMainLink,
                FolderOnly = false,
                Children = new List<FrameworkMenu>(),
                IsPublic = false,
                IsInside = true,
                DisplayOrder = displayOrder,
                TenantAllowed = allowtenant
            };
            if (isMainLink)
            {
                menu.ModuleName = act.Module.ModuleName;
                menu.ActionName = act.ActionDes?.Description ?? act.ActionName;
                menu.MethodName = null;
            }
            else
            {
                menu.ModuleName = act.Module.ModuleName;
                menu.ActionName = act.ActionDes?.Description ?? act.ActionName;
            }
            return menu;
        }

    }

    /// <summary>
    /// DesignTimeFactory for EF Migration, use your full connection string,
    /// EF will find this class and use the connection defined here to run Add-Migration and Update-Database
    /// </summary>
    public class DataContextFactory : IDesignTimeDbContextFactory<DataContext>
    {
        public DataContext CreateDbContext(string[] args)
        {
            return new DataContext("Server=127.0.0.1;userid=root;password=asdasd;database=zlink_xunchi5;CharSet=utf8;", DBTypeEnum.MySql);
            //return new DataContext("Server=192.168.0.16;userid=root;password=<**wV_gp3km;database=zlink_xunchi;CharSet=utf8;", DBTypeEnum.MySql);
        }
    }

}

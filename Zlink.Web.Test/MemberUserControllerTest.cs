using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.account.Controllers;
using Zlink.ViewModel.account.MemberUserVMs;
using Zlink.Model.Accounts;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class MemberUserControllerTest
    {
        private MemberUserController _controller;
        private string _seed;

        public MemberUserControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<MemberUserController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as MemberUserListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(MemberUserVM));

            MemberUserVM vm = rv.Model as MemberUserVM;
            MemberUser v = new MemberUser();
			
            v.Points = 69;
            v.Balance = 21;
            v.CommissionAmount = 6;
            v.GiveBalance = 86;
            v.PayPassword = "tnE4hsd";
            v.NickName = "UIKDCCSrRNsj8PCt";
            v.Src = "M2wNp6";
            v.ITCode = "v";
            v.Password = "r0";
            v.Name = "rEb";
            v.IsValid = true;
            v.PhotoId = AddFileAttachment();
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<MemberUser>().Find(v.ID);
				
                Assert.AreEqual(data.Points, 69);
                Assert.AreEqual(data.Balance, 21);
                Assert.AreEqual(data.CommissionAmount, 6);
                Assert.AreEqual(data.GiveBalance, 86);
                Assert.AreEqual(data.PayPassword, "tnE4hsd");
                Assert.AreEqual(data.NickName, "UIKDCCSrRNsj8PCt");
                Assert.AreEqual(data.Src, "M2wNp6");
                Assert.AreEqual(data.ITCode, "v");
                Assert.AreEqual(data.Password, "r0");
                Assert.AreEqual(data.Name, "rEb");
                Assert.AreEqual(data.IsValid, true);
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            MemberUser v = new MemberUser();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.Points = 69;
                v.Balance = 21;
                v.CommissionAmount = 6;
                v.GiveBalance = 86;
                v.PayPassword = "tnE4hsd";
                v.NickName = "UIKDCCSrRNsj8PCt";
                v.Src = "M2wNp6";
                v.ITCode = "v";
                v.Password = "r0";
                v.Name = "rEb";
                v.IsValid = true;
                v.PhotoId = AddFileAttachment();
                context.Set<MemberUser>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(MemberUserVM));

            MemberUserVM vm = rv.Model as MemberUserVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new MemberUser();
            v.ID = vm.Entity.ID;
       		
            v.Points = 2;
            v.Balance = 26;
            v.CommissionAmount = 50;
            v.GiveBalance = 17;
            v.PayPassword = "7ROs8W0GbA";
            v.NickName = "e3swp";
            v.Src = "ca5pm";
            v.ITCode = "e3NGgt9AGzZh6i8G2y3H6W4get5kZZoyX2JOMov";
            v.Password = "91Tjp3ZGtEJQuVnKePtL0p3zNh";
            v.Name = "a0MaGo4soM1iOQLxtZXXhZIpKKL3I9Gmdczgd4Y4BxdNmeX";
            v.IsValid = false;
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.Points", "");
            vm.FC.Add("Entity.Balance", "");
            vm.FC.Add("Entity.CommissionAmount", "");
            vm.FC.Add("Entity.GiveBalance", "");
            vm.FC.Add("Entity.PayPassword", "");
            vm.FC.Add("Entity.NickName", "");
            vm.FC.Add("Entity.Src", "");
            vm.FC.Add("Entity.ITCode", "");
            vm.FC.Add("Entity.Password", "");
            vm.FC.Add("Entity.Name", "");
            vm.FC.Add("Entity.IsValid", "");
            vm.FC.Add("Entity.PhotoId", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<MemberUser>().Find(v.ID);
 				
                Assert.AreEqual(data.Points, 2);
                Assert.AreEqual(data.Balance, 26);
                Assert.AreEqual(data.CommissionAmount, 50);
                Assert.AreEqual(data.GiveBalance, 17);
                Assert.AreEqual(data.PayPassword, "7ROs8W0GbA");
                Assert.AreEqual(data.NickName, "e3swp");
                Assert.AreEqual(data.Src, "ca5pm");
                Assert.AreEqual(data.ITCode, "e3NGgt9AGzZh6i8G2y3H6W4get5kZZoyX2JOMov");
                Assert.AreEqual(data.Password, "91Tjp3ZGtEJQuVnKePtL0p3zNh");
                Assert.AreEqual(data.Name, "a0MaGo4soM1iOQLxtZXXhZIpKKL3I9Gmdczgd4Y4BxdNmeX");
                Assert.AreEqual(data.IsValid, false);
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            MemberUser v = new MemberUser();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.Points = 69;
                v.Balance = 21;
                v.CommissionAmount = 6;
                v.GiveBalance = 86;
                v.PayPassword = "tnE4hsd";
                v.NickName = "UIKDCCSrRNsj8PCt";
                v.Src = "M2wNp6";
                v.ITCode = "v";
                v.Password = "r0";
                v.Name = "rEb";
                v.IsValid = true;
                v.PhotoId = AddFileAttachment();
                context.Set<MemberUser>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(MemberUserVM));

            MemberUserVM vm = rv.Model as MemberUserVM;
            v = new MemberUser();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<MemberUser>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            MemberUser v = new MemberUser();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.Points = 69;
                v.Balance = 21;
                v.CommissionAmount = 6;
                v.GiveBalance = 86;
                v.PayPassword = "tnE4hsd";
                v.NickName = "UIKDCCSrRNsj8PCt";
                v.Src = "M2wNp6";
                v.ITCode = "v";
                v.Password = "r0";
                v.Name = "rEb";
                v.IsValid = true;
                v.PhotoId = AddFileAttachment();
                context.Set<MemberUser>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            MemberUser v1 = new MemberUser();
            MemberUser v2 = new MemberUser();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Points = 69;
                v1.Balance = 21;
                v1.CommissionAmount = 6;
                v1.GiveBalance = 86;
                v1.PayPassword = "tnE4hsd";
                v1.NickName = "UIKDCCSrRNsj8PCt";
                v1.Src = "M2wNp6";
                v1.ITCode = "v";
                v1.Password = "r0";
                v1.Name = "rEb";
                v1.IsValid = true;
                v1.PhotoId = AddFileAttachment();
                v2.Points = 2;
                v2.Balance = 26;
                v2.CommissionAmount = 50;
                v2.GiveBalance = 17;
                v2.PayPassword = "7ROs8W0GbA";
                v2.NickName = "e3swp";
                v2.Src = "ca5pm";
                v2.ITCode = "e3NGgt9AGzZh6i8G2y3H6W4get5kZZoyX2JOMov";
                v2.Password = "91Tjp3ZGtEJQuVnKePtL0p3zNh";
                v2.Name = "a0MaGo4soM1iOQLxtZXXhZIpKKL3I9Gmdczgd4Y4BxdNmeX";
                v2.IsValid = false;
                v2.PhotoId = v1.PhotoId; 
                context.Set<MemberUser>().Add(v1);
                context.Set<MemberUser>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(MemberUserBatchVM));

            MemberUserBatchVM vm = rv.Model as MemberUserBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<MemberUser>().Find(v1.ID);
                var data2 = context.Set<MemberUser>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            MemberUser v1 = new MemberUser();
            MemberUser v2 = new MemberUser();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Points = 69;
                v1.Balance = 21;
                v1.CommissionAmount = 6;
                v1.GiveBalance = 86;
                v1.PayPassword = "tnE4hsd";
                v1.NickName = "UIKDCCSrRNsj8PCt";
                v1.Src = "M2wNp6";
                v1.ITCode = "v";
                v1.Password = "r0";
                v1.Name = "rEb";
                v1.IsValid = true;
                v1.PhotoId = AddFileAttachment();
                v2.Points = 2;
                v2.Balance = 26;
                v2.CommissionAmount = 50;
                v2.GiveBalance = 17;
                v2.PayPassword = "7ROs8W0GbA";
                v2.NickName = "e3swp";
                v2.Src = "ca5pm";
                v2.ITCode = "e3NGgt9AGzZh6i8G2y3H6W4get5kZZoyX2JOMov";
                v2.Password = "91Tjp3ZGtEJQuVnKePtL0p3zNh";
                v2.Name = "a0MaGo4soM1iOQLxtZXXhZIpKKL3I9Gmdczgd4Y4BxdNmeX";
                v2.IsValid = false;
                v2.PhotoId = v1.PhotoId; 
                context.Set<MemberUser>().Add(v1);
                context.Set<MemberUser>().Add(v2);
                context.SaveChanges();
            }
            //20240415没有这个方法，可能代码没提交上来
            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(MemberUserBatchVM));

            MemberUserBatchVM vm = rv.Model as MemberUserBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            //20240415没有这个方法，可能代码没提交上来
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<MemberUser>().Find(v1.ID);
                var data2 = context.Set<MemberUser>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as MemberUserListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }

        private Guid AddFileAttachment()
        {
            FileAttachment v = new FileAttachment();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.FileName = "nuEQGz2L1Zrd4depMKf";
                v.FileExt = "g";
                v.Path = "2lYhgKrC639BLt69P";
                v.Length = 36;
                v.UploadTime = DateTime.Parse("2022-07-25 16:00:07");
                v.SaveMode = "HdQq1A";
                v.ExtraInfo = "7I98TQpxuns";
                v.HandlerInfo = "sMRw2tMgeb";
                context.Set<FileAttachment>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }


    }
}

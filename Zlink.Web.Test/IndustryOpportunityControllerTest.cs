using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.Company.Controllers;
using Zlink.ViewModel.Company.IndustryOpportunityVMs;
using Zlink.Model.Company;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class IndustryOpportunityControllerTest
    {
        private IndustryOpportunityController _controller;
        private string _seed;

        public IndustryOpportunityControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<IndustryOpportunityController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as IndustryOpportunityListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityVM));

            IndustryOpportunityVM vm = rv.Model as IndustryOpportunityVM;
            IndustryOpportunity v = new IndustryOpportunity();
			
            v.Name = "ZzwoBOlF03pZd1vkmd9aAt20knaQyJ89OGtBzqKlw8skdid34mwqgYO0M9Am9wwK5aM6aaB628F6WZeMH6WvsZw9x41Q5TlFtJySacmiSWuEyQa7q4i0dIZLs9L1og2jyXYRjxp2KmDCTh93kT6L4vBc1TnxXQO4ILc06BqRUBcd8zUYjwMyG5KR4YXjOuX6da0UpwdsyIEQI9uvL7Y7L";
            v.Type = Zlink.Model.Company.ProjectTypes.Objective;
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<IndustryOpportunity>().Find(v.ID);
				
                Assert.AreEqual(data.Name, "ZzwoBOlF03pZd1vkmd9aAt20knaQyJ89OGtBzqKlw8skdid34mwqgYO0M9Am9wwK5aM6aaB628F6WZeMH6WvsZw9x41Q5TlFtJySacmiSWuEyQa7q4i0dIZLs9L1og2jyXYRjxp2KmDCTh93kT6L4vBc1TnxXQO4ILc06BqRUBcd8zUYjwMyG5KR4YXjOuX6da0UpwdsyIEQI9uvL7Y7L");
                Assert.AreEqual(data.Type, Zlink.Model.Company.ProjectTypes.Objective);
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            IndustryOpportunity v = new IndustryOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.Name = "ZzwoBOlF03pZd1vkmd9aAt20knaQyJ89OGtBzqKlw8skdid34mwqgYO0M9Am9wwK5aM6aaB628F6WZeMH6WvsZw9x41Q5TlFtJySacmiSWuEyQa7q4i0dIZLs9L1og2jyXYRjxp2KmDCTh93kT6L4vBc1TnxXQO4ILc06BqRUBcd8zUYjwMyG5KR4YXjOuX6da0UpwdsyIEQI9uvL7Y7L";
                v.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<IndustryOpportunity>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityVM));

            IndustryOpportunityVM vm = rv.Model as IndustryOpportunityVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new IndustryOpportunity();
            v.ID = vm.Entity.ID;
       		
            v.Name = "oMAhEQGrp2NMRoiCQsItputS6oLzsYdi3qEZf5AljmBSKkXsE0APE6GQcPSHoc5mgualiwTikRizSCFlzOvOv1O0PWalb";
            v.Type = Zlink.Model.Company.ProjectTypes.Objective;
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.Name", "");
            vm.FC.Add("Entity.Type", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<IndustryOpportunity>().Find(v.ID);
 				
                Assert.AreEqual(data.Name, "oMAhEQGrp2NMRoiCQsItputS6oLzsYdi3qEZf5AljmBSKkXsE0APE6GQcPSHoc5mgualiwTikRizSCFlzOvOv1O0PWalb");
                Assert.AreEqual(data.Type, Zlink.Model.Company.ProjectTypes.Objective);
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            IndustryOpportunity v = new IndustryOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.Name = "ZzwoBOlF03pZd1vkmd9aAt20knaQyJ89OGtBzqKlw8skdid34mwqgYO0M9Am9wwK5aM6aaB628F6WZeMH6WvsZw9x41Q5TlFtJySacmiSWuEyQa7q4i0dIZLs9L1og2jyXYRjxp2KmDCTh93kT6L4vBc1TnxXQO4ILc06BqRUBcd8zUYjwMyG5KR4YXjOuX6da0UpwdsyIEQI9uvL7Y7L";
                v.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<IndustryOpportunity>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityVM));

            IndustryOpportunityVM vm = rv.Model as IndustryOpportunityVM;
            v = new IndustryOpportunity();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<IndustryOpportunity>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            IndustryOpportunity v = new IndustryOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.Name = "ZzwoBOlF03pZd1vkmd9aAt20knaQyJ89OGtBzqKlw8skdid34mwqgYO0M9Am9wwK5aM6aaB628F6WZeMH6WvsZw9x41Q5TlFtJySacmiSWuEyQa7q4i0dIZLs9L1og2jyXYRjxp2KmDCTh93kT6L4vBc1TnxXQO4ILc06BqRUBcd8zUYjwMyG5KR4YXjOuX6da0UpwdsyIEQI9uvL7Y7L";
                v.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<IndustryOpportunity>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            IndustryOpportunity v1 = new IndustryOpportunity();
            IndustryOpportunity v2 = new IndustryOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Name = "ZzwoBOlF03pZd1vkmd9aAt20knaQyJ89OGtBzqKlw8skdid34mwqgYO0M9Am9wwK5aM6aaB628F6WZeMH6WvsZw9x41Q5TlFtJySacmiSWuEyQa7q4i0dIZLs9L1og2jyXYRjxp2KmDCTh93kT6L4vBc1TnxXQO4ILc06BqRUBcd8zUYjwMyG5KR4YXjOuX6da0UpwdsyIEQI9uvL7Y7L";
                v1.Type = Zlink.Model.Company.ProjectTypes.Objective;
                v2.Name = "oMAhEQGrp2NMRoiCQsItputS6oLzsYdi3qEZf5AljmBSKkXsE0APE6GQcPSHoc5mgualiwTikRizSCFlzOvOv1O0PWalb";
                v2.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<IndustryOpportunity>().Add(v1);
                context.Set<IndustryOpportunity>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityBatchVM));

            IndustryOpportunityBatchVM vm = rv.Model as IndustryOpportunityBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.LinkedVM.Type = Zlink.Model.Company.ProjectTypes.Objective;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("LinkedVM.Type", "");
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<IndustryOpportunity>().Find(v1.ID);
                var data2 = context.Set<IndustryOpportunity>().Find(v2.ID);
 				
                Assert.AreEqual(data1.Type, Zlink.Model.Company.ProjectTypes.Objective);
                Assert.AreEqual(data2.Type, Zlink.Model.Company.ProjectTypes.Objective);
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            IndustryOpportunity v1 = new IndustryOpportunity();
            IndustryOpportunity v2 = new IndustryOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Name = "ZzwoBOlF03pZd1vkmd9aAt20knaQyJ89OGtBzqKlw8skdid34mwqgYO0M9Am9wwK5aM6aaB628F6WZeMH6WvsZw9x41Q5TlFtJySacmiSWuEyQa7q4i0dIZLs9L1og2jyXYRjxp2KmDCTh93kT6L4vBc1TnxXQO4ILc06BqRUBcd8zUYjwMyG5KR4YXjOuX6da0UpwdsyIEQI9uvL7Y7L";
                v1.Type = Zlink.Model.Company.ProjectTypes.Objective;
                v2.Name = "oMAhEQGrp2NMRoiCQsItputS6oLzsYdi3qEZf5AljmBSKkXsE0APE6GQcPSHoc5mgualiwTikRizSCFlzOvOv1O0PWalb";
                v2.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<IndustryOpportunity>().Add(v1);
                context.Set<IndustryOpportunity>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityBatchVM));

            IndustryOpportunityBatchVM vm = rv.Model as IndustryOpportunityBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<IndustryOpportunity>().Find(v1.ID);
                var data2 = context.Set<IndustryOpportunity>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as IndustryOpportunityListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }


    }
}

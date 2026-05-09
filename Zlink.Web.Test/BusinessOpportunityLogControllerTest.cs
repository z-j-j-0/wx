using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.Company.Controllers;
using Zlink.ViewModel.Company.BusinessOpportunityLogVMs;
using Zlink.Model.Company;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class BusinessOpportunityLogControllerTest
    {
        private BusinessOpportunityLogController _controller;
        private string _seed;

        public BusinessOpportunityLogControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<BusinessOpportunityLogController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as BusinessOpportunityLogListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityLogVM));

            BusinessOpportunityLogVM vm = rv.Model as BusinessOpportunityLogVM;
            BusinessOpportunityLog v = new BusinessOpportunityLog();
			
            v.BusinessOpportunityId = AddBusinessOpportunity();
            v.Remark = "rm";
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<BusinessOpportunityLog>().Find(v.ID);
				
                Assert.AreEqual(data.Remark, "rm");
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            BusinessOpportunityLog v = new BusinessOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.BusinessOpportunityId = AddBusinessOpportunity();
                v.Remark = "rm";
                context.Set<BusinessOpportunityLog>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityLogVM));

            BusinessOpportunityLogVM vm = rv.Model as BusinessOpportunityLogVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new BusinessOpportunityLog();
            v.ID = vm.Entity.ID;
       		
            v.Remark = "bRMb2SzobQzM9ndG";
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.BusinessOpportunityId", "");
            vm.FC.Add("Entity.Remark", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<BusinessOpportunityLog>().Find(v.ID);
 				
                Assert.AreEqual(data.Remark, "bRMb2SzobQzM9ndG");
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            BusinessOpportunityLog v = new BusinessOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.BusinessOpportunityId = AddBusinessOpportunity();
                v.Remark = "rm";
                context.Set<BusinessOpportunityLog>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityLogVM));

            BusinessOpportunityLogVM vm = rv.Model as BusinessOpportunityLogVM;
            v = new BusinessOpportunityLog();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<BusinessOpportunityLog>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            BusinessOpportunityLog v = new BusinessOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.BusinessOpportunityId = AddBusinessOpportunity();
                v.Remark = "rm";
                context.Set<BusinessOpportunityLog>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            BusinessOpportunityLog v1 = new BusinessOpportunityLog();
            BusinessOpportunityLog v2 = new BusinessOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.BusinessOpportunityId = AddBusinessOpportunity();
                v1.Remark = "rm";
                v2.BusinessOpportunityId = v1.BusinessOpportunityId; 
                v2.Remark = "bRMb2SzobQzM9ndG";
                context.Set<BusinessOpportunityLog>().Add(v1);
                context.Set<BusinessOpportunityLog>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityLogBatchVM));

            BusinessOpportunityLogBatchVM vm = rv.Model as BusinessOpportunityLogBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<BusinessOpportunityLog>().Find(v1.ID);
                var data2 = context.Set<BusinessOpportunityLog>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            BusinessOpportunityLog v1 = new BusinessOpportunityLog();
            BusinessOpportunityLog v2 = new BusinessOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.BusinessOpportunityId = AddBusinessOpportunity();
                v1.Remark = "rm";
                v2.BusinessOpportunityId = v1.BusinessOpportunityId; 
                v2.Remark = "bRMb2SzobQzM9ndG";
                context.Set<BusinessOpportunityLog>().Add(v1);
                context.Set<BusinessOpportunityLog>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityLogBatchVM));

            BusinessOpportunityLogBatchVM vm = rv.Model as BusinessOpportunityLogBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<BusinessOpportunityLog>().Find(v1.ID);
                var data2 = context.Set<BusinessOpportunityLog>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as BusinessOpportunityLogListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }

        private Guid AddBusinessOpportunity()
        {
            BusinessOpportunity v = new BusinessOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.Name = "5Cuc00ZmPe3L65bSr0Dy6IJzVqnO1M5Co7COD7HLu1Ejk";
                v.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<BusinessOpportunity>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }


    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.Company.Controllers;
using Zlink.ViewModel.Company.IndustryOpportunityLogVMs;
using Zlink.Model.Company;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class IndustryOpportunityLogControllerTest
    {
        private IndustryOpportunityLogController _controller;
        private string _seed;

        public IndustryOpportunityLogControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<IndustryOpportunityLogController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as IndustryOpportunityLogListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityLogVM));

            IndustryOpportunityLogVM vm = rv.Model as IndustryOpportunityLogVM;
            IndustryOpportunityLog v = new IndustryOpportunityLog();
			
            v.IndustryOpportunityId = AddIndustryOpportunity();
            v.Remark = "TxdD3CEQKW";
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<IndustryOpportunityLog>().Find(v.ID);
				
                Assert.AreEqual(data.Remark, "TxdD3CEQKW");
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            IndustryOpportunityLog v = new IndustryOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.IndustryOpportunityId = AddIndustryOpportunity();
                v.Remark = "TxdD3CEQKW";
                context.Set<IndustryOpportunityLog>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityLogVM));

            IndustryOpportunityLogVM vm = rv.Model as IndustryOpportunityLogVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new IndustryOpportunityLog();
            v.ID = vm.Entity.ID;
       		
            v.Remark = "7eRaHGp8";
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.IndustryOpportunityId", "");
            vm.FC.Add("Entity.Remark", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<IndustryOpportunityLog>().Find(v.ID);
 				
                Assert.AreEqual(data.Remark, "7eRaHGp8");
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            IndustryOpportunityLog v = new IndustryOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.IndustryOpportunityId = AddIndustryOpportunity();
                v.Remark = "TxdD3CEQKW";
                context.Set<IndustryOpportunityLog>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityLogVM));

            IndustryOpportunityLogVM vm = rv.Model as IndustryOpportunityLogVM;
            v = new IndustryOpportunityLog();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<IndustryOpportunityLog>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            IndustryOpportunityLog v = new IndustryOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.IndustryOpportunityId = AddIndustryOpportunity();
                v.Remark = "TxdD3CEQKW";
                context.Set<IndustryOpportunityLog>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            IndustryOpportunityLog v1 = new IndustryOpportunityLog();
            IndustryOpportunityLog v2 = new IndustryOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.IndustryOpportunityId = AddIndustryOpportunity();
                v1.Remark = "TxdD3CEQKW";
                v2.IndustryOpportunityId = v1.IndustryOpportunityId; 
                v2.Remark = "7eRaHGp8";
                context.Set<IndustryOpportunityLog>().Add(v1);
                context.Set<IndustryOpportunityLog>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityLogBatchVM));

            IndustryOpportunityLogBatchVM vm = rv.Model as IndustryOpportunityLogBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<IndustryOpportunityLog>().Find(v1.ID);
                var data2 = context.Set<IndustryOpportunityLog>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            IndustryOpportunityLog v1 = new IndustryOpportunityLog();
            IndustryOpportunityLog v2 = new IndustryOpportunityLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.IndustryOpportunityId = AddIndustryOpportunity();
                v1.Remark = "TxdD3CEQKW";
                v2.IndustryOpportunityId = v1.IndustryOpportunityId; 
                v2.Remark = "7eRaHGp8";
                context.Set<IndustryOpportunityLog>().Add(v1);
                context.Set<IndustryOpportunityLog>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(IndustryOpportunityLogBatchVM));

            IndustryOpportunityLogBatchVM vm = rv.Model as IndustryOpportunityLogBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<IndustryOpportunityLog>().Find(v1.ID);
                var data2 = context.Set<IndustryOpportunityLog>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as IndustryOpportunityLogListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }

        private Guid AddIndustryOpportunity()
        {
            IndustryOpportunity v = new IndustryOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.Name = "pUR9BJ9CmLsM8CT1Y9I22zaXX9lalx4NXoNqQJ1d10sHwZRs86loS1m6N2OZIdTtVftN8BXtmidU0auqpOLiiXPaeUr0bCeTYybit8EkVxdjjk7sMLucvdFxRKSszyQprvJ0wMwL9BdFoQZeGD342cJ5pX6pRdgR0R1MzQmMHW";
                v.Type = Zlink.Model.Company.ProjectTypes.Execute;
                context.Set<IndustryOpportunity>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }


    }
}

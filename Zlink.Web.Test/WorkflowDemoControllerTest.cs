using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.demo.Controllers;
using Zlink.ViewModel.demo.WorkflowDemoVMs;
using Zlink.Model;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class WorkflowDemoControllerTest
    {
        private WorkflowDemoController _controller;
        private string _seed;

        public WorkflowDemoControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<WorkflowDemoController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as WorkflowDemoListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(WorkflowDemoVM));

            WorkflowDemoVM vm = rv.Model as WorkflowDemoVM;
            WorkflowDemo v = new WorkflowDemo();
			
            v.UserGroupId = AddFrameworkGroup();
            v.UserName = "UBTn2nH5uSZl8wc";
            v.Phone = "agGPpiPPyKws";
            v.Days = 48;
            v.Reason = "M2fRHiJA04QD";
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<WorkflowDemo>().Find(v.ID);
				
                Assert.AreEqual(data.UserName, "UBTn2nH5uSZl8wc");
                Assert.AreEqual(data.Phone, "agGPpiPPyKws");
                Assert.AreEqual(data.Days, 48);
                Assert.AreEqual(data.Reason, "M2fRHiJA04QD");
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            WorkflowDemo v = new WorkflowDemo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.UserGroupId = AddFrameworkGroup();
                v.UserName = "UBTn2nH5uSZl8wc";
                v.Phone = "agGPpiPPyKws";
                v.Days = 48;
                v.Reason = "M2fRHiJA04QD";
                context.Set<WorkflowDemo>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(WorkflowDemoVM));

            WorkflowDemoVM vm = rv.Model as WorkflowDemoVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new WorkflowDemo();
            v.ID = vm.Entity.ID;
       		
            v.UserName = "Da";
            v.Phone = "fKkXqSV";
            v.Days = 35;
            v.Reason = "DlGb";
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.UserGroupId", "");
            vm.FC.Add("Entity.UserName", "");
            vm.FC.Add("Entity.Phone", "");
            vm.FC.Add("Entity.Days", "");
            vm.FC.Add("Entity.Reason", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<WorkflowDemo>().Find(v.ID);
 				
                Assert.AreEqual(data.UserName, "Da");
                Assert.AreEqual(data.Phone, "fKkXqSV");
                Assert.AreEqual(data.Days, 35);
                Assert.AreEqual(data.Reason, "DlGb");
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            WorkflowDemo v = new WorkflowDemo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.UserGroupId = AddFrameworkGroup();
                v.UserName = "UBTn2nH5uSZl8wc";
                v.Phone = "agGPpiPPyKws";
                v.Days = 48;
                v.Reason = "M2fRHiJA04QD";
                context.Set<WorkflowDemo>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(WorkflowDemoVM));

            WorkflowDemoVM vm = rv.Model as WorkflowDemoVM;
            v = new WorkflowDemo();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<WorkflowDemo>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            WorkflowDemo v = new WorkflowDemo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.UserGroupId = AddFrameworkGroup();
                v.UserName = "UBTn2nH5uSZl8wc";
                v.Phone = "agGPpiPPyKws";
                v.Days = 48;
                v.Reason = "M2fRHiJA04QD";
                context.Set<WorkflowDemo>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            WorkflowDemo v1 = new WorkflowDemo();
            WorkflowDemo v2 = new WorkflowDemo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.UserGroupId = AddFrameworkGroup();
                v1.UserName = "UBTn2nH5uSZl8wc";
                v1.Phone = "agGPpiPPyKws";
                v1.Days = 48;
                v1.Reason = "M2fRHiJA04QD";
                v2.UserGroupId = v1.UserGroupId; 
                v2.UserName = "Da";
                v2.Phone = "fKkXqSV";
                v2.Days = 35;
                v2.Reason = "DlGb";
                context.Set<WorkflowDemo>().Add(v1);
                context.Set<WorkflowDemo>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(WorkflowDemoBatchVM));

            WorkflowDemoBatchVM vm = rv.Model as WorkflowDemoBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<WorkflowDemo>().Find(v1.ID);
                var data2 = context.Set<WorkflowDemo>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            WorkflowDemo v1 = new WorkflowDemo();
            WorkflowDemo v2 = new WorkflowDemo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.UserGroupId = AddFrameworkGroup();
                v1.UserName = "UBTn2nH5uSZl8wc";
                v1.Phone = "agGPpiPPyKws";
                v1.Days = 48;
                v1.Reason = "M2fRHiJA04QD";
                v2.UserGroupId = v1.UserGroupId; 
                v2.UserName = "Da";
                v2.Phone = "fKkXqSV";
                v2.Days = 35;
                v2.Reason = "DlGb";
                context.Set<WorkflowDemo>().Add(v1);
                context.Set<WorkflowDemo>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(WorkflowDemoBatchVM));

            WorkflowDemoBatchVM vm = rv.Model as WorkflowDemoBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<WorkflowDemo>().Find(v1.ID);
                var data2 = context.Set<WorkflowDemo>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as WorkflowDemoListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }

        private Guid AddFrameworkGroup()
        {
            FrameworkGroup v = new FrameworkGroup();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.GroupCode = "wfjfUzJRHHL3pKYlzqYIDJ5d7gZrph7iJznWFvgBDQt4WUkdk";
                v.GroupName = "JKqYX25SsDS";
                v.GroupRemark = "eHBdEmAvaZhwn";
                v.Manager = "8lT9hJwy";
                context.Set<FrameworkGroup>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }


    }
}

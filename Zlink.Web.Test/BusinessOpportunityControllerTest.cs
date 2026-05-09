using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.Company.Controllers;
using Zlink.ViewModel.Company.BusinessOpportunityVMs;
using Zlink.Model.Company;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class BusinessOpportunityControllerTest
    {
        private BusinessOpportunityController _controller;
        private string _seed;

        public BusinessOpportunityControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<BusinessOpportunityController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as BusinessOpportunityListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityVM));

            BusinessOpportunityVM vm = rv.Model as BusinessOpportunityVM;
            BusinessOpportunity v = new BusinessOpportunity();
			
            v.Name = "n7tl5JupUmxuZAshcn6a";
            v.Type = Zlink.Model.Company.ProjectTypes.Objective;
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<BusinessOpportunity>().Find(v.ID);
				
                Assert.AreEqual(data.Name, "n7tl5JupUmxuZAshcn6a");
                Assert.AreEqual(data.Type, Zlink.Model.Company.ProjectTypes.Objective);
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            BusinessOpportunity v = new BusinessOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.Name = "n7tl5JupUmxuZAshcn6a";
                v.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<BusinessOpportunity>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityVM));

            BusinessOpportunityVM vm = rv.Model as BusinessOpportunityVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new BusinessOpportunity();
            v.ID = vm.Entity.ID;
       		
            v.Name = "1mCAGck2iV3izbi0h59vsJSi0JmZirNzQAGbY8rAz1th5qQBhwRTx55jtIv5og3m2SChwbzC0bgOuZYwpUPEE9usLeXnbfFNbsn4wqIJuIWrj0CdAxhP0vmORf8WWhKXdELam8QLOSshdkWykYd2Ulb2YeDpvQjOs9uUZSznUfQgKq6W8VqLraQW8SSQzVMnmwZiYq0l4aKsZzyvwyxaHOxMANt9OWWbgq9";
            v.Type = Zlink.Model.Company.ProjectTypes.Landing;
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.Name", "");
            vm.FC.Add("Entity.Type", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<BusinessOpportunity>().Find(v.ID);
 				
                Assert.AreEqual(data.Name, "1mCAGck2iV3izbi0h59vsJSi0JmZirNzQAGbY8rAz1th5qQBhwRTx55jtIv5og3m2SChwbzC0bgOuZYwpUPEE9usLeXnbfFNbsn4wqIJuIWrj0CdAxhP0vmORf8WWhKXdELam8QLOSshdkWykYd2Ulb2YeDpvQjOs9uUZSznUfQgKq6W8VqLraQW8SSQzVMnmwZiYq0l4aKsZzyvwyxaHOxMANt9OWWbgq9");
                Assert.AreEqual(data.Type, Zlink.Model.Company.ProjectTypes.Landing);
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            BusinessOpportunity v = new BusinessOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.Name = "n7tl5JupUmxuZAshcn6a";
                v.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<BusinessOpportunity>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityVM));

            BusinessOpportunityVM vm = rv.Model as BusinessOpportunityVM;
            v = new BusinessOpportunity();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<BusinessOpportunity>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            BusinessOpportunity v = new BusinessOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.Name = "n7tl5JupUmxuZAshcn6a";
                v.Type = Zlink.Model.Company.ProjectTypes.Objective;
                context.Set<BusinessOpportunity>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            BusinessOpportunity v1 = new BusinessOpportunity();
            BusinessOpportunity v2 = new BusinessOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Name = "n7tl5JupUmxuZAshcn6a";
                v1.Type = Zlink.Model.Company.ProjectTypes.Objective;
                v2.Name = "1mCAGck2iV3izbi0h59vsJSi0JmZirNzQAGbY8rAz1th5qQBhwRTx55jtIv5og3m2SChwbzC0bgOuZYwpUPEE9usLeXnbfFNbsn4wqIJuIWrj0CdAxhP0vmORf8WWhKXdELam8QLOSshdkWykYd2Ulb2YeDpvQjOs9uUZSznUfQgKq6W8VqLraQW8SSQzVMnmwZiYq0l4aKsZzyvwyxaHOxMANt9OWWbgq9";
                v2.Type = Zlink.Model.Company.ProjectTypes.Landing;
                context.Set<BusinessOpportunity>().Add(v1);
                context.Set<BusinessOpportunity>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityBatchVM));

            BusinessOpportunityBatchVM vm = rv.Model as BusinessOpportunityBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.LinkedVM.Type = Zlink.Model.Company.ProjectTypes.Objective;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("LinkedVM.Type", "");
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<BusinessOpportunity>().Find(v1.ID);
                var data2 = context.Set<BusinessOpportunity>().Find(v2.ID);
 				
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
            BusinessOpportunity v1 = new BusinessOpportunity();
            BusinessOpportunity v2 = new BusinessOpportunity();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Name = "n7tl5JupUmxuZAshcn6a";
                v1.Type = Zlink.Model.Company.ProjectTypes.Objective;
                v2.Name = "1mCAGck2iV3izbi0h59vsJSi0JmZirNzQAGbY8rAz1th5qQBhwRTx55jtIv5og3m2SChwbzC0bgOuZYwpUPEE9usLeXnbfFNbsn4wqIJuIWrj0CdAxhP0vmORf8WWhKXdELam8QLOSshdkWykYd2Ulb2YeDpvQjOs9uUZSznUfQgKq6W8VqLraQW8SSQzVMnmwZiYq0l4aKsZzyvwyxaHOxMANt9OWWbgq9";
                v2.Type = Zlink.Model.Company.ProjectTypes.Landing;
                context.Set<BusinessOpportunity>().Add(v1);
                context.Set<BusinessOpportunity>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(BusinessOpportunityBatchVM));

            BusinessOpportunityBatchVM vm = rv.Model as BusinessOpportunityBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<BusinessOpportunity>().Find(v1.ID);
                var data2 = context.Set<BusinessOpportunity>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as BusinessOpportunityListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }


    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.Company.Controllers;
using Zlink.ViewModel.Company.VisitsTableVMs;
using Zlink.Model.Company;
using Zlink.Web.DataAccess;
using Zlink.Model.Account;


namespace Zlink.Web.Test
{
    [TestClass]
    public class VisitsTableControllerTest
    {
        private VisitsTableController _controller;
        private string _seed;

        public VisitsTableControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<VisitsTableController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as VisitsTableListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(VisitsTableVM));

            VisitsTableVM vm = rv.Model as VisitsTableVM;
            VisitsTable v = new VisitsTable();
			
            v.CustomerTableId = AddCustomerTable();
            v.UserId = AddFrameworkUser();
            v.VisitDate = DateTime.Parse("2024-01-04 08:58:26");
            v.Address = "of2CYHv1lwir3FVC7L2U0IUepYVb3t5eP31dL5PrWafKnA3i55g0t0zMoiQIxdDBsT2CXSKZaJmlUEHnsELpKwYXwu6ELSrbCyO3";
            v.Visit_Theme = "wN";
            v.Actual_UserId = AddFrameworkUser();
            v.Actual_VisitDate = DateTime.Parse("2025-02-22 08:58:26");
            v.FeedBack = "xb1wSq6EV8O5BmywD";
            v.Next_Visit = DateTime.Parse("2023-12-01 08:58:26");
            v.Remark = "90wkmFUp";
            v.Flang = true;
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<VisitsTable>().Find(v.ID);
				
                Assert.AreEqual(data.VisitDate, DateTime.Parse("2024-01-04 08:58:26"));
                Assert.AreEqual(data.Address, "of2CYHv1lwir3FVC7L2U0IUepYVb3t5eP31dL5PrWafKnA3i55g0t0zMoiQIxdDBsT2CXSKZaJmlUEHnsELpKwYXwu6ELSrbCyO3");
                Assert.AreEqual(data.Visit_Theme, "wN");
                Assert.AreEqual(data.Actual_VisitDate, DateTime.Parse("2025-02-22 08:58:26"));
                Assert.AreEqual(data.FeedBack, "xb1wSq6EV8O5BmywD");
                Assert.AreEqual(data.Next_Visit, DateTime.Parse("2023-12-01 08:58:26"));
                Assert.AreEqual(data.Remark, "90wkmFUp");
                Assert.AreEqual(data.Flang, true);
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            VisitsTable v = new VisitsTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.CustomerTableId = AddCustomerTable();
                v.UserId = AddFrameworkUser();
                v.VisitDate = DateTime.Parse("2024-01-04 08:58:26");
                v.Address = "of2CYHv1lwir3FVC7L2U0IUepYVb3t5eP31dL5PrWafKnA3i55g0t0zMoiQIxdDBsT2CXSKZaJmlUEHnsELpKwYXwu6ELSrbCyO3";
                v.Visit_Theme = "wN";
                v.Actual_UserId = AddFrameworkUser();
                v.Actual_VisitDate = DateTime.Parse("2025-02-22 08:58:26");
                v.FeedBack = "xb1wSq6EV8O5BmywD";
                v.Next_Visit = DateTime.Parse("2023-12-01 08:58:26");
                v.Remark = "90wkmFUp";
                v.Flang = true;
                context.Set<VisitsTable>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(VisitsTableVM));

            VisitsTableVM vm = rv.Model as VisitsTableVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new VisitsTable();
            v.ID = vm.Entity.ID;
       		
            v.VisitDate = DateTime.Parse("2023-06-19 08:58:26");
            v.Address = "zJFb1PW6q5bXG07s3yhjr0QNbcfdCwF2aLOu9KCv5etzqUDqehgapIoSJ3faU4ctQLpbX3xwCLOzI3NokDLjnXHO";
            v.Visit_Theme = "OV";
            v.Actual_VisitDate = DateTime.Parse("2023-06-08 08:58:26");
            v.FeedBack = "kdtGl7l5avDl";
            v.Next_Visit = DateTime.Parse("2025-12-02 08:58:26");
            v.Remark = "1O0juF";
            v.Flang = null;
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.CustomerTableId", "");
            vm.FC.Add("Entity.UserId", "");
            vm.FC.Add("Entity.VisitDate", "");
            vm.FC.Add("Entity.Address", "");
            vm.FC.Add("Entity.Visit_Theme", "");
            vm.FC.Add("Entity.Actual_UserId", "");
            vm.FC.Add("Entity.Actual_VisitDate", "");
            vm.FC.Add("Entity.FeedBack", "");
            vm.FC.Add("Entity.Next_Visit", "");
            vm.FC.Add("Entity.Remark", "");
            vm.FC.Add("Entity.Flang", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<VisitsTable>().Find(v.ID);
 				
                Assert.AreEqual(data.VisitDate, DateTime.Parse("2023-06-19 08:58:26"));
                Assert.AreEqual(data.Address, "zJFb1PW6q5bXG07s3yhjr0QNbcfdCwF2aLOu9KCv5etzqUDqehgapIoSJ3faU4ctQLpbX3xwCLOzI3NokDLjnXHO");
                Assert.AreEqual(data.Visit_Theme, "OV");
                Assert.AreEqual(data.Actual_VisitDate, DateTime.Parse("2023-06-08 08:58:26"));
                Assert.AreEqual(data.FeedBack, "kdtGl7l5avDl");
                Assert.AreEqual(data.Next_Visit, DateTime.Parse("2025-12-02 08:58:26"));
                Assert.AreEqual(data.Remark, "1O0juF");
                Assert.AreEqual(data.Flang, null);
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            VisitsTable v = new VisitsTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.CustomerTableId = AddCustomerTable();
                v.UserId = AddFrameworkUser();
                v.VisitDate = DateTime.Parse("2024-01-04 08:58:26");
                v.Address = "of2CYHv1lwir3FVC7L2U0IUepYVb3t5eP31dL5PrWafKnA3i55g0t0zMoiQIxdDBsT2CXSKZaJmlUEHnsELpKwYXwu6ELSrbCyO3";
                v.Visit_Theme = "wN";
                v.Actual_UserId = AddFrameworkUser();
                v.Actual_VisitDate = DateTime.Parse("2025-02-22 08:58:26");
                v.FeedBack = "xb1wSq6EV8O5BmywD";
                v.Next_Visit = DateTime.Parse("2023-12-01 08:58:26");
                v.Remark = "90wkmFUp";
                v.Flang = true;
                context.Set<VisitsTable>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(VisitsTableVM));

            VisitsTableVM vm = rv.Model as VisitsTableVM;
            v = new VisitsTable();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<VisitsTable>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            VisitsTable v = new VisitsTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.CustomerTableId = AddCustomerTable();
                v.UserId = AddFrameworkUser();
                v.VisitDate = DateTime.Parse("2024-01-04 08:58:26");
                v.Address = "of2CYHv1lwir3FVC7L2U0IUepYVb3t5eP31dL5PrWafKnA3i55g0t0zMoiQIxdDBsT2CXSKZaJmlUEHnsELpKwYXwu6ELSrbCyO3";
                v.Visit_Theme = "wN";
                v.Actual_UserId = AddFrameworkUser();
                v.Actual_VisitDate = DateTime.Parse("2025-02-22 08:58:26");
                v.FeedBack = "xb1wSq6EV8O5BmywD";
                v.Next_Visit = DateTime.Parse("2023-12-01 08:58:26");
                v.Remark = "90wkmFUp";
                v.Flang = true;
                context.Set<VisitsTable>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            VisitsTable v1 = new VisitsTable();
            VisitsTable v2 = new VisitsTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.CustomerTableId = AddCustomerTable();
                v1.UserId = AddFrameworkUser();
                v1.VisitDate = DateTime.Parse("2024-01-04 08:58:26");
                v1.Address = "of2CYHv1lwir3FVC7L2U0IUepYVb3t5eP31dL5PrWafKnA3i55g0t0zMoiQIxdDBsT2CXSKZaJmlUEHnsELpKwYXwu6ELSrbCyO3";
                v1.Visit_Theme = "wN";
                v1.Actual_UserId = AddFrameworkUser();
                v1.Actual_VisitDate = DateTime.Parse("2025-02-22 08:58:26");
                v1.FeedBack = "xb1wSq6EV8O5BmywD";
                v1.Next_Visit = DateTime.Parse("2023-12-01 08:58:26");
                v1.Remark = "90wkmFUp";
                v1.Flang = true;
                v2.CustomerTableId = v1.CustomerTableId; 
                v2.UserId = v1.UserId; 
                v2.VisitDate = DateTime.Parse("2023-06-19 08:58:26");
                v2.Address = "zJFb1PW6q5bXG07s3yhjr0QNbcfdCwF2aLOu9KCv5etzqUDqehgapIoSJ3faU4ctQLpbX3xwCLOzI3NokDLjnXHO";
                v2.Visit_Theme = "OV";
                v2.Actual_UserId = v1.Actual_UserId; 
                v2.Actual_VisitDate = DateTime.Parse("2023-06-08 08:58:26");
                v2.FeedBack = "kdtGl7l5avDl";
                v2.Next_Visit = DateTime.Parse("2025-12-02 08:58:26");
                v2.Remark = "1O0juF";
                v2.Flang = null;
                context.Set<VisitsTable>().Add(v1);
                context.Set<VisitsTable>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(VisitsTableBatchVM));

            VisitsTableBatchVM vm = rv.Model as VisitsTableBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<VisitsTable>().Find(v1.ID);
                var data2 = context.Set<VisitsTable>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            VisitsTable v1 = new VisitsTable();
            VisitsTable v2 = new VisitsTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.CustomerTableId = AddCustomerTable();
                v1.UserId = AddFrameworkUser();
                v1.VisitDate = DateTime.Parse("2024-01-04 08:58:26");
                v1.Address = "of2CYHv1lwir3FVC7L2U0IUepYVb3t5eP31dL5PrWafKnA3i55g0t0zMoiQIxdDBsT2CXSKZaJmlUEHnsELpKwYXwu6ELSrbCyO3";
                v1.Visit_Theme = "wN";
                v1.Actual_UserId = AddFrameworkUser();
                v1.Actual_VisitDate = DateTime.Parse("2025-02-22 08:58:26");
                v1.FeedBack = "xb1wSq6EV8O5BmywD";
                v1.Next_Visit = DateTime.Parse("2023-12-01 08:58:26");
                v1.Remark = "90wkmFUp";
                v1.Flang = true;
                v2.CustomerTableId = v1.CustomerTableId; 
                v2.UserId = v1.UserId; 
                v2.VisitDate = DateTime.Parse("2023-06-19 08:58:26");
                v2.Address = "zJFb1PW6q5bXG07s3yhjr0QNbcfdCwF2aLOu9KCv5etzqUDqehgapIoSJ3faU4ctQLpbX3xwCLOzI3NokDLjnXHO";
                v2.Visit_Theme = "OV";
                v2.Actual_UserId = v1.Actual_UserId; 
                v2.Actual_VisitDate = DateTime.Parse("2023-06-08 08:58:26");
                v2.FeedBack = "kdtGl7l5avDl";
                v2.Next_Visit = DateTime.Parse("2025-12-02 08:58:26");
                v2.Remark = "1O0juF";
                v2.Flang = null;
                context.Set<VisitsTable>().Add(v1);
                context.Set<VisitsTable>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(VisitsTableBatchVM));

            VisitsTableBatchVM vm = rv.Model as VisitsTableBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<VisitsTable>().Find(v1.ID);
                var data2 = context.Set<VisitsTable>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as VisitsTableListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }

        private Guid AddCompanyInfo()
        {
            CompanyInfo v = new CompanyInfo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.Name = "0e64olwqFVPGN1kE7LVHk8l3wzgfU86tgKaVZTKpy2e6WPov0Wl6VBgTubNbexWv9S0hWrM6LQp829ML6AGVCcyKCSMUAPwFzmvO1wa7pVK24MA1vynuDt0vNOHtnQP7c";
                v.Address = "3sqsTpKkzxwIhPw0yha4U80AWMPFI1EeYu1wzhsJ1Z2SeegTO2xIu8s12fHFzJnU5yJouIjJOE6nPLSvj5bEH1xAhG1nRhVozoi7IhPa1a8nqoOOyvuewSCULnBod6cF5zGYBaMonW3iv36Yu18wBOxRQOEpnHEh5c0ENmcA4fvOer3yd4HTd9OwfbJLMhHoyVXgaApTXd3J8PaQ1dX";
                v.Type = Zlink.Model.Company.CustomerType.Bank;
                context.Set<CompanyInfo>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }

        private Guid AddCustomerTable()
        {
            CustomerTable v = new CustomerTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.CompanyInfoId = AddCompanyInfo();
                v.Name = "ZYtZPCDI20UhnihL77mgd";
                v.Phone = "1TYhAV43wQ72hXodxNLYmxs5H0U1OlH0v53gtL8nEN9EteyXyw1bj7GJo8xDMisYPw1ose27jWTv";
                v.Department = "byMAOD7NmYoxVLorcKnDd5M7wZkuo768u7xf9AiIKsjjTrmFdYNUyvE";
                v.Position = "x";
                v.Customer_level = "Se";
                v.CustomersType = Zlink.Model.Company.CustomerRankType.Two;
                v.Remark = "LJ7JzhFHNSK5CZF";
                context.Set<CustomerTable>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }

        private Guid AddFileAttachment()
        {
            FileAttachment v = new FileAttachment();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.FileName = "GHcUfMMTkbY5p";
                v.FileExt = "Q5ZBDO";
                v.Path = "ed4";
                v.Length = 94;
                v.UploadTime = DateTime.Parse("2025-05-12 08:58:26");
                v.SaveMode = "KU7M";
                v.ExtraInfo = "8RzsIsc8fp8GxOixM";
                v.HandlerInfo = "s";
                context.Set<FileAttachment>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }

        private Guid AddFrameworkUser()
        {
            FrameworkUser v = new FrameworkUser();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.Email = "Uu20miWIIugNOpbRkUKcP6dAsnx";
                v.Gender = WalkingTec.Mvvm.Core.GenderEnum.Female;
                v.CellPhone = "j9";
                v.HomePhone = "6uzZL";
                v.Address = "oJgbidw5AOUTh8gAhtkmgNQodf3vnfjZBfXsUNSN0TbPGHLbm0mGnRdrjy3DVKytNP9OJx8CDwz3o0Es3twfqjWtwPOUtCj7QHpQe05iVN1W241ebIADXcOaFTlefaB1h9cfpEMQHE8ukFzdUo";
                v.ZipCode = "HEFyzuFd";
                v.ITCode = "s7WlbBnj2crzR8XN8pAgQfyA9z2Bn63GHkTogkq194E";
                v.Password = "x5";
                v.Name = "UU8ilbQtidcIIQEDSwItd0FyDSElUX49h6Cm7BJefOrHT";
                v.IsValid = false;
                v.PhotoId = AddFileAttachment();
                context.Set<FrameworkUser>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }


    }
}

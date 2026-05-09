using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.Company.Controllers;
using Zlink.ViewModel.Company.CustomerTableVMs;
using Zlink.Model.Company;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class CustomerTableControllerTest
    {
        private CustomerTableController _controller;
        private string _seed;

        public CustomerTableControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<CustomerTableController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as CustomerTableListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(CustomerTableVM));

            CustomerTableVM vm = rv.Model as CustomerTableVM;
            CustomerTable v = new CustomerTable();
			
            v.CompanyInfoId = AddCompanyInfo();
            v.Name = "tyt7q48L90SzOlDQDrYbrs9rrv6WlGlK2QR2h6ePm0rldY";
            v.Phone = "Ut";
            v.Department = "FBMeleMcULvDUX4et";
            v.Position = "mGloqFDtYxQb5wbnSVzrKkCnFCBbxS7PkZzOJBcU1AYE";
            v.Customer_level = "VyFUG1AmVQb";
            v.CustomersType = Zlink.Model.Company.CustomerRankType.One;
            v.Remark = "y8l3hFtZk589H2MTJBq";
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<CustomerTable>().Find(v.ID);
				
                Assert.AreEqual(data.Name, "tyt7q48L90SzOlDQDrYbrs9rrv6WlGlK2QR2h6ePm0rldY");
                Assert.AreEqual(data.Phone, "Ut");
                Assert.AreEqual(data.Department, "FBMeleMcULvDUX4et");
                Assert.AreEqual(data.Position, "mGloqFDtYxQb5wbnSVzrKkCnFCBbxS7PkZzOJBcU1AYE");
                Assert.AreEqual(data.Customer_level, "VyFUG1AmVQb");
                Assert.AreEqual(data.CustomersType, Zlink.Model.Company.CustomerRankType.One);
                Assert.AreEqual(data.Remark, "y8l3hFtZk589H2MTJBq");
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            CustomerTable v = new CustomerTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.CompanyInfoId = AddCompanyInfo();
                v.Name = "tyt7q48L90SzOlDQDrYbrs9rrv6WlGlK2QR2h6ePm0rldY";
                v.Phone = "Ut";
                v.Department = "FBMeleMcULvDUX4et";
                v.Position = "mGloqFDtYxQb5wbnSVzrKkCnFCBbxS7PkZzOJBcU1AYE";
                v.Customer_level = "VyFUG1AmVQb";
                v.CustomersType = Zlink.Model.Company.CustomerRankType.One;
                v.Remark = "y8l3hFtZk589H2MTJBq";
                context.Set<CustomerTable>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(CustomerTableVM));

            CustomerTableVM vm = rv.Model as CustomerTableVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new CustomerTable();
            v.ID = vm.Entity.ID;
       		
            v.Name = "msBWikMXqf1ZZ7yWLUcDF3inMIhDE7b8Y4mcV6D";
            v.Phone = "Ayocx3zLURZhHAMYaDBd1gpG8qiGK3";
            v.Department = "ewA97L5oWS";
            v.Position = "vLtVd4UT1tvTW7wYBfoxewvT1mVRzW0aWqrcyDDPZupQKS6w9Inz2Ffy2DZPrVwPivfHwOoYmawkfcZ3AXrE08Ae1Eca5Ihe2Xv3BPxqkNbxaEtG6bYsX79MCFmfGulJA1TQCqVW";
            v.Customer_level = "yl1Zn";
            v.CustomersType = Zlink.Model.Company.CustomerRankType.Three;
            v.Remark = "tjZwoHeVcEZjZ";
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.CompanyInfoId", "");
            vm.FC.Add("Entity.Name", "");
            vm.FC.Add("Entity.Phone", "");
            vm.FC.Add("Entity.Department", "");
            vm.FC.Add("Entity.Position", "");
            vm.FC.Add("Entity.Customer_level", "");
            vm.FC.Add("Entity.CustomersType", "");
            vm.FC.Add("Entity.Remark", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<CustomerTable>().Find(v.ID);
 				
                Assert.AreEqual(data.Name, "msBWikMXqf1ZZ7yWLUcDF3inMIhDE7b8Y4mcV6D");
                Assert.AreEqual(data.Phone, "Ayocx3zLURZhHAMYaDBd1gpG8qiGK3");
                Assert.AreEqual(data.Department, "ewA97L5oWS");
                Assert.AreEqual(data.Position, "vLtVd4UT1tvTW7wYBfoxewvT1mVRzW0aWqrcyDDPZupQKS6w9Inz2Ffy2DZPrVwPivfHwOoYmawkfcZ3AXrE08Ae1Eca5Ihe2Xv3BPxqkNbxaEtG6bYsX79MCFmfGulJA1TQCqVW");
                Assert.AreEqual(data.Customer_level, "yl1Zn");
                Assert.AreEqual(data.CustomersType, Zlink.Model.Company.CustomerRankType.Three);
                Assert.AreEqual(data.Remark, "tjZwoHeVcEZjZ");
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            CustomerTable v = new CustomerTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.CompanyInfoId = AddCompanyInfo();
                v.Name = "tyt7q48L90SzOlDQDrYbrs9rrv6WlGlK2QR2h6ePm0rldY";
                v.Phone = "Ut";
                v.Department = "FBMeleMcULvDUX4et";
                v.Position = "mGloqFDtYxQb5wbnSVzrKkCnFCBbxS7PkZzOJBcU1AYE";
                v.Customer_level = "VyFUG1AmVQb";
                v.CustomersType = Zlink.Model.Company.CustomerRankType.One;
                v.Remark = "y8l3hFtZk589H2MTJBq";
                context.Set<CustomerTable>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(CustomerTableVM));

            CustomerTableVM vm = rv.Model as CustomerTableVM;
            v = new CustomerTable();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<CustomerTable>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            CustomerTable v = new CustomerTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.CompanyInfoId = AddCompanyInfo();
                v.Name = "tyt7q48L90SzOlDQDrYbrs9rrv6WlGlK2QR2h6ePm0rldY";
                v.Phone = "Ut";
                v.Department = "FBMeleMcULvDUX4et";
                v.Position = "mGloqFDtYxQb5wbnSVzrKkCnFCBbxS7PkZzOJBcU1AYE";
                v.Customer_level = "VyFUG1AmVQb";
                v.CustomersType = Zlink.Model.Company.CustomerRankType.One;
                v.Remark = "y8l3hFtZk589H2MTJBq";
                context.Set<CustomerTable>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            CustomerTable v1 = new CustomerTable();
            CustomerTable v2 = new CustomerTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.CompanyInfoId = AddCompanyInfo();
                v1.Name = "tyt7q48L90SzOlDQDrYbrs9rrv6WlGlK2QR2h6ePm0rldY";
                v1.Phone = "Ut";
                v1.Department = "FBMeleMcULvDUX4et";
                v1.Position = "mGloqFDtYxQb5wbnSVzrKkCnFCBbxS7PkZzOJBcU1AYE";
                v1.Customer_level = "VyFUG1AmVQb";
                v1.CustomersType = Zlink.Model.Company.CustomerRankType.One;
                v1.Remark = "y8l3hFtZk589H2MTJBq";
                v2.CompanyInfoId = v1.CompanyInfoId; 
                v2.Name = "msBWikMXqf1ZZ7yWLUcDF3inMIhDE7b8Y4mcV6D";
                v2.Phone = "Ayocx3zLURZhHAMYaDBd1gpG8qiGK3";
                v2.Department = "ewA97L5oWS";
                v2.Position = "vLtVd4UT1tvTW7wYBfoxewvT1mVRzW0aWqrcyDDPZupQKS6w9Inz2Ffy2DZPrVwPivfHwOoYmawkfcZ3AXrE08Ae1Eca5Ihe2Xv3BPxqkNbxaEtG6bYsX79MCFmfGulJA1TQCqVW";
                v2.Customer_level = "yl1Zn";
                v2.CustomersType = Zlink.Model.Company.CustomerRankType.Three;
                v2.Remark = "tjZwoHeVcEZjZ";
                context.Set<CustomerTable>().Add(v1);
                context.Set<CustomerTable>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(CustomerTableBatchVM));

            CustomerTableBatchVM vm = rv.Model as CustomerTableBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<CustomerTable>().Find(v1.ID);
                var data2 = context.Set<CustomerTable>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            CustomerTable v1 = new CustomerTable();
            CustomerTable v2 = new CustomerTable();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.CompanyInfoId = AddCompanyInfo();
                v1.Name = "tyt7q48L90SzOlDQDrYbrs9rrv6WlGlK2QR2h6ePm0rldY";
                v1.Phone = "Ut";
                v1.Department = "FBMeleMcULvDUX4et";
                v1.Position = "mGloqFDtYxQb5wbnSVzrKkCnFCBbxS7PkZzOJBcU1AYE";
                v1.Customer_level = "VyFUG1AmVQb";
                v1.CustomersType = Zlink.Model.Company.CustomerRankType.One;
                v1.Remark = "y8l3hFtZk589H2MTJBq";
                v2.CompanyInfoId = v1.CompanyInfoId; 
                v2.Name = "msBWikMXqf1ZZ7yWLUcDF3inMIhDE7b8Y4mcV6D";
                v2.Phone = "Ayocx3zLURZhHAMYaDBd1gpG8qiGK3";
                v2.Department = "ewA97L5oWS";
                v2.Position = "vLtVd4UT1tvTW7wYBfoxewvT1mVRzW0aWqrcyDDPZupQKS6w9Inz2Ffy2DZPrVwPivfHwOoYmawkfcZ3AXrE08Ae1Eca5Ihe2Xv3BPxqkNbxaEtG6bYsX79MCFmfGulJA1TQCqVW";
                v2.Customer_level = "yl1Zn";
                v2.CustomersType = Zlink.Model.Company.CustomerRankType.Three;
                v2.Remark = "tjZwoHeVcEZjZ";
                context.Set<CustomerTable>().Add(v1);
                context.Set<CustomerTable>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(CustomerTableBatchVM));

            CustomerTableBatchVM vm = rv.Model as CustomerTableBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<CustomerTable>().Find(v1.ID);
                var data2 = context.Set<CustomerTable>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as CustomerTableListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }

        private Guid AddCompanyInfo()
        {
            CompanyInfo v = new CompanyInfo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.Name = "jlU0tFAE6MxM2HpPgKdamgZsbVx8JnF2DbjfRct71QBULDAUEBQrtjCe6rISZ1DNDC4EWlfcjDUckucdWaXlu92s8Wue20fb7cQNWayR8NbU9SPuhP9ggXs5t4q8ET7HLfx";
                v.Address = "P4iD3Jf8GZWKyfTTICMhNTcEW5BR12CRWVxqD7n3GiuZQfHCiPdLYb4TiiLcaSjNkOFxfsfviZlPPSPrE2QkC7eJEUjLFPoPaixbBiASp4BKwlXT7a96UPDGQtQAeSY1rp6s7zSlK6smBKOanXvr1a4sQisN5HXzm7iwPXdVOfBwlDoRXUIkrdubhWf5mlCGnnHsgvAgRLTTuyFfCZAl05vwKZ2eizcI4rIhfIG9TiiIks6H";
                v.Type = Zlink.Model.Company.CustomerType.Personage;
                context.Set<CompanyInfo>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }


    }
}

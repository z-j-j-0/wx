using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.Company.Controllers;
using Zlink.ViewModel.Company.CompanyInfoVMs;
using Zlink.Model.Company;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class CompanyInfoControllerTest
    {
        private CompanyInfoController _controller;
        private string _seed;

        public CompanyInfoControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<CompanyInfoController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as CompanyInfoListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(CompanyInfoVM));

            CompanyInfoVM vm = rv.Model as CompanyInfoVM;
            CompanyInfo v = new CompanyInfo();
			
            v.Name = "Y1pmzBao0oe9lUHSjHkHf9zt8BK";
            v.Address = "XY6Wb0RZIvtAcKo3jtld2yzJtPlHkANBVwF8QytyPy7sHHsf9JvtR2ajYnPkP";
            v.Type = Zlink.Model.Company.CustomerType.Bank;
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<CompanyInfo>().Find(v.ID);
				
                Assert.AreEqual(data.Name, "Y1pmzBao0oe9lUHSjHkHf9zt8BK");
                Assert.AreEqual(data.Address, "XY6Wb0RZIvtAcKo3jtld2yzJtPlHkANBVwF8QytyPy7sHHsf9JvtR2ajYnPkP");
                Assert.AreEqual(data.Type, Zlink.Model.Company.CustomerType.Bank);
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            CompanyInfo v = new CompanyInfo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.Name = "Y1pmzBao0oe9lUHSjHkHf9zt8BK";
                v.Address = "XY6Wb0RZIvtAcKo3jtld2yzJtPlHkANBVwF8QytyPy7sHHsf9JvtR2ajYnPkP";
                v.Type = Zlink.Model.Company.CustomerType.Bank;
                context.Set<CompanyInfo>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(CompanyInfoVM));

            CompanyInfoVM vm = rv.Model as CompanyInfoVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new CompanyInfo();
            v.ID = vm.Entity.ID;
       		
            v.Name = "wgMJFrgCvJe0sScrFoLUQ6p9Y96Ofg0sf8XKRb1h1NWUK7lNWGReNtUbL2phi9wvXCiehvoUeX53TlzGFquul9aHKwT6zqoihsAXQda9YrKc7z9XLGBOB6MaOzbk0NBgytP13NVO4KwKnqpHJJAP3uJzk5z8ybzUGS9PExYyYAROP5YA8OYu51ayRIsrOPfl9crAW9oSLdM6ZPIop8eKwJOj5Y4sAD12iGvihHUORmJLjF30v00BeN";
            v.Address = "MxiRVM9Pcqgju4KfJriUQrnYcDkn7iIth7KDVVmoqnepCbnAU0s9HYbuABv7qIN0h33LR7cEsxTxM5hnpYJmddff11nWd0F1JkjiPW3x3VPKfidCPWYFOKU0zaswEHbS6RgddUdGHMjLGRCRTJrAlzkN2gqd2bqiTf91lzojSDoUByWuWsmY1N0CWdKBFvqkkgMp6hLTYm9RtbUnzdizFPyfEzDAoOxzGkR7uIdKL7zQ1gk";
            v.Type = Zlink.Model.Company.CustomerType.School;
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.Name", "");
            vm.FC.Add("Entity.Address", "");
            vm.FC.Add("Entity.Type", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<CompanyInfo>().Find(v.ID);
 				
                Assert.AreEqual(data.Name, "wgMJFrgCvJe0sScrFoLUQ6p9Y96Ofg0sf8XKRb1h1NWUK7lNWGReNtUbL2phi9wvXCiehvoUeX53TlzGFquul9aHKwT6zqoihsAXQda9YrKc7z9XLGBOB6MaOzbk0NBgytP13NVO4KwKnqpHJJAP3uJzk5z8ybzUGS9PExYyYAROP5YA8OYu51ayRIsrOPfl9crAW9oSLdM6ZPIop8eKwJOj5Y4sAD12iGvihHUORmJLjF30v00BeN");
                Assert.AreEqual(data.Address, "MxiRVM9Pcqgju4KfJriUQrnYcDkn7iIth7KDVVmoqnepCbnAU0s9HYbuABv7qIN0h33LR7cEsxTxM5hnpYJmddff11nWd0F1JkjiPW3x3VPKfidCPWYFOKU0zaswEHbS6RgddUdGHMjLGRCRTJrAlzkN2gqd2bqiTf91lzojSDoUByWuWsmY1N0CWdKBFvqkkgMp6hLTYm9RtbUnzdizFPyfEzDAoOxzGkR7uIdKL7zQ1gk");
                Assert.AreEqual(data.Type, Zlink.Model.Company.CustomerType.School);
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            CompanyInfo v = new CompanyInfo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.Name = "Y1pmzBao0oe9lUHSjHkHf9zt8BK";
                v.Address = "XY6Wb0RZIvtAcKo3jtld2yzJtPlHkANBVwF8QytyPy7sHHsf9JvtR2ajYnPkP";
                v.Type = Zlink.Model.Company.CustomerType.Bank;
                context.Set<CompanyInfo>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(CompanyInfoVM));

            CompanyInfoVM vm = rv.Model as CompanyInfoVM;
            v = new CompanyInfo();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<CompanyInfo>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            CompanyInfo v = new CompanyInfo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.Name = "Y1pmzBao0oe9lUHSjHkHf9zt8BK";
                v.Address = "XY6Wb0RZIvtAcKo3jtld2yzJtPlHkANBVwF8QytyPy7sHHsf9JvtR2ajYnPkP";
                v.Type = Zlink.Model.Company.CustomerType.Bank;
                context.Set<CompanyInfo>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            CompanyInfo v1 = new CompanyInfo();
            CompanyInfo v2 = new CompanyInfo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Name = "Y1pmzBao0oe9lUHSjHkHf9zt8BK";
                v1.Address = "XY6Wb0RZIvtAcKo3jtld2yzJtPlHkANBVwF8QytyPy7sHHsf9JvtR2ajYnPkP";
                v1.Type = Zlink.Model.Company.CustomerType.Bank;
                v2.Name = "wgMJFrgCvJe0sScrFoLUQ6p9Y96Ofg0sf8XKRb1h1NWUK7lNWGReNtUbL2phi9wvXCiehvoUeX53TlzGFquul9aHKwT6zqoihsAXQda9YrKc7z9XLGBOB6MaOzbk0NBgytP13NVO4KwKnqpHJJAP3uJzk5z8ybzUGS9PExYyYAROP5YA8OYu51ayRIsrOPfl9crAW9oSLdM6ZPIop8eKwJOj5Y4sAD12iGvihHUORmJLjF30v00BeN";
                v2.Address = "MxiRVM9Pcqgju4KfJriUQrnYcDkn7iIth7KDVVmoqnepCbnAU0s9HYbuABv7qIN0h33LR7cEsxTxM5hnpYJmddff11nWd0F1JkjiPW3x3VPKfidCPWYFOKU0zaswEHbS6RgddUdGHMjLGRCRTJrAlzkN2gqd2bqiTf91lzojSDoUByWuWsmY1N0CWdKBFvqkkgMp6hLTYm9RtbUnzdizFPyfEzDAoOxzGkR7uIdKL7zQ1gk";
                v2.Type = Zlink.Model.Company.CustomerType.School;
                context.Set<CompanyInfo>().Add(v1);
                context.Set<CompanyInfo>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(CompanyInfoBatchVM));

            CompanyInfoBatchVM vm = rv.Model as CompanyInfoBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.LinkedVM.Name = "QLrYrMakRNeVGBHU5FXAFATqzdKqLQ2e31SbfZi2LHsjoc97JhVWlyQ5MOuVbzrh6oNWBR7uLTEp52n";
            vm.LinkedVM.Address = "7ugOht8YstDDmJDXX";
            vm.LinkedVM.Type = Zlink.Model.Company.CustomerType.School;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("LinkedVM.Name", "");
            vm.FC.Add("LinkedVM.Address", "");
            vm.FC.Add("LinkedVM.Type", "");
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<CompanyInfo>().Find(v1.ID);
                var data2 = context.Set<CompanyInfo>().Find(v2.ID);
 				
                Assert.AreEqual(data1.Name, "QLrYrMakRNeVGBHU5FXAFATqzdKqLQ2e31SbfZi2LHsjoc97JhVWlyQ5MOuVbzrh6oNWBR7uLTEp52n");
                Assert.AreEqual(data2.Name, "QLrYrMakRNeVGBHU5FXAFATqzdKqLQ2e31SbfZi2LHsjoc97JhVWlyQ5MOuVbzrh6oNWBR7uLTEp52n");
                Assert.AreEqual(data1.Address, "7ugOht8YstDDmJDXX");
                Assert.AreEqual(data2.Address, "7ugOht8YstDDmJDXX");
                Assert.AreEqual(data1.Type, Zlink.Model.Company.CustomerType.School);
                Assert.AreEqual(data2.Type, Zlink.Model.Company.CustomerType.School);
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            CompanyInfo v1 = new CompanyInfo();
            CompanyInfo v2 = new CompanyInfo();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Name = "Y1pmzBao0oe9lUHSjHkHf9zt8BK";
                v1.Address = "XY6Wb0RZIvtAcKo3jtld2yzJtPlHkANBVwF8QytyPy7sHHsf9JvtR2ajYnPkP";
                v1.Type = Zlink.Model.Company.CustomerType.Bank;
                v2.Name = "wgMJFrgCvJe0sScrFoLUQ6p9Y96Ofg0sf8XKRb1h1NWUK7lNWGReNtUbL2phi9wvXCiehvoUeX53TlzGFquul9aHKwT6zqoihsAXQda9YrKc7z9XLGBOB6MaOzbk0NBgytP13NVO4KwKnqpHJJAP3uJzk5z8ybzUGS9PExYyYAROP5YA8OYu51ayRIsrOPfl9crAW9oSLdM6ZPIop8eKwJOj5Y4sAD12iGvihHUORmJLjF30v00BeN";
                v2.Address = "MxiRVM9Pcqgju4KfJriUQrnYcDkn7iIth7KDVVmoqnepCbnAU0s9HYbuABv7qIN0h33LR7cEsxTxM5hnpYJmddff11nWd0F1JkjiPW3x3VPKfidCPWYFOKU0zaswEHbS6RgddUdGHMjLGRCRTJrAlzkN2gqd2bqiTf91lzojSDoUByWuWsmY1N0CWdKBFvqkkgMp6hLTYm9RtbUnzdizFPyfEzDAoOxzGkR7uIdKL7zQ1gk";
                v2.Type = Zlink.Model.Company.CustomerType.School;
                context.Set<CompanyInfo>().Add(v1);
                context.Set<CompanyInfo>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(CompanyInfoBatchVM));

            CompanyInfoBatchVM vm = rv.Model as CompanyInfoBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<CompanyInfo>().Find(v1.ID);
                var data2 = context.Set<CompanyInfo>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as CompanyInfoListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }


    }
}

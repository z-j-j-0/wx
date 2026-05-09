using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.payment.Controllers;
using Zlink.ViewModel.payment.PaymentLogVMs;
using Zlink.Model.Payment;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class PaymentLogControllerTest
    {
        private PaymentLogController _controller;
        private string _seed;

        public PaymentLogControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<PaymentLogController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as PaymentLogListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(PaymentLogVM));

            PaymentLogVM vm = rv.Model as PaymentLogVM;
            PaymentLog v = new PaymentLog();
			
            v.SerialNo = "5GXUyrNgUPtNa5Btgt";
            v.Amount = 75;
            v.OriginalAmount = 30;
            v.DiscountAmount = 63;
            v.Success = true;
            v.TargetId = "hWX9F4oDdN9PCM4Mk";
            v.LogType = "sqM6M2XFD9ywV";
            v.RawReq = "SEEmHl1jVLcR";
            v.TradeNo = "vOWOqJxJ";
            v.PayedTime = DateTime.Parse("2023-04-11 16:11:32");
            v.CallBackRaw = "dsET1cMcPj2A9XdC";
            v.ApiName = "bK2Ansj4BjhRn";
            v.Remark = "xK0bEUOHrmCJ6urqHzz";
            v.Paramters = "SSj5oz3Wsaf";
            v.PaymentMethod = "iL0q59qVr";
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<PaymentLog>().Find(v.ID);
				
                Assert.AreEqual(data.SerialNo, "5GXUyrNgUPtNa5Btgt");
                Assert.AreEqual(data.Amount, 75);
                Assert.AreEqual(data.OriginalAmount, 30);
                Assert.AreEqual(data.DiscountAmount, 63);
                Assert.AreEqual(data.Success, true);
                Assert.AreEqual(data.TargetId, "hWX9F4oDdN9PCM4Mk");
                Assert.AreEqual(data.LogType, "sqM6M2XFD9ywV");
                Assert.AreEqual(data.RawReq, "SEEmHl1jVLcR");
                Assert.AreEqual(data.TradeNo, "vOWOqJxJ");
                Assert.AreEqual(data.PayedTime, DateTime.Parse("2023-04-11 16:11:32"));
                Assert.AreEqual(data.CallBackRaw, "dsET1cMcPj2A9XdC");
                Assert.AreEqual(data.ApiName, "bK2Ansj4BjhRn");
                Assert.AreEqual(data.Remark, "xK0bEUOHrmCJ6urqHzz");
                Assert.AreEqual(data.Paramters, "SSj5oz3Wsaf");
                Assert.AreEqual(data.PaymentMethod, "iL0q59qVr");
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            PaymentLog v = new PaymentLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.SerialNo = "5GXUyrNgUPtNa5Btgt";
                v.Amount = 75;
                v.OriginalAmount = 30;
                v.DiscountAmount = 63;
                v.Success = true;
                v.TargetId = "hWX9F4oDdN9PCM4Mk";
                v.LogType = "sqM6M2XFD9ywV";
                v.RawReq = "SEEmHl1jVLcR";
                v.TradeNo = "vOWOqJxJ";
                v.PayedTime = DateTime.Parse("2023-04-11 16:11:32");
                v.CallBackRaw = "dsET1cMcPj2A9XdC";
                v.ApiName = "bK2Ansj4BjhRn";
                v.Remark = "xK0bEUOHrmCJ6urqHzz";
                v.Paramters = "SSj5oz3Wsaf";
                v.PaymentMethod = "iL0q59qVr";
                context.Set<PaymentLog>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(PaymentLogVM));

            PaymentLogVM vm = rv.Model as PaymentLogVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new PaymentLog();
            v.ID = vm.Entity.ID;
       		
            v.SerialNo = "5uqU";
            v.Amount = 87;
            v.OriginalAmount = 81;
            v.DiscountAmount = 78;
            v.Success = true;
            v.TargetId = "0MCa1LhF0lj0Nt";
            v.LogType = "t9XDE";
            v.RawReq = "6mA1EBDtlZE5FjyeI1h";
            v.TradeNo = "fG1pk73RrHJ";
            v.PayedTime = DateTime.Parse("2024-01-20 16:11:32");
            v.CallBackRaw = "PFw";
            v.ApiName = "O5QVvpmY";
            v.Remark = "iK78lC3y";
            v.Paramters = "EPHwEJor";
            v.PaymentMethod = "ulSS8Va6shOT8nX";
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.SerialNo", "");
            vm.FC.Add("Entity.Amount", "");
            vm.FC.Add("Entity.OriginalAmount", "");
            vm.FC.Add("Entity.DiscountAmount", "");
            vm.FC.Add("Entity.Success", "");
            vm.FC.Add("Entity.TargetId", "");
            vm.FC.Add("Entity.LogType", "");
            vm.FC.Add("Entity.RawReq", "");
            vm.FC.Add("Entity.TradeNo", "");
            vm.FC.Add("Entity.PayedTime", "");
            vm.FC.Add("Entity.CallBackRaw", "");
            vm.FC.Add("Entity.ApiName", "");
            vm.FC.Add("Entity.Remark", "");
            vm.FC.Add("Entity.Paramters", "");
            vm.FC.Add("Entity.PaymentMethod", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<PaymentLog>().Find(v.ID);
 				
                Assert.AreEqual(data.SerialNo, "5uqU");
                Assert.AreEqual(data.Amount, 87);
                Assert.AreEqual(data.OriginalAmount, 81);
                Assert.AreEqual(data.DiscountAmount, 78);
                Assert.AreEqual(data.Success, true);
                Assert.AreEqual(data.TargetId, "0MCa1LhF0lj0Nt");
                Assert.AreEqual(data.LogType, "t9XDE");
                Assert.AreEqual(data.RawReq, "6mA1EBDtlZE5FjyeI1h");
                Assert.AreEqual(data.TradeNo, "fG1pk73RrHJ");
                Assert.AreEqual(data.PayedTime, DateTime.Parse("2024-01-20 16:11:32"));
                Assert.AreEqual(data.CallBackRaw, "PFw");
                Assert.AreEqual(data.ApiName, "O5QVvpmY");
                Assert.AreEqual(data.Remark, "iK78lC3y");
                Assert.AreEqual(data.Paramters, "EPHwEJor");
                Assert.AreEqual(data.PaymentMethod, "ulSS8Va6shOT8nX");
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            PaymentLog v = new PaymentLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.SerialNo = "5GXUyrNgUPtNa5Btgt";
                v.Amount = 75;
                v.OriginalAmount = 30;
                v.DiscountAmount = 63;
                v.Success = true;
                v.TargetId = "hWX9F4oDdN9PCM4Mk";
                v.LogType = "sqM6M2XFD9ywV";
                v.RawReq = "SEEmHl1jVLcR";
                v.TradeNo = "vOWOqJxJ";
                v.PayedTime = DateTime.Parse("2023-04-11 16:11:32");
                v.CallBackRaw = "dsET1cMcPj2A9XdC";
                v.ApiName = "bK2Ansj4BjhRn";
                v.Remark = "xK0bEUOHrmCJ6urqHzz";
                v.Paramters = "SSj5oz3Wsaf";
                v.PaymentMethod = "iL0q59qVr";
                context.Set<PaymentLog>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(PaymentLogVM));

            PaymentLogVM vm = rv.Model as PaymentLogVM;
            v = new PaymentLog();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<PaymentLog>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            PaymentLog v = new PaymentLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.SerialNo = "5GXUyrNgUPtNa5Btgt";
                v.Amount = 75;
                v.OriginalAmount = 30;
                v.DiscountAmount = 63;
                v.Success = true;
                v.TargetId = "hWX9F4oDdN9PCM4Mk";
                v.LogType = "sqM6M2XFD9ywV";
                v.RawReq = "SEEmHl1jVLcR";
                v.TradeNo = "vOWOqJxJ";
                v.PayedTime = DateTime.Parse("2023-04-11 16:11:32");
                v.CallBackRaw = "dsET1cMcPj2A9XdC";
                v.ApiName = "bK2Ansj4BjhRn";
                v.Remark = "xK0bEUOHrmCJ6urqHzz";
                v.Paramters = "SSj5oz3Wsaf";
                v.PaymentMethod = "iL0q59qVr";
                context.Set<PaymentLog>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            PaymentLog v1 = new PaymentLog();
            PaymentLog v2 = new PaymentLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.SerialNo = "5GXUyrNgUPtNa5Btgt";
                v1.Amount = 75;
                v1.OriginalAmount = 30;
                v1.DiscountAmount = 63;
                v1.Success = true;
                v1.TargetId = "hWX9F4oDdN9PCM4Mk";
                v1.LogType = "sqM6M2XFD9ywV";
                v1.RawReq = "SEEmHl1jVLcR";
                v1.TradeNo = "vOWOqJxJ";
                v1.PayedTime = DateTime.Parse("2023-04-11 16:11:32");
                v1.CallBackRaw = "dsET1cMcPj2A9XdC";
                v1.ApiName = "bK2Ansj4BjhRn";
                v1.Remark = "xK0bEUOHrmCJ6urqHzz";
                v1.Paramters = "SSj5oz3Wsaf";
                v1.PaymentMethod = "iL0q59qVr";
                v2.SerialNo = "5uqU";
                v2.Amount = 87;
                v2.OriginalAmount = 81;
                v2.DiscountAmount = 78;
                v2.Success = true;
                v2.TargetId = "0MCa1LhF0lj0Nt";
                v2.LogType = "t9XDE";
                v2.RawReq = "6mA1EBDtlZE5FjyeI1h";
                v2.TradeNo = "fG1pk73RrHJ";
                v2.PayedTime = DateTime.Parse("2024-01-20 16:11:32");
                v2.CallBackRaw = "PFw";
                v2.ApiName = "O5QVvpmY";
                v2.Remark = "iK78lC3y";
                v2.Paramters = "EPHwEJor";
                v2.PaymentMethod = "ulSS8Va6shOT8nX";
                context.Set<PaymentLog>().Add(v1);
                context.Set<PaymentLog>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(PaymentLogBatchVM));

            PaymentLogBatchVM vm = rv.Model as PaymentLogBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<PaymentLog>().Find(v1.ID);
                var data2 = context.Set<PaymentLog>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            PaymentLog v1 = new PaymentLog();
            PaymentLog v2 = new PaymentLog();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.SerialNo = "5GXUyrNgUPtNa5Btgt";
                v1.Amount = 75;
                v1.OriginalAmount = 30;
                v1.DiscountAmount = 63;
                v1.Success = true;
                v1.TargetId = "hWX9F4oDdN9PCM4Mk";
                v1.LogType = "sqM6M2XFD9ywV";
                v1.RawReq = "SEEmHl1jVLcR";
                v1.TradeNo = "vOWOqJxJ";
                v1.PayedTime = DateTime.Parse("2023-04-11 16:11:32");
                v1.CallBackRaw = "dsET1cMcPj2A9XdC";
                v1.ApiName = "bK2Ansj4BjhRn";
                v1.Remark = "xK0bEUOHrmCJ6urqHzz";
                v1.Paramters = "SSj5oz3Wsaf";
                v1.PaymentMethod = "iL0q59qVr";
                v2.SerialNo = "5uqU";
                v2.Amount = 87;
                v2.OriginalAmount = 81;
                v2.DiscountAmount = 78;
                v2.Success = true;
                v2.TargetId = "0MCa1LhF0lj0Nt";
                v2.LogType = "t9XDE";
                v2.RawReq = "6mA1EBDtlZE5FjyeI1h";
                v2.TradeNo = "fG1pk73RrHJ";
                v2.PayedTime = DateTime.Parse("2024-01-20 16:11:32");
                v2.CallBackRaw = "PFw";
                v2.ApiName = "O5QVvpmY";
                v2.Remark = "iK78lC3y";
                v2.Paramters = "EPHwEJor";
                v2.PaymentMethod = "ulSS8Va6shOT8nX";
                context.Set<PaymentLog>().Add(v1);
                context.Set<PaymentLog>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(PaymentLogBatchVM));

            PaymentLogBatchVM vm = rv.Model as PaymentLogBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<PaymentLog>().Find(v1.ID);
                var data2 = context.Set<PaymentLog>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as PaymentLogListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }


    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.account.Controllers;
using Zlink.ViewModel.account.OauthVMs;
using Zlink.Model.Accounts;
using Zlink.Web.DataAccess;
using Zlink.Model.Account;

namespace Zlink.Web.Test
{
    [TestClass]
    public class OauthControllerTest
    {
        private OauthController _controller;
        private string _seed;

        public OauthControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<OauthController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as OauthListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(OauthVM));

            OauthVM vm = rv.Model as OauthVM;
            Oauth v = new Oauth();
			
            v.Source = "TcUF0xCMicr8J9LNNX9qrcYb58PA72EClPyFTHkV2Iad8IVR580zb89YWHtKkP6utCPC31S1Hfm8eduJbZ9KT9mipQANCLEgoOAwQ5gruI2vW9lepVZdI3Sk17FB6nwvHgUgjz31w7nlC48sfY8";
            v.OpenId = "OzmsN9AoTcQGy6rVeoswsF0R7RGsTiMaPO2yrMSdXgGhye7HYRzqgoDTKiLUALXlIO2HIl2Nz2gn8P2j5OPmAWQM5pzuCm1PawCEvSIuQQmYuXVNxloX7xRXGtYygmeMI500yT5rGdNUdmv4eMB4Am2jk1Msh5zK2x8i2CjF9Cv72iz26rpAnUGeH6h63aULIiJvyl7AyIA0dCU8nwF5CyuOfnB4QJmRpKtWI6teAdfq9icRYqreo4W3bw5XWS3nesK8sT9jhJ64ZuaxlNESU6itWxY13WTP0t2ij03Who5Q9c1MskZBAlyGMcl5ilvVIj15utNUo7yvWuviQvIB83A6nHxDtnHHcM";
            v.TargetUserId = AddFrameworkUserBase();
            v.Params = "MBo28Q0RQIGJ";
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<Oauth>().Find(v.ID);
				
                Assert.AreEqual(data.Source, "TcUF0xCMicr8J9LNNX9qrcYb58PA72EClPyFTHkV2Iad8IVR580zb89YWHtKkP6utCPC31S1Hfm8eduJbZ9KT9mipQANCLEgoOAwQ5gruI2vW9lepVZdI3Sk17FB6nwvHgUgjz31w7nlC48sfY8");
                Assert.AreEqual(data.OpenId, "OzmsN9AoTcQGy6rVeoswsF0R7RGsTiMaPO2yrMSdXgGhye7HYRzqgoDTKiLUALXlIO2HIl2Nz2gn8P2j5OPmAWQM5pzuCm1PawCEvSIuQQmYuXVNxloX7xRXGtYygmeMI500yT5rGdNUdmv4eMB4Am2jk1Msh5zK2x8i2CjF9Cv72iz26rpAnUGeH6h63aULIiJvyl7AyIA0dCU8nwF5CyuOfnB4QJmRpKtWI6teAdfq9icRYqreo4W3bw5XWS3nesK8sT9jhJ64ZuaxlNESU6itWxY13WTP0t2ij03Who5Q9c1MskZBAlyGMcl5ilvVIj15utNUo7yvWuviQvIB83A6nHxDtnHHcM");
                Assert.AreEqual(data.Params, "MBo28Q0RQIGJ");
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            Oauth v = new Oauth();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.Source = "TcUF0xCMicr8J9LNNX9qrcYb58PA72EClPyFTHkV2Iad8IVR580zb89YWHtKkP6utCPC31S1Hfm8eduJbZ9KT9mipQANCLEgoOAwQ5gruI2vW9lepVZdI3Sk17FB6nwvHgUgjz31w7nlC48sfY8";
                v.OpenId = "OzmsN9AoTcQGy6rVeoswsF0R7RGsTiMaPO2yrMSdXgGhye7HYRzqgoDTKiLUALXlIO2HIl2Nz2gn8P2j5OPmAWQM5pzuCm1PawCEvSIuQQmYuXVNxloX7xRXGtYygmeMI500yT5rGdNUdmv4eMB4Am2jk1Msh5zK2x8i2CjF9Cv72iz26rpAnUGeH6h63aULIiJvyl7AyIA0dCU8nwF5CyuOfnB4QJmRpKtWI6teAdfq9icRYqreo4W3bw5XWS3nesK8sT9jhJ64ZuaxlNESU6itWxY13WTP0t2ij03Who5Q9c1MskZBAlyGMcl5ilvVIj15utNUo7yvWuviQvIB83A6nHxDtnHHcM";
                v.TargetUserId = AddFrameworkUserBase();
                v.Params = "MBo28Q0RQIGJ";
                context.Set<Oauth>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(OauthVM));

            OauthVM vm = rv.Model as OauthVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new Oauth();
            v.ID = vm.Entity.ID;
       		
            v.Source = "LTmVwYDbPKjXDBqCe8f5INHHngk0AqiKmlsFHB8blypfoaRoatLd4VwEIbMQvbLcLyY1bjK6HsqZCnCgFUTHaTn0bvc2lVwDaBb9lnyoTdWFfe0H";
            v.OpenId = "urehYJfQ8CW22cNm2dl6JKzsscIfyuizlHG6EcYQN6VRGM5C9LxpGYF3rvfTmk2Tr6QMy7hnXosAROGxsc4zK8mSW3Rcjp3C4EBhVK6ENCLwSqOKLIf495Z0ZNOEzOjCo7fRYoRYK7AfdYZFYpjfIDzAXArxwGqyHayxbylTJQEqA9gGCg4w24wUQ45";
            v.Params = "UFWJ";
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.Source", "");
            vm.FC.Add("Entity.OpenId", "");
            vm.FC.Add("Entity.TargetUserId", "");
            vm.FC.Add("Entity.Params", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<Oauth>().Find(v.ID);
 				
                Assert.AreEqual(data.Source, "LTmVwYDbPKjXDBqCe8f5INHHngk0AqiKmlsFHB8blypfoaRoatLd4VwEIbMQvbLcLyY1bjK6HsqZCnCgFUTHaTn0bvc2lVwDaBb9lnyoTdWFfe0H");
                Assert.AreEqual(data.OpenId, "urehYJfQ8CW22cNm2dl6JKzsscIfyuizlHG6EcYQN6VRGM5C9LxpGYF3rvfTmk2Tr6QMy7hnXosAROGxsc4zK8mSW3Rcjp3C4EBhVK6ENCLwSqOKLIf495Z0ZNOEzOjCo7fRYoRYK7AfdYZFYpjfIDzAXArxwGqyHayxbylTJQEqA9gGCg4w24wUQ45");
                Assert.AreEqual(data.Params, "UFWJ");
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            Oauth v = new Oauth();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.Source = "TcUF0xCMicr8J9LNNX9qrcYb58PA72EClPyFTHkV2Iad8IVR580zb89YWHtKkP6utCPC31S1Hfm8eduJbZ9KT9mipQANCLEgoOAwQ5gruI2vW9lepVZdI3Sk17FB6nwvHgUgjz31w7nlC48sfY8";
                v.OpenId = "OzmsN9AoTcQGy6rVeoswsF0R7RGsTiMaPO2yrMSdXgGhye7HYRzqgoDTKiLUALXlIO2HIl2Nz2gn8P2j5OPmAWQM5pzuCm1PawCEvSIuQQmYuXVNxloX7xRXGtYygmeMI500yT5rGdNUdmv4eMB4Am2jk1Msh5zK2x8i2CjF9Cv72iz26rpAnUGeH6h63aULIiJvyl7AyIA0dCU8nwF5CyuOfnB4QJmRpKtWI6teAdfq9icRYqreo4W3bw5XWS3nesK8sT9jhJ64ZuaxlNESU6itWxY13WTP0t2ij03Who5Q9c1MskZBAlyGMcl5ilvVIj15utNUo7yvWuviQvIB83A6nHxDtnHHcM";
                v.TargetUserId = AddFrameworkUserBase();
                v.Params = "MBo28Q0RQIGJ";
                context.Set<Oauth>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(OauthVM));

            OauthVM vm = rv.Model as OauthVM;
            v = new Oauth();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<Oauth>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            Oauth v = new Oauth();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.Source = "TcUF0xCMicr8J9LNNX9qrcYb58PA72EClPyFTHkV2Iad8IVR580zb89YWHtKkP6utCPC31S1Hfm8eduJbZ9KT9mipQANCLEgoOAwQ5gruI2vW9lepVZdI3Sk17FB6nwvHgUgjz31w7nlC48sfY8";
                v.OpenId = "OzmsN9AoTcQGy6rVeoswsF0R7RGsTiMaPO2yrMSdXgGhye7HYRzqgoDTKiLUALXlIO2HIl2Nz2gn8P2j5OPmAWQM5pzuCm1PawCEvSIuQQmYuXVNxloX7xRXGtYygmeMI500yT5rGdNUdmv4eMB4Am2jk1Msh5zK2x8i2CjF9Cv72iz26rpAnUGeH6h63aULIiJvyl7AyIA0dCU8nwF5CyuOfnB4QJmRpKtWI6teAdfq9icRYqreo4W3bw5XWS3nesK8sT9jhJ64ZuaxlNESU6itWxY13WTP0t2ij03Who5Q9c1MskZBAlyGMcl5ilvVIj15utNUo7yvWuviQvIB83A6nHxDtnHHcM";
                v.TargetUserId = AddFrameworkUserBase();
                v.Params = "MBo28Q0RQIGJ";
                context.Set<Oauth>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            Oauth v1 = new Oauth();
            Oauth v2 = new Oauth();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Source = "TcUF0xCMicr8J9LNNX9qrcYb58PA72EClPyFTHkV2Iad8IVR580zb89YWHtKkP6utCPC31S1Hfm8eduJbZ9KT9mipQANCLEgoOAwQ5gruI2vW9lepVZdI3Sk17FB6nwvHgUgjz31w7nlC48sfY8";
                v1.OpenId = "OzmsN9AoTcQGy6rVeoswsF0R7RGsTiMaPO2yrMSdXgGhye7HYRzqgoDTKiLUALXlIO2HIl2Nz2gn8P2j5OPmAWQM5pzuCm1PawCEvSIuQQmYuXVNxloX7xRXGtYygmeMI500yT5rGdNUdmv4eMB4Am2jk1Msh5zK2x8i2CjF9Cv72iz26rpAnUGeH6h63aULIiJvyl7AyIA0dCU8nwF5CyuOfnB4QJmRpKtWI6teAdfq9icRYqreo4W3bw5XWS3nesK8sT9jhJ64ZuaxlNESU6itWxY13WTP0t2ij03Who5Q9c1MskZBAlyGMcl5ilvVIj15utNUo7yvWuviQvIB83A6nHxDtnHHcM";
                v1.TargetUserId = AddFrameworkUserBase();
                v1.Params = "MBo28Q0RQIGJ";
                v2.Source = "LTmVwYDbPKjXDBqCe8f5INHHngk0AqiKmlsFHB8blypfoaRoatLd4VwEIbMQvbLcLyY1bjK6HsqZCnCgFUTHaTn0bvc2lVwDaBb9lnyoTdWFfe0H";
                v2.OpenId = "urehYJfQ8CW22cNm2dl6JKzsscIfyuizlHG6EcYQN6VRGM5C9LxpGYF3rvfTmk2Tr6QMy7hnXosAROGxsc4zK8mSW3Rcjp3C4EBhVK6ENCLwSqOKLIf495Z0ZNOEzOjCo7fRYoRYK7AfdYZFYpjfIDzAXArxwGqyHayxbylTJQEqA9gGCg4w24wUQ45";
                v2.TargetUserId = v1.TargetUserId; 
                v2.Params = "UFWJ";
                context.Set<Oauth>().Add(v1);
                context.Set<Oauth>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(OauthBatchVM));

            OauthBatchVM vm = rv.Model as OauthBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<Oauth>().Find(v1.ID);
                var data2 = context.Set<Oauth>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            Oauth v1 = new Oauth();
            Oauth v2 = new Oauth();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Source = "TcUF0xCMicr8J9LNNX9qrcYb58PA72EClPyFTHkV2Iad8IVR580zb89YWHtKkP6utCPC31S1Hfm8eduJbZ9KT9mipQANCLEgoOAwQ5gruI2vW9lepVZdI3Sk17FB6nwvHgUgjz31w7nlC48sfY8";
                v1.OpenId = "OzmsN9AoTcQGy6rVeoswsF0R7RGsTiMaPO2yrMSdXgGhye7HYRzqgoDTKiLUALXlIO2HIl2Nz2gn8P2j5OPmAWQM5pzuCm1PawCEvSIuQQmYuXVNxloX7xRXGtYygmeMI500yT5rGdNUdmv4eMB4Am2jk1Msh5zK2x8i2CjF9Cv72iz26rpAnUGeH6h63aULIiJvyl7AyIA0dCU8nwF5CyuOfnB4QJmRpKtWI6teAdfq9icRYqreo4W3bw5XWS3nesK8sT9jhJ64ZuaxlNESU6itWxY13WTP0t2ij03Who5Q9c1MskZBAlyGMcl5ilvVIj15utNUo7yvWuviQvIB83A6nHxDtnHHcM";
                v1.TargetUserId = AddFrameworkUserBase();
                v1.Params = "MBo28Q0RQIGJ";
                v2.Source = "LTmVwYDbPKjXDBqCe8f5INHHngk0AqiKmlsFHB8blypfoaRoatLd4VwEIbMQvbLcLyY1bjK6HsqZCnCgFUTHaTn0bvc2lVwDaBb9lnyoTdWFfe0H";
                v2.OpenId = "urehYJfQ8CW22cNm2dl6JKzsscIfyuizlHG6EcYQN6VRGM5C9LxpGYF3rvfTmk2Tr6QMy7hnXosAROGxsc4zK8mSW3Rcjp3C4EBhVK6ENCLwSqOKLIf495Z0ZNOEzOjCo7fRYoRYK7AfdYZFYpjfIDzAXArxwGqyHayxbylTJQEqA9gGCg4w24wUQ45";
                v2.TargetUserId = v1.TargetUserId; 
                v2.Params = "UFWJ";
                context.Set<Oauth>().Add(v1);
                context.Set<Oauth>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(OauthBatchVM));

            OauthBatchVM vm = rv.Model as OauthBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<Oauth>().Find(v1.ID);
                var data2 = context.Set<Oauth>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as OauthListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }

        private Guid AddFileAttachment()
        {
            FileAttachment v = new FileAttachment();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.FileName = "CkE";
                v.FileExt = "E1";
                v.Path = "VMb9a0lzGqwEO38Pf";
                v.Length = 28;
                v.UploadTime = DateTime.Parse("2023-10-29 16:10:22");
                v.SaveMode = "2G1xoN0dUf77VNDYdJ";
                v.ExtraInfo = "Oy2r3QynCiccHpv";
                v.HandlerInfo = "UL4";
                context.Set<FileAttachment>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }

        private Guid AddFrameworkUserBase()
        {
            var v = new FrameworkUser();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.ITCode = "QFtXfu3Ul4uFtfE";
                v.Password = "z8RLPLhfk0vXnq";
                v.Name = "NedOVPeBlAx6LusAnSticinOJsEuJQ";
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

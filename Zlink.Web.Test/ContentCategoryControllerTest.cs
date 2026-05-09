using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.content.Controllers;
using Zlink.ViewModel.content.ContentCategoryVMs;
using Zlink.Model.Contents;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class ContentCategoryControllerTest
    {
        private ContentCategoryController _controller;
        private string _seed;

        public ContentCategoryControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<ContentCategoryController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as ContentCategoryListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(ContentCategoryVM));

            ContentCategoryVM vm = rv.Model as ContentCategoryVM;
            ContentCategory v = new ContentCategory();
			
            v.Name = "huMBkxJSp1M";
            v.SortOrder = 3;
            v.Path = "mMHZqFoPD3EU";
            v.PictureId = AddFileAttachment();
            v.ParentId = AddContentCategory();
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<ContentCategory>().Find(v.ID);
				
                Assert.AreEqual(data.Name, "huMBkxJSp1M");
                Assert.AreEqual(data.SortOrder, 3);
                Assert.AreEqual(data.Path, "mMHZqFoPD3EU");
            }

        }

        [TestMethod]
        public void EditTest()
        {
            ContentCategory v = new ContentCategory();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.Name = "huMBkxJSp1M";
                v.SortOrder = 3;
                v.Path = "mMHZqFoPD3EU";
                v.PictureId = AddFileAttachment();
                v.ParentId = AddContentCategory();
                context.Set<ContentCategory>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(ContentCategoryVM));

            ContentCategoryVM vm = rv.Model as ContentCategoryVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new ContentCategory();
            v.ID = vm.Entity.ID;
       		
            v.Name = "qiNjhp9FXnUunC";
            v.SortOrder = 17;
            v.Path = "Lcr3b";
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.Name", "");
            vm.FC.Add("Entity.SortOrder", "");
            vm.FC.Add("Entity.Path", "");
            vm.FC.Add("Entity.PictureId", "");
            vm.FC.Add("Entity.ParentId", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<ContentCategory>().Find(v.ID);
 				
                Assert.AreEqual(data.Name, "qiNjhp9FXnUunC");
                Assert.AreEqual(data.SortOrder, 17);
                Assert.AreEqual(data.Path, "Lcr3b");
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            ContentCategory v = new ContentCategory();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.Name = "huMBkxJSp1M";
                v.SortOrder = 3;
                v.Path = "mMHZqFoPD3EU";
                v.PictureId = AddFileAttachment();
                v.ParentId = AddContentCategory();
                context.Set<ContentCategory>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(ContentCategoryVM));

            ContentCategoryVM vm = rv.Model as ContentCategoryVM;
            v = new ContentCategory();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<ContentCategory>().Find(v.ID);
                Assert.AreEqual(data, null);
            }

        }


        [TestMethod]
        public void DetailsTest()
        {
            ContentCategory v = new ContentCategory();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.Name = "huMBkxJSp1M";
                v.SortOrder = 3;
                v.Path = "mMHZqFoPD3EU";
                v.PictureId = AddFileAttachment();
                v.ParentId = AddContentCategory();
                context.Set<ContentCategory>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            ContentCategory v1 = new ContentCategory();
            ContentCategory v2 = new ContentCategory();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Name = "huMBkxJSp1M";
                v1.SortOrder = 3;
                v1.Path = "mMHZqFoPD3EU";
                v1.PictureId = AddFileAttachment();
                v1.ParentId = AddContentCategory();
                v2.Name = "qiNjhp9FXnUunC";
                v2.SortOrder = 17;
                v2.Path = "Lcr3b";
                v2.PictureId = v1.PictureId; 
                v2.ParentId = v1.ParentId; 
                context.Set<ContentCategory>().Add(v1);
                context.Set<ContentCategory>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(ContentCategoryBatchVM));

            ContentCategoryBatchVM vm = rv.Model as ContentCategoryBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<ContentCategory>().Find(v1.ID);
                var data2 = context.Set<ContentCategory>().Find(v2.ID);
 				
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            ContentCategory v1 = new ContentCategory();
            ContentCategory v2 = new ContentCategory();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Name = "huMBkxJSp1M";
                v1.SortOrder = 3;
                v1.Path = "mMHZqFoPD3EU";
                v1.PictureId = AddFileAttachment();
                v1.ParentId = AddContentCategory();
                v2.Name = "qiNjhp9FXnUunC";
                v2.SortOrder = 17;
                v2.Path = "Lcr3b";
                v2.PictureId = v1.PictureId; 
                v2.ParentId = v1.ParentId; 
                context.Set<ContentCategory>().Add(v1);
                context.Set<ContentCategory>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(ContentCategoryBatchVM));

            ContentCategoryBatchVM vm = rv.Model as ContentCategoryBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<ContentCategory>().Find(v1.ID);
                var data2 = context.Set<ContentCategory>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        private Guid AddFileAttachment()
        {
            FileAttachment v = new FileAttachment();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.FileName = "p6yq9KUJk3";
                v.FileExt = "hbB4";
                v.Path = "dsnWdc0hEbvrX9Q45";
                v.Length = 61;
                v.UploadTime = DateTime.Parse("2022-08-19 10:31:53");
                v.SaveMode = "MWVtKiim";
                v.ExtraInfo = "9wR0";
                v.HandlerInfo = "8J1B1ZcUUhB6i63M";
                context.Set<FileAttachment>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }

        private Guid AddContentCategory()
        {
            ContentCategory v = new ContentCategory();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.Name = "jiuF";
                v.SortOrder = 79;
                v.Path = "jZ8GyD";
                v.PictureId = AddFileAttachment();
                context.Set<ContentCategory>().Add(v);
                context.SaveChanges();
                }
                catch{}
            }
            return v.ID;
        }


    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WalkingTec.Mvvm.Core;
using Zlink.Web.content.Controllers;
using Zlink.ViewModel.content.ContentVMs;
using Zlink.Model.Contents;
using Zlink.Web.DataAccess;


namespace Zlink.Web.Test
{
    [TestClass]
    public class ContentControllerTest
    {
        private ContentController _controller;
        private string _seed;

        public ContentControllerTest()
        {
            _seed = Guid.NewGuid().ToString();
            _controller = MockController.CreateController<ContentController>(new DataContext(_seed, DBTypeEnum.Memory), "user");
        }

        [TestMethod]
        public void SearchTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            string rv2 = _controller.Search((rv.Model as ContentListVM).Searcher);
            Assert.IsTrue(rv2.Contains("\"Code\":200"));
        }

        [TestMethod]
        public void CreateTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Create();
            Assert.IsInstanceOfType(rv.Model, typeof(ContentVM));

            ContentVM vm = rv.Model as ContentVM;
            Content v = new Content();
			
            v.Title = "T3uvQ9ucFwd";
            v.SubTitle = "b1P6H4hWtU";
            v.Intro = "RS2AGV";
            v.Contents = "cqPNHHWl";
            v.CatId = AddContentCategory();
            v.Published = false;
            v.SortOrder = 21;
            v.OnTop = false;
            v.OnHoePage = true;
            v.PictureId = AddFileAttachment();
            v.View = 49;
            v.ContentFrom = "wYEzyglRkb0bglSBs0uei6KtPQ6jLuDomDoCMs90hmhlmMsk8qNu4GgUTzSph471wL4w6RVmXUjpv0sHhAYUlxH60bhbV9kuTg8rpQm2jadSOOf6wB2nx2VZVzT7hzcNNJ1zrHQTc0X4nwichfQJ24lDTCuPyajpcK0mJFIyqoy5tSATQwua4uH07Dr2EW7n4BedIUgnCgZLpKVLVk6pMK2zrrPg6MFoon8uwZ12EO0FUpSILEfVdvUMFzuF0Qa97O2t7UZf7GAjEK5yc1386wgeqezPbfJtkyQUdneqIxBIRNQOzjB2VIKynO4IaUP0jouVoa6TWxpLqhceCtjP3XrSZLQ3LuoKEeC00NPbihgemhTRAk7PBB7BqsyTFaAIm11d0W7x0aL1ZVaidSf4roFCBR5EVp08ySEYCImJesMYAh0ZgW30zVPoAXJjx35dPco8ALqBzFNix1VslMUvao1Gek31cmEMwcC6vi50bmJ2UbrTtZ4V9yTg83ElXBIYiOu9KsMCIFXBexiRv3XNLrGukctnKfesJkCdWWBugeXYO";
            v.Editor = "Tp8QsvzyzCBbzFmqbCGwUq6fM9nOjOsaTELTx5LOfFkKzfB";
            v.PublishedTime = DateTime.Parse("2023-02-06 10:33:24");
            vm.Entity = v;
            _controller.Create(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<Content>().Find(v.ID);
				
                Assert.AreEqual(data.Title, "T3uvQ9ucFwd");
                Assert.AreEqual(data.SubTitle, "b1P6H4hWtU");
                Assert.AreEqual(data.Intro, "RS2AGV");
                Assert.AreEqual(data.Contents, "cqPNHHWl");
                Assert.AreEqual(data.Published, false);
                Assert.AreEqual(data.SortOrder, 21);
                Assert.AreEqual(data.OnTop, false);
                Assert.AreEqual(data.OnHoePage, true);
                Assert.AreEqual(data.View, 49);
                Assert.AreEqual(data.ContentFrom, "wYEzyglRkb0bglSBs0uei6KtPQ6jLuDomDoCMs90hmhlmMsk8qNu4GgUTzSph471wL4w6RVmXUjpv0sHhAYUlxH60bhbV9kuTg8rpQm2jadSOOf6wB2nx2VZVzT7hzcNNJ1zrHQTc0X4nwichfQJ24lDTCuPyajpcK0mJFIyqoy5tSATQwua4uH07Dr2EW7n4BedIUgnCgZLpKVLVk6pMK2zrrPg6MFoon8uwZ12EO0FUpSILEfVdvUMFzuF0Qa97O2t7UZf7GAjEK5yc1386wgeqezPbfJtkyQUdneqIxBIRNQOzjB2VIKynO4IaUP0jouVoa6TWxpLqhceCtjP3XrSZLQ3LuoKEeC00NPbihgemhTRAk7PBB7BqsyTFaAIm11d0W7x0aL1ZVaidSf4roFCBR5EVp08ySEYCImJesMYAh0ZgW30zVPoAXJjx35dPco8ALqBzFNix1VslMUvao1Gek31cmEMwcC6vi50bmJ2UbrTtZ4V9yTg83ElXBIYiOu9KsMCIFXBexiRv3XNLrGukctnKfesJkCdWWBugeXYO");
                Assert.AreEqual(data.Editor, "Tp8QsvzyzCBbzFmqbCGwUq6fM9nOjOsaTELTx5LOfFkKzfB");
                Assert.AreEqual(data.PublishedTime, DateTime.Parse("2023-02-06 10:33:24"));
                Assert.AreEqual(data.CreateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.CreateTime.Value).Seconds < 10);
            }

        }

        [TestMethod]
        public void EditTest()
        {
            Content v = new Content();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
       			
                v.Title = "T3uvQ9ucFwd";
                v.SubTitle = "b1P6H4hWtU";
                v.Intro = "RS2AGV";
                v.Contents = "cqPNHHWl";
                v.CatId = AddContentCategory();
                v.Published = false;
                v.SortOrder = 21;
                v.OnTop = false;
                v.OnHoePage = true;
                v.PictureId = AddFileAttachment();
                v.View = 49;
                v.ContentFrom = "wYEzyglRkb0bglSBs0uei6KtPQ6jLuDomDoCMs90hmhlmMsk8qNu4GgUTzSph471wL4w6RVmXUjpv0sHhAYUlxH60bhbV9kuTg8rpQm2jadSOOf6wB2nx2VZVzT7hzcNNJ1zrHQTc0X4nwichfQJ24lDTCuPyajpcK0mJFIyqoy5tSATQwua4uH07Dr2EW7n4BedIUgnCgZLpKVLVk6pMK2zrrPg6MFoon8uwZ12EO0FUpSILEfVdvUMFzuF0Qa97O2t7UZf7GAjEK5yc1386wgeqezPbfJtkyQUdneqIxBIRNQOzjB2VIKynO4IaUP0jouVoa6TWxpLqhceCtjP3XrSZLQ3LuoKEeC00NPbihgemhTRAk7PBB7BqsyTFaAIm11d0W7x0aL1ZVaidSf4roFCBR5EVp08ySEYCImJesMYAh0ZgW30zVPoAXJjx35dPco8ALqBzFNix1VslMUvao1Gek31cmEMwcC6vi50bmJ2UbrTtZ4V9yTg83ElXBIYiOu9KsMCIFXBexiRv3XNLrGukctnKfesJkCdWWBugeXYO";
                v.Editor = "Tp8QsvzyzCBbzFmqbCGwUq6fM9nOjOsaTELTx5LOfFkKzfB";
                v.PublishedTime = DateTime.Parse("2023-02-06 10:33:24");
                context.Set<Content>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Edit(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(ContentVM));

            ContentVM vm = rv.Model as ContentVM;
            vm.Wtm.DC = new DataContext(_seed, DBTypeEnum.Memory);
            v = new Content();
            v.ID = vm.Entity.ID;
       		
            v.Title = "jzcZ5";
            v.SubTitle = "M4KA";
            v.Intro = "iuYl";
            v.Contents = "apnYe6BQjr8f";
            v.Published = true;
            v.SortOrder = 26;
            v.OnTop = true;
            v.OnHoePage = true;
            v.View = 81;
            v.ContentFrom = "ZntQAyfyL3Dxh1WbXVatsJMGABlln0tQA8HesyUQuLIAxxvEDlF67nF985Cr5lghaoUtDkKXa8g4T87g1AtAVpbEV0w0mcYuv1a6J4NCwKrnnPDkh8dlRQjZVdcS0q0ekkzBosCltDiNtNJ2jme3ruh9BrezeJ1h";
            v.Editor = "s04";
            v.PublishedTime = DateTime.Parse("2025-01-10 10:33:24");
            vm.Entity = v;
            vm.FC = new Dictionary<string, object>();
			
            vm.FC.Add("Entity.Title", "");
            vm.FC.Add("Entity.SubTitle", "");
            vm.FC.Add("Entity.Intro", "");
            vm.FC.Add("Entity.Contents", "");
            vm.FC.Add("Entity.CatId", "");
            vm.FC.Add("Entity.Published", "");
            vm.FC.Add("Entity.SortOrder", "");
            vm.FC.Add("Entity.OnTop", "");
            vm.FC.Add("Entity.OnHoePage", "");
            vm.FC.Add("Entity.PictureId", "");
            vm.FC.Add("Entity.View", "");
            vm.FC.Add("Entity.ContentFrom", "");
            vm.FC.Add("Entity.Editor", "");
            vm.FC.Add("Entity.PublishedTime", "");
            _controller.Edit(vm);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<Content>().Find(v.ID);
 				
                Assert.AreEqual(data.Title, "jzcZ5");
                Assert.AreEqual(data.SubTitle, "M4KA");
                Assert.AreEqual(data.Intro, "iuYl");
                Assert.AreEqual(data.Contents, "apnYe6BQjr8f");
                Assert.AreEqual(data.Published, true);
                Assert.AreEqual(data.SortOrder, 26);
                Assert.AreEqual(data.OnTop, true);
                Assert.AreEqual(data.OnHoePage, true);
                Assert.AreEqual(data.View, 81);
                Assert.AreEqual(data.ContentFrom, "ZntQAyfyL3Dxh1WbXVatsJMGABlln0tQA8HesyUQuLIAxxvEDlF67nF985Cr5lghaoUtDkKXa8g4T87g1AtAVpbEV0w0mcYuv1a6J4NCwKrnnPDkh8dlRQjZVdcS0q0ekkzBosCltDiNtNJ2jme3ruh9BrezeJ1h");
                Assert.AreEqual(data.Editor, "s04");
                Assert.AreEqual(data.PublishedTime, DateTime.Parse("2025-01-10 10:33:24"));
                Assert.AreEqual(data.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data.UpdateTime.Value).Seconds < 10);
            }

        }


        [TestMethod]
        public void DeleteTest()
        {
            Content v = new Content();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
        		
                v.Title = "T3uvQ9ucFwd";
                v.SubTitle = "b1P6H4hWtU";
                v.Intro = "RS2AGV";
                v.Contents = "cqPNHHWl";
                v.CatId = AddContentCategory();
                v.Published = false;
                v.SortOrder = 21;
                v.OnTop = false;
                v.OnHoePage = true;
                v.PictureId = AddFileAttachment();
                v.View = 49;
                v.ContentFrom = "wYEzyglRkb0bglSBs0uei6KtPQ6jLuDomDoCMs90hmhlmMsk8qNu4GgUTzSph471wL4w6RVmXUjpv0sHhAYUlxH60bhbV9kuTg8rpQm2jadSOOf6wB2nx2VZVzT7hzcNNJ1zrHQTc0X4nwichfQJ24lDTCuPyajpcK0mJFIyqoy5tSATQwua4uH07Dr2EW7n4BedIUgnCgZLpKVLVk6pMK2zrrPg6MFoon8uwZ12EO0FUpSILEfVdvUMFzuF0Qa97O2t7UZf7GAjEK5yc1386wgeqezPbfJtkyQUdneqIxBIRNQOzjB2VIKynO4IaUP0jouVoa6TWxpLqhceCtjP3XrSZLQ3LuoKEeC00NPbihgemhTRAk7PBB7BqsyTFaAIm11d0W7x0aL1ZVaidSf4roFCBR5EVp08ySEYCImJesMYAh0ZgW30zVPoAXJjx35dPco8ALqBzFNix1VslMUvao1Gek31cmEMwcC6vi50bmJ2UbrTtZ4V9yTg83ElXBIYiOu9KsMCIFXBexiRv3XNLrGukctnKfesJkCdWWBugeXYO";
                v.Editor = "Tp8QsvzyzCBbzFmqbCGwUq6fM9nOjOsaTELTx5LOfFkKzfB";
                v.PublishedTime = DateTime.Parse("2023-02-06 10:33:24");
                context.Set<Content>().Add(v);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.Delete(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(ContentVM));

            ContentVM vm = rv.Model as ContentVM;
            v = new Content();
            v.ID = vm.Entity.ID;
            vm.Entity = v;
            _controller.Delete(v.ID.ToString(),null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data = context.Set<Content>().Find(v.ID);
                Assert.AreEqual(data, null);
          }

        }


        [TestMethod]
        public void DetailsTest()
        {
            Content v = new Content();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v.Title = "T3uvQ9ucFwd";
                v.SubTitle = "b1P6H4hWtU";
                v.Intro = "RS2AGV";
                v.Contents = "cqPNHHWl";
                v.CatId = AddContentCategory();
                v.Published = false;
                v.SortOrder = 21;
                v.OnTop = false;
                v.OnHoePage = true;
                v.PictureId = AddFileAttachment();
                v.View = 49;
                v.ContentFrom = "wYEzyglRkb0bglSBs0uei6KtPQ6jLuDomDoCMs90hmhlmMsk8qNu4GgUTzSph471wL4w6RVmXUjpv0sHhAYUlxH60bhbV9kuTg8rpQm2jadSOOf6wB2nx2VZVzT7hzcNNJ1zrHQTc0X4nwichfQJ24lDTCuPyajpcK0mJFIyqoy5tSATQwua4uH07Dr2EW7n4BedIUgnCgZLpKVLVk6pMK2zrrPg6MFoon8uwZ12EO0FUpSILEfVdvUMFzuF0Qa97O2t7UZf7GAjEK5yc1386wgeqezPbfJtkyQUdneqIxBIRNQOzjB2VIKynO4IaUP0jouVoa6TWxpLqhceCtjP3XrSZLQ3LuoKEeC00NPbihgemhTRAk7PBB7BqsyTFaAIm11d0W7x0aL1ZVaidSf4roFCBR5EVp08ySEYCImJesMYAh0ZgW30zVPoAXJjx35dPco8ALqBzFNix1VslMUvao1Gek31cmEMwcC6vi50bmJ2UbrTtZ4V9yTg83ElXBIYiOu9KsMCIFXBexiRv3XNLrGukctnKfesJkCdWWBugeXYO";
                v.Editor = "Tp8QsvzyzCBbzFmqbCGwUq6fM9nOjOsaTELTx5LOfFkKzfB";
                v.PublishedTime = DateTime.Parse("2023-02-06 10:33:24");
                context.Set<Content>().Add(v);
                context.SaveChanges();
            }
            PartialViewResult rv = (PartialViewResult)_controller.Details(v.ID.ToString());
            Assert.IsInstanceOfType(rv.Model, typeof(IBaseCRUDVM<TopBasePoco>));
            Assert.AreEqual(v.ID, (rv.Model as IBaseCRUDVM<TopBasePoco>).Entity.GetID());
        }

        [TestMethod]
        public void BatchEditTest()
        {
            Content v1 = new Content();
            Content v2 = new Content();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Title = "T3uvQ9ucFwd";
                v1.SubTitle = "b1P6H4hWtU";
                v1.Intro = "RS2AGV";
                v1.Contents = "cqPNHHWl";
                v1.CatId = AddContentCategory();
                v1.Published = false;
                v1.SortOrder = 21;
                v1.OnTop = false;
                v1.OnHoePage = true;
                v1.PictureId = AddFileAttachment();
                v1.View = 49;
                v1.ContentFrom = "wYEzyglRkb0bglSBs0uei6KtPQ6jLuDomDoCMs90hmhlmMsk8qNu4GgUTzSph471wL4w6RVmXUjpv0sHhAYUlxH60bhbV9kuTg8rpQm2jadSOOf6wB2nx2VZVzT7hzcNNJ1zrHQTc0X4nwichfQJ24lDTCuPyajpcK0mJFIyqoy5tSATQwua4uH07Dr2EW7n4BedIUgnCgZLpKVLVk6pMK2zrrPg6MFoon8uwZ12EO0FUpSILEfVdvUMFzuF0Qa97O2t7UZf7GAjEK5yc1386wgeqezPbfJtkyQUdneqIxBIRNQOzjB2VIKynO4IaUP0jouVoa6TWxpLqhceCtjP3XrSZLQ3LuoKEeC00NPbihgemhTRAk7PBB7BqsyTFaAIm11d0W7x0aL1ZVaidSf4roFCBR5EVp08ySEYCImJesMYAh0ZgW30zVPoAXJjx35dPco8ALqBzFNix1VslMUvao1Gek31cmEMwcC6vi50bmJ2UbrTtZ4V9yTg83ElXBIYiOu9KsMCIFXBexiRv3XNLrGukctnKfesJkCdWWBugeXYO";
                v1.Editor = "Tp8QsvzyzCBbzFmqbCGwUq6fM9nOjOsaTELTx5LOfFkKzfB";
                v1.PublishedTime = DateTime.Parse("2023-02-06 10:33:24");
                v2.Title = "jzcZ5";
                v2.SubTitle = "M4KA";
                v2.Intro = "iuYl";
                v2.Contents = "apnYe6BQjr8f";
                v2.CatId = v1.CatId; 
                v2.Published = true;
                v2.SortOrder = 26;
                v2.OnTop = true;
                v2.OnHoePage = true;
                v2.PictureId = v1.PictureId; 
                v2.View = 81;
                v2.ContentFrom = "ZntQAyfyL3Dxh1WbXVatsJMGABlln0tQA8HesyUQuLIAxxvEDlF67nF985Cr5lghaoUtDkKXa8g4T87g1AtAVpbEV0w0mcYuv1a6J4NCwKrnnPDkh8dlRQjZVdcS0q0ekkzBosCltDiNtNJ2jme3ruh9BrezeJ1h";
                v2.Editor = "s04";
                v2.PublishedTime = DateTime.Parse("2025-01-10 10:33:24");
                context.Set<Content>().Add(v1);
                context.Set<Content>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(ContentBatchVM));

            ContentBatchVM vm = rv.Model as ContentBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            
            vm.FC = new Dictionary<string, object>();
			
            _controller.DoBatchEdit(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<Content>().Find(v1.ID);
                var data2 = context.Set<Content>().Find(v2.ID);
 				
                Assert.AreEqual(data1.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data1.UpdateTime.Value).Seconds < 10);
                Assert.AreEqual(data2.UpdateBy, "user");
                Assert.IsTrue(DateTime.Now.Subtract(data2.UpdateTime.Value).Seconds < 10);
            }
        }


        [TestMethod]
        public void BatchDeleteTest()
        {
            Content v1 = new Content();
            Content v2 = new Content();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
				
                v1.Title = "T3uvQ9ucFwd";
                v1.SubTitle = "b1P6H4hWtU";
                v1.Intro = "RS2AGV";
                v1.Contents = "cqPNHHWl";
                v1.CatId = AddContentCategory();
                v1.Published = false;
                v1.SortOrder = 21;
                v1.OnTop = false;
                v1.OnHoePage = true;
                v1.PictureId = AddFileAttachment();
                v1.View = 49;
                v1.ContentFrom = "wYEzyglRkb0bglSBs0uei6KtPQ6jLuDomDoCMs90hmhlmMsk8qNu4GgUTzSph471wL4w6RVmXUjpv0sHhAYUlxH60bhbV9kuTg8rpQm2jadSOOf6wB2nx2VZVzT7hzcNNJ1zrHQTc0X4nwichfQJ24lDTCuPyajpcK0mJFIyqoy5tSATQwua4uH07Dr2EW7n4BedIUgnCgZLpKVLVk6pMK2zrrPg6MFoon8uwZ12EO0FUpSILEfVdvUMFzuF0Qa97O2t7UZf7GAjEK5yc1386wgeqezPbfJtkyQUdneqIxBIRNQOzjB2VIKynO4IaUP0jouVoa6TWxpLqhceCtjP3XrSZLQ3LuoKEeC00NPbihgemhTRAk7PBB7BqsyTFaAIm11d0W7x0aL1ZVaidSf4roFCBR5EVp08ySEYCImJesMYAh0ZgW30zVPoAXJjx35dPco8ALqBzFNix1VslMUvao1Gek31cmEMwcC6vi50bmJ2UbrTtZ4V9yTg83ElXBIYiOu9KsMCIFXBexiRv3XNLrGukctnKfesJkCdWWBugeXYO";
                v1.Editor = "Tp8QsvzyzCBbzFmqbCGwUq6fM9nOjOsaTELTx5LOfFkKzfB";
                v1.PublishedTime = DateTime.Parse("2023-02-06 10:33:24");
                v2.Title = "jzcZ5";
                v2.SubTitle = "M4KA";
                v2.Intro = "iuYl";
                v2.Contents = "apnYe6BQjr8f";
                v2.CatId = v1.CatId; 
                v2.Published = true;
                v2.SortOrder = 26;
                v2.OnTop = true;
                v2.OnHoePage = true;
                v2.PictureId = v1.PictureId; 
                v2.View = 81;
                v2.ContentFrom = "ZntQAyfyL3Dxh1WbXVatsJMGABlln0tQA8HesyUQuLIAxxvEDlF67nF985Cr5lghaoUtDkKXa8g4T87g1AtAVpbEV0w0mcYuv1a6J4NCwKrnnPDkh8dlRQjZVdcS0q0ekkzBosCltDiNtNJ2jme3ruh9BrezeJ1h";
                v2.Editor = "s04";
                v2.PublishedTime = DateTime.Parse("2025-01-10 10:33:24");
                context.Set<Content>().Add(v1);
                context.Set<Content>().Add(v2);
                context.SaveChanges();
            }

            PartialViewResult rv = (PartialViewResult)_controller.BatchDelete(new string[] { v1.ID.ToString(), v2.ID.ToString() });
            Assert.IsInstanceOfType(rv.Model, typeof(ContentBatchVM));

            ContentBatchVM vm = rv.Model as ContentBatchVM;
            vm.Ids = new string[] { v1.ID.ToString(), v2.ID.ToString() };
            _controller.DoBatchDelete(vm, null);

            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                var data1 = context.Set<Content>().Find(v1.ID);
                var data2 = context.Set<Content>().Find(v2.ID);
                Assert.AreEqual(data1, null);
            Assert.AreEqual(data2, null);
            }
        }

        [TestMethod]
        public void ExportTest()
        {
            PartialViewResult rv = (PartialViewResult)_controller.Index();
            Assert.IsInstanceOfType(rv.Model, typeof(IBasePagedListVM<TopBasePoco, BaseSearcher>));
            IActionResult rv2 = _controller.ExportExcel(rv.Model as ContentListVM);
            Assert.IsTrue((rv2 as FileContentResult).FileContents.Length > 0);
        }

        private Guid AddFileAttachment()
        {
            FileAttachment v = new FileAttachment();
            using (var context = new DataContext(_seed, DBTypeEnum.Memory))
            {
                try{

                v.FileName = "ReicCgxChzJFG5mZs2f";
                v.FileExt = "9wp8c";
                v.Path = "Va5lFKo7R1tJOb";
                v.Length = 88;
                v.UploadTime = DateTime.Parse("2024-01-31 10:33:24");
                v.SaveMode = "SvnYQfJ";
                v.ExtraInfo = "jcFq0";
                v.HandlerInfo = "8LvlLwT1FueZeOZV";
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

                v.Name = "gYMBxzaeMb";
                v.SortOrder = 90;
                v.Path = "ZBNSQUWzc46m";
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

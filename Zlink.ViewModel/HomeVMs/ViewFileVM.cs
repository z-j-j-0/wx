namespace Zlink.ViewModel.HomeVMs
{
    public class ViewFileVM:BaseVM
    {
        public List<FileAttachment> Files { get; set; }
        public int CurID { get; set; }

        public void GetFiles(string ids,string curId)
        {
            
            Files = new List<FileAttachment>();
            var filids = ids.Split('|', StringSplitOptions.RemoveEmptyEntries).Select(x=>new Guid(x)).ToList();
            var fileIndexs = new List<SubFileWithName>();
            
            for (int i=0;i<filids.Count; i++)
            {
                fileIndexs.Add(new SubFileWithName { Order = i, FileId = filids[i] });
            }
      
            var files_temp = Wtm.DC.Set<FileAttachment>().Where(x => filids.Contains(x.ID)).ToList();
            var l = from fi in files_temp
                    join f2 in fileIndexs on fi.ID equals f2.FileId into f3
                    from f2 in f3.DefaultIfEmpty()
                    select new  { FileId = fi.ID, FileName = fi.FileName, Order = f2.Order, FileExt = fi.FileExt,
                        ID = fi.ID,
                        ExtraInfo = fi.ExtraInfo,
                
                        Length = fi.Length,
                        Path = fi.Path,
                        SaveMode = fi.SaveMode,
                        UploadTime = fi.UploadTime
                    };
            Files = l.OrderBy(x => x.Order).Select(x => new FileAttachment
            {
                ID = x.ID,
                ExtraInfo = x.ExtraInfo,
                FileExt = x.FileExt,
                FileName = x.FileName,
                Length = x.Length,
                Path = x.Path,
                SaveMode = x.SaveMode,
                UploadTime = x.UploadTime
            }).ToList();

            //Files = DC.Set<FileAttachment>().CheckIDs(filids).Select(x => new FileAttachment
            //{
            //    ID = x.ID,
            //    ExtraInfo = x.ExtraInfo,
            //    FileExt = x.FileExt,
            //    FileName = x.FileName,
            //    Length = x.Length,
            //    Path = x.Path,
            //    SaveMode = x.SaveMode,
            //    UploadTime = x.UploadTime
            //}).ToList();
            if(Files.Any())
            CurID=Files.FindIndex(x=>x.ID.Equals(new Guid(curId)));
        }
    }
}

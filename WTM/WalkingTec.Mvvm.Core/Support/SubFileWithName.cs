using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WalkingTec.Mvvm.Core.Support
{
    public class SubFileWithName
    {
        public Guid FileId { get; set; }
        public string FileName { get; set; }
        public string FileExt { get; set; }
        public int Order { get; set; }
    }
}

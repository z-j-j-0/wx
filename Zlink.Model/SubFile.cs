using System;
using System.Collections.Generic;
using System.Text;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model
{
    public abstract class SubFile : BasePoco, ISubFile
    {
        public Guid FileId { get; set; }
        public FileAttachment File { get; set; }
        public int Order { get; set; }
    }
}

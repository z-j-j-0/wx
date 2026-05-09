using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace Zlink.Model
{
    public interface IUserGroup
    {
        public Guid UserGroupId { get; set; }
        public FrameworkGroup UserGroup { get; set; }
    }
}

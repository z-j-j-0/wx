using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core.Extensions;
using Zlink.Model;
using Zlink.Model.Account;
using Zlink.Model.Configs;

namespace Zlink.ViewModel.KVVMS
{
    public class WeChatAppVM : KVConfigVM<WechatApp>
    {
        public List<ComboSelectListItem> AllSalers { get; set; }
        protected override void InitVM()
        {
            base.InitVM();
            AllSalers = DC.Set<FrameworkUser>().AsNoTracking()
                 .Where(x => EF.Property<string>(x, "Discriminator") == typeof(FrameworkUser).Name)
                 .GetSelectListItems(Wtm, x => x.Name);

        }
    }
}

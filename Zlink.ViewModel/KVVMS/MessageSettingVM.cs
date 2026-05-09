using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zlink.Model.Configs;

namespace Zlink.ViewModel.KVVMS
{
    public class MessageSettingVM : KVConfigVM<MessageSetting>
    {
        protected override void InitVM()
        {
            base.InitVM();
            if (Entity == null)
            {
                Entity = new MessageSetting();
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using Zlink.Model;
using Zlink.Model.Services;
using System.Text.Json;
using WalkingTec.Mvvm.Core.Extensions;

namespace Zlink.ViewModel.Services
{
    public class KVConfService : IKVConfService
    {
        private readonly WTMContext Wtm;

        public KVConfService(WTMContext wtm)
        {
            Wtm = wtm;
        }
        public T Get<T>(string refPath = "")
        {
            Type type = typeof(T);
            ////使用框架的方法来
            //return Wtm.ReadFromCache($"kvconfig_{type.FullName}{refPath}", () =>
            //{
            //    var conf = Wtm.DC.Set<KVConf>().FirstOrDefault(x => x.Group == type.Namespace && x.Key == $"{type.Name}{refPath}");
            //    if (conf == null)
            //        return default(T);
            //    var val = JsonSerializer.Deserialize<T>(conf.Value);
            //    return val;

            //});
            var val = Wtm.Cache.Get<T>($"kvconfig_{type.FullName}{refPath}");
            if (val == null)
            {
                var conf = Wtm.DC.Set<KVConf>().FirstOrDefault(x => x.Group == type.Namespace && x.Key == $"{type.Name}{refPath}");
                if (conf == null)
                    return default(T);
                val = JsonSerializer.Deserialize<T>(conf.Value);
                Wtm.Cache.Add($"kvconfig_{type.FullName}{refPath}", val);
            }
            return val;
        }

        public bool Save<T>(T item, string refPath = "")
        {
            Type type = typeof(T);
            var conf = Wtm.DC.Set<KVConf>().FirstOrDefault(x => x.Group == type.Namespace && x.Key == $"{type.Name}{refPath}");
            if (conf == null)
            {
                conf = new KVConf();
                conf.Key =  $"{type.Name}{refPath}";
                conf.Group = type.Namespace;
                conf.Value = JsonSerializer.Serialize(item);
                Wtm.DC.AddEntity(conf);
            }
            else
            {
                conf.Value = JsonSerializer.Serialize(item);
                Wtm.DC.UpdateEntity(conf);
            }
            Wtm.Cache.Add($"kvconfig_{type.FullName}{refPath}", item);
            return Wtm.DC.SaveChanges() > 0;
        }
    }
}

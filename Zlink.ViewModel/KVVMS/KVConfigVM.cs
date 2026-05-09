using System;
using System.Linq;
using WalkingTec.Mvvm.Core;
using System.Text.Json;
using Zlink.Model;
using WalkingTec.Mvvm.Core.Extensions;

namespace Zlink.ViewModel.KVVMS
{
    public class KVConfigVM<T> : BaseVM where T : class,new()
    {
        public T Entity { get; set; }
        protected override void InitVM()
        {
            Type type = typeof(T);
            var conf = DC.Set<KVConf>().FirstOrDefault(x => x.Group == type.Namespace && x.Key == type.Name);
            Entity = conf == null ? new T() : JsonSerializer.Deserialize<T>(conf.Value);

        }
        public virtual void Save(string refPath = "")
        {
            Type type = typeof(T);
            var conf = DC.Set<KVConf>().FirstOrDefault(x => x.Group == type.Namespace && x.Key == type.Name+refPath);
            if (conf == null)
            {
                conf = new KVConf();
                conf.Key = type.Name+refPath;
                conf.Group = type.Namespace;
                conf.Value = JsonSerializer.Serialize(Entity);
                DC.AddEntity(conf);
            }
            else
            {
                conf.Value = JsonSerializer.Serialize(Entity);
                DC.UpdateEntity(conf);
            }
            Wtm.Cache.Add($"kvconfig_{type.FullName}{refPath}", Entity);
            DC.SaveChanges();
        }
    }
}

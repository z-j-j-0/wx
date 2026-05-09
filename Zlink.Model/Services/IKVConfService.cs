using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zlink.Model.Services
{
    public interface IKVConfService
    {
        T Get<T>(string refPath="");
        bool Save<T>(T item, string refPath = "");
    }
}

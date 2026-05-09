using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Wtm.Extensions
{
    public static class ModelStateExtension
    {
        public static List<string> GetErrorString(this ModelStateDictionary self)
        {
            List<string> stringList = new List<string>();
            foreach (var item in self.Values)
            {
                if (item.ValidationState == ModelValidationState.Invalid)
                {
                    var err=item.Errors.FirstOrDefault();
                    if (err != null)
                    {
                        stringList.Add(err.ErrorMessage);
                    }
                }
            }
            return stringList;
        }
    }
}

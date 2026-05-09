using System;
using System.Collections.Generic;
using System.Text;
using WalkingTec.Mvvm.Mvc;

namespace Wtm.Extensions
{
    public static class FResultExtension
    {
        public static FResult Msg(this FResult self, string msg)
        {
            self.ContentBuilder.Append("ff.Alert('" + msg + "');");
            return self;
        }
    }
}

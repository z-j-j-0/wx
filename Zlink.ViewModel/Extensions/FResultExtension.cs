
namespace Zlink.Extensions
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

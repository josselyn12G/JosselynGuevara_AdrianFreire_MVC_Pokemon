using System.Web;
using System.Web.Mvc;

namespace JosselynGuevara_AdrianFreire_MVC_Pokemon
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

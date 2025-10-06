using System.Web;
using System.Web.Mvc;

namespace Simulación_del_Funcionamiento_de_un_Monoprocesador
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

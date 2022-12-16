using System.Web.Mvc;

namespace PromPeru.Presentation.Areas.Administrativo
{
    public class AdministrativoAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Administrativo";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Administrativo_Default_Index",
                "Administrativo/{controller}/Index",
                new { action = "Index", id = UrlParameter.Optional }
            );
            context.MapRoute(
                "Administrativo_Default",
                "Administrativo/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
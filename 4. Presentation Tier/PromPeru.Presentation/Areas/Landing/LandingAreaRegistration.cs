using System.Web.Mvc;

namespace PromPeru.Presentation.Areas.Landing
{
    public class LandingAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Landing";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Landing_Default_Index",
                "Landing/{controller}/Index",
                new { action = "Index", id = UrlParameter.Optional }
            );
            context.MapRoute(
                "Landing_Default",
                "Landing/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
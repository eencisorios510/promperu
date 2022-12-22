using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using static PromPeru.Presentation.Controllers.MasterController;

namespace PromPeru.Presentation.Areas.Landing.Controllers
{
    [ErrorFilter]
    public class LandingController : Controller
    {
        #region [ proxy ]
        readonly IServiceProxyClient proxy;
        #endregion

        #region [ Constructor ]
        public LandingController() { }
        public LandingController(IServiceProxyClient proxy) { this.proxy = proxy; }
        #endregion

        #region [ Métodos ]
        public ActionResult Inicio()
        {
            return View();
        }

        public ActionResult _FooterLanding()
        {

            return PartialView();
        }
        public ActionResult _HeaderLanding()
        {

            return PartialView();
        }
        #endregion

    }
}

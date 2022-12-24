using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Web.Mvc;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    //[ErrorFilter]
    [AuthorizeUser]
    public class InportacionController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public InportacionController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Consultas ]

        public ActionResult Index()
        {
            return View();
        }
       

        #endregion

    }
}
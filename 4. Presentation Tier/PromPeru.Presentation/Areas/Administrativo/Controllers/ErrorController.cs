using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Web.Mvc;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    public class ErrorController : Controller
    {
        public ActionResult Error404()
        {
            return View();
        }

        public ActionResult Error()
        {
            ErrorDetail model = new ErrorDetail();
            if (Session["ERROR"] != null && Session["ERROR_CODE"] != null && Session["ERROR_PATH"] != null)
            {
                Exception ex = (Exception)Session["ERROR"];
                int errorCode = (int)Session["ERROR_CODE"];
                string absoluteURL = (string)Session["ERROR_PATH"];
                if (ex != null)
                {
                    model.Message = ex.Message;
                    model.ErrorCode = errorCode + string.Empty;
                    NLog.LogManager.GetCurrentClassLogger().Error(ex);
                }
            }
            return View(model);
        }
        public ActionResult ErrorConexionMantenimiento(Exception filterContext)
        {
            var a = filterContext.StackTrace;
            return PartialView();
        }
        public ActionResult Error403()
        {
            return PartialView();
        }
        public ActionResult Error401()
        {
            return View();
        }
        public ActionResult PageNotFound()
        {
            return View();
        }
 
    }
}
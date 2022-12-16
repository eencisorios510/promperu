using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using PromPeru.Entities;
using System.Configuration;
using PromPeru.Presentation.helpers;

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
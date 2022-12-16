using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using PromPeru.Entities;
using System.Configuration;
using DocumentFormat.OpenXml.EMMA;

namespace PromPeru.Presentation.Controllers
{
    public class ErrorController : Controller
    {
        public ActionResult Error404()
        {
            if (Session["TIPOUSUARIO"] != null)
                return RedirectToAction("Error404", "Error", new { Area = "Administrativo" });
            else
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
                    Session["STATUS"] = 1;
                }
            }
            if (Session["TIPOUSUARIO"] != null)
                return RedirectToAction("Error", "Error", new { Area = "Administrativo" });
            else
                return View(model);
        }
        public ActionResult ErrorConexionMantenimiento(Exception filterContext)
        {
            var a = filterContext.StackTrace;
            return PartialView();
        }

        public ActionResult Error403()
        {
            //if (Session["TIPOUSUARIO"] != null)
            //    return RedirectToAction("Error403", "Error", new { Area = (Session["TIPOUSUARIO"].ToString().Equals(Constants.USUARIO_CONTRATISTA) ? "Contratista" : "Mandante") });
            //else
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Optimization;
using System.Web.Security;
using PromPeru.Presentation.Controllers;
using PromPeru.Presentation.helpers;
using PromPeru.Entities;

namespace PromPeru.Presentation.helpers
{
    public class ErrorFilterAttribute : HandleErrorAttribute
    //HandleErrorAttribute
    {
        //public override void OnException(ExceptionContext filterContext)
        //{
        //    Exception ex = filterContext.Exception;
        //    base.OnException(filterContext);
        //    filterContext.ExceptionHandled = true;
        //    var error = filterContext.HttpContext.Response.StatusCode;


        //    HttpContext.Current.Session["ERROR_PATH"] = HttpContext.Current.Request.Url.AbsoluteUri;
        //    HttpContext.Current.Session["ERROR"] = ex;
        //    HttpContext.Current.Session["STATUS"] = 0;

        //    if (filterContext.Exception is Exception)
        //    {
        //        HttpContext.Current.Session["ERROR_CODE"] = 500;
        //    }
        //    else if (filterContext.Exception is UnauthorizedAccessException)
        //    {
        //        HttpContext.Current.Session["ERROR_CODE"] = 401;
        //    }
        //    else
        //        HttpContext.Current.Session["ERROR_CODE"] = 500;

        //    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
        //    {
        //        controller = "Error",
        //        action = "Error",
        //        Area = "Administrativo"
        //    }));

        //}

    }
}
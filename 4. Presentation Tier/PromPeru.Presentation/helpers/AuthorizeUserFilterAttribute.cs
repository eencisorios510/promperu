using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using PromPeru.Entities;
using System.Collections.ObjectModel;
using System.Web.Services;
using PromPeru.DataAccess;
using System.Runtime.CompilerServices;
using System.Web.Mvc.Filters;
using System.Threading.Tasks;
using Unity;
using DependencyAttribute = Unity.DependencyAttribute;

namespace PromPeru.Presentation.helpers
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class AuthorizeUserAttribute : AuthorizeAttribute

    {
        [Dependency]
        public IDASubmenu DASubMenu { get; set; }
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            try
            {
                if (HttpContext.Current.Session["USUARIO"] != null)
                {
                    var submenu = new Submenu();
                    submenu.URL = filterContext.HttpContext.Request.AppRelativeCurrentExecutionFilePath;
                    submenu.TIPO = (string)HttpContext.Current.Session["TIPO"];
                    

                    var AUTHORIZE = DASubMenu.ValidateAuthorizUser(submenu);

                    if (!AUTHORIZE)
                    {
                        filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                        {
                            controller = "Error",
                            action = "Error403",
                            Area = "Administrativo"
                        }));
                    }
                }
            }
            catch (Exception ex)
            { throw ex; }
        }
      
    }
}   
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Security;
using PromPeru.Entities;
using System.Configuration;
using System.Net;
using System.Web;
using PromPeru.Presentation.helpers;
using System.Transactions;
using PromPeru;
using DocumentFormat.OpenXml.Spreadsheet;

namespace PromPeru.Presentation
{
    [ErrorFilter]
    public class LoginController : Controller
    {
        #region [ proxy ]
        readonly IServiceProxyClient proxy;
        #endregion

        #region [ Constructor ]
        public LoginController() { }
        public LoginController(IServiceProxyClient proxy) { this.proxy = proxy; }
        #endregion

        #region [ Métodos ]

        public void LogOffSession()
        {
            var cookies = Request.Cookies.Count;
            for (int i = 0; i < cookies; i++)
            {
                var cookie = new HttpCookie(Request.Cookies[i].Name);
                cookie.Expires = DateTime.Now.AddDays(-1);
                cookie.Value = string.Empty;
                cookie.Secure = true;
                Response.Cookies.Add(cookie);
            }
            FormsAuthentication.SignOut();
            Session.Clear();
        }
        public ActionResult LogOff()
        {
            LogOffSession();
            Session.Abandon();
            return RedirectToAction("Login", "Login", new { area = "" });
        }

        [HttpGet]
        public ActionResult GenerateCaptcha()
        {
            var captcha = Utils.GenerateCaptcha();
            Session["CAPTCHA"] = captcha.Key;
            return Json(captcha.Value, JsonRequestBehavior.AllowGet);
        }

        public ActionResult newCuenta() { return View(); }

        [HttpGet]
        public JsonResult LoginValidarIntentos(string EMAIL)
        {
           Usuarios usuario = proxy.ValidarIntentosUsuario(EMAIL);
           var  INTENTOS = usuario.INTENTOS;
                      
            return Json(new { INTENTOS = INTENTOS }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult Login(string URL)
        {
            Usuarios model = new Usuarios();
            model.INTENTOS = 0;

            if (User.Identity.IsAuthenticated && Session["VALIDACION"] != null)
            {
              return RedirectToAction("DashBoard", "DashBoard");
            }
            return View("login", model);
        }

        [HttpPost, ValidateInput(false)]
        public JsonResult LoginUser(Usuarios model)
        {
            if (model.INTENTOS >= 3)
            {
                if (model.CAPTCHA == Session["CAPTCHA"].ToString())
                {
                    return ValidateLogin(model);
                }
                else
                {
                    Response response = new Response();
                    response.status = false;
                    response.titleMessage = "Advertencia";
                    response.message = "CAPTCHA no coincide, ingrese nuevamente.";
                    return Json(response, JsonRequestBehavior.AllowGet);
                }
            }
            else
                return ValidateLogin(model);
        }

        public JsonResult ValidateLogin(Usuarios model)
        {
            Response response = new Response();

            Usuarios usuario = proxy.ValidarLogin(model.EMAIL, model.CLAVE);
            if (usuario != null)
            {
               if (usuario.ACTIVO == "SI")
               {
                       HttpCookie cookie = Request.Cookies["URL_ADM"];
                       Session["ID_USUARIOS"] = usuario.ID_USUARIOS;
                       Session["USER"] = usuario;
                       Session["IDIOMA"] = "10";
                       Session["TIPOUSUARIO"] = usuario.TIPO;
                       Session["EMAIL"] = usuario.EMAIL ?? string.Empty;
                       Session["INTENTOS"] = 0;
                       Session["FUNCIONARIO"] = (usuario.NOMBRES ?? string.Empty) + " " + (usuario.APELLIDOS ?? string.Empty);
              
                       FormsAuthentication.SetAuthCookie(Constants.USUARIO_ADM, false);
                       if (cookie != null)
                       {
                           response.status = true;
                           response.href = cookie.Value;
                       }
                       else
                       {
                           response.status = true;
                           response.href = Url.Action("DashBoard", "DashBoard", new { Area = "Administrativo" });
                       }
               }
               else if (usuario.ACTIVO == "BL")
               {
                   response.status = false;
                   response.titleMessage = "Bloqueado";
                   response.message = General.Login.Msg_Bloqueado;
               }
               else
               {
                   response.status = false;
                   response.titleMessage = "Deshabilitado";
                   response.message = General.Login.Msg_Deshabilitado;
               }
            }
            else
            {
                response.status = false;
                response.titleMessage = "Error";
                response.message = General.Login.Msg_UsuarioIncorrecto;
            }

            return Json(response, JsonRequestBehavior.AllowGet);
        }
        public ActionResult RedirectToLogin()
        {
            Session.Abandon();
            FormsAuthentication.RedirectToLoginPage();
            return PartialView("_RedirectToLogin");
        }

        public ActionResult SaveUsuario(Usuarios model)
        {
            model.USUARIO = "20307167442";
            model.TIPO = "ADM";
            model.ACTIVO = "SI";
            model.Instance = InstanceEntity.New;
            bool result = proxy.SaveUsuario(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}

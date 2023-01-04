using System;
using System.ComponentModel.DataAnnotations;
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
using DocumentFormat.OpenXml.Wordprocessing;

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
        //[ValidateAntiForgeryToken]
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
            //model.INTENTOS = 0;

            if (User.Identity.IsAuthenticated && Session["VALIDACION"] != null)
            {
              return RedirectToAction("DashBoard", "DashBoard");
            }
            return View("login", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ValidateLogin(Usuarios model)
        {
            if (ModelState.IsValid)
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
                        //response.href = cookie.Value;
                        response.status = true;
                        return RedirectToAction("DashBoard", "DashBoard", new { Area = "Administrativo" });
                    }
                    else if (usuario.ACTIVO == "BL")
                    {
                        response.status = false;
                        response.titleMessage = "Bloqueado";
                        response.message = General.Login.Msg_Bloqueado;
                        return RedirectToAction("Login", "Login", new { Area = "" });
                    }
                    else
                    {
                        response.status = false;
                        response.titleMessage = "Deshabilitado";
                        response.message = General.Login.Msg_Deshabilitado;
                        return RedirectToAction("Login", "Login", new { Area = "" });
                    }
                }
                else
                {
                    response.status = false;
                    response.titleMessage = "Error";
                    response.message = General.Login.Msg_UsuarioIncorrecto;
                    return RedirectToAction("Login", "Login", new { Area = "" });
                }
            }
            else
            {
                return RedirectToAction("Login", "Login", new { Area = "" });

            }

          

           // return Json(response, JsonRequestBehavior.AllowGet);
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

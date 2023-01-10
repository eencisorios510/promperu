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

        //[HttpGet]
        //public ActionResult GenerateCaptcha()
        //{
        //    var captcha = Utils.GenerateCaptcha();
        //    Session["CAPTCHA"] = captcha.Key;
        //    return Json(captcha.Value, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult newCuenta() { return View(); }

        //[HttpGet]
        //[ValidateAntiForgeryToken]
        //public JsonResult LoginValidarIntentos(string EMAIL)
        //{
        //    Usuarios usuario = proxy.ValidarIntentosUsuario(EMAIL);
        //    var INTENTOS = usuario.INTENTOS;

        //    return Json(new { INTENTOS = INTENTOS }, JsonRequestBehavior.AllowGet);
        //}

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

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public JsonResult LoginUser(string EMAIL, string CLAVE)
        {
                return ValidateLogin(EMAIL, CLAVE);
        }

        public JsonResult ValidateLogin(string EMAIL, string CLAVE)
        {
            Response response = new Response();

            Usuarios usuario = proxy.ValidarLogin(EMAIL, CLAVE);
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
        public ActionResult RecoverPassword()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetOnePorEmail(string EMAIL)
        {
            bool isValid = proxy.GetOnePorEmail(EMAIL) == null ? true : false;

            return Json(isValid, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [Obsolete]
        public JsonResult RecoverPassword(string EMAIL)
        {
            bool success = false;
            var IP = Request.UserHostAddress;
            string NEWPASSWORD = Utils.GenerarClave();
            string correo = "";

            Usuarios usua = proxy.GetOnePorEmail(EMAIL);
            EmailPassword(usua.NOMBRES, usua.APELLIDOS, NEWPASSWORD, usua.EMAIL, IP);
            success = proxy.UpdateClaveUsuario(EMAIL, NEWPASSWORD);
            correo = EMAIL;

            
            return Json(new { success = success, correo = correo }, JsonRequestBehavior.AllowGet);
        }

        public void EmailPassword(string NOMBRES, string APELLIDOS, string NEWPASSWORD, string EMAIL, string IP)
        {
            string TIEMPO_FULL = DateTime.Now.ToString("HH:mm:ss");
            string FECHA_FULL = DateTime.Now.ToString("dd-MM-yyyy");
            string LONG_OWNER = "PromPeru";
            var mail_params = new HtmlCuerpoCorreoArgs();

            mail_params.HTML_RECEPTOR = "Estimado(a) Usuario :" + NOMBRES + " " + APELLIDOS;
            mail_params.HTML_CUERPO = "Adjuntamos Nueva clave de acceso para acceder a web PromPeru";
            mail_params.HTML_TABLA_TITULO = String.Empty;
            mail_params.HTML_DESPEDIDA = "Atentamente,<br><b>Sistema Web " + LONG_OWNER + "</b><br><br>" + TIEMPO_FULL + " | " + FECHA_FULL + "<br><br>";
            mail_params.HTML_PIEPAGINA = "PromPeru";

            mail_params.HTML_TABLA_PARAMETROS = new List<KeyValuePair<string, string>>();
            if (!string.IsNullOrEmpty(EMAIL)) { 
                mail_params.HTML_TABLA_PARAMETROS.Add(new KeyValuePair<string, string>("Email :", EMAIL));
            }
            mail_params.HTML_TABLA_PARAMETROS.Add(new KeyValuePair<string, string>("Nueva Clave :", NEWPASSWORD));
            mail_params.HTML_TABLA_PARAMETROS.Add(new KeyValuePair<string, string>("IP :", IP));
            string htmlString = RazorViewToString.RenderRazorViewToString(this, "~/Views/Shared/TemplateEmail.cshtml", mail_params);

            //if (!Request.IsLocal)
            //{
                Correo mail = new Correo(ConfigurationManager.AppSettings["CorreoEnvio"].ToString(), EMAIL, "Cambio de Clave", htmlString, null);
                new SendEmail().EnviarEmail(mail);
           // }
        }
        #endregion

    }
}

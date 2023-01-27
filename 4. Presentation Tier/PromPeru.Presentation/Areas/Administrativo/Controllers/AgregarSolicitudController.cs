using Newtonsoft.Json;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
using static System.Net.WebRequestMethods;
using Antlr.Runtime.Misc;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    //[ErrorFilter]
    [AuthorizeUser]
    public class AgregarSolicitudController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]


        public AgregarSolicitudController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Consultas ]
      

        public ActionResult Crear()
        {
            var model = new Licenciatarios();
         
            model.VIGENCIA = DateTime.Now.ToString("yyyyMMdd");
            
            model.ListDepartamentos = proxy.GetAllDepartamentos();
            model.ListProvincias = proxy.GetAllProvincias();
            model.ListPaises = proxy.GetAllPaiss();
            model.ListGiros = proxy.GetAllGiros();
            return View(model);
        }

        #endregion

        #region [ Métodos ]
  

        [HttpPost]
        public ActionResult SaveLicenciatario(Licenciatarios model)
        {
            model.USUARIO = Session["ID_USUARIOS"].ToString();

            //--------------------------------------sube archivo---------------------------------
            Dictionary<string, HttpPostedFile> hashDocumentos = (Dictionary<string, HttpPostedFile>)Session["hashDocumentos"];
            if (hashDocumentos != null)
            {
                var file = hashDocumentos["-1"];

                String ext = System.IO.Path.GetExtension(file.FileName);

                string directorio_virtual = ConfigurationManager.AppSettings["RutaAdjuntoLogo"];
                if (!Directory.Exists(directorio_virtual))
                {
                    Directory.CreateDirectory(directorio_virtual);
                }
                if (file.ContentLength > 0)
                {
                    var sFileLocation = Path.Combine(directorio_virtual, model.NRO_DOCUMENTO + ext);
                    model.ARCHIVO_LOGO = model.NRO_DOCUMENTO + ext;
                    if (System.IO.File.Exists(sFileLocation))
                    {
                        System.IO.File.SetAttributes(sFileLocation, FileAttributes.Normal);
                        System.IO.File.Delete(sFileLocation);
                    }
                    file.SaveAs(sFileLocation);

                }
            }
           
            //--------------------------------------sube archivo---------------------------------

            if (model.RENOVACION == null)
            {
                model.RENOVACION = false;
            }
            model.FLG_ART11 = true;
            model.Instance = InstanceEntity.New;
            bool result = proxy.SaveLicenciatario(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetGiros()
        {
            var result = proxy.GetAllGiros();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaises()
        {
            var result = proxy.GetAllPaiss();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDepartamentos()
        {
            var result = proxy.GetAllDepartamentos();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProvincias()
        {
            var result = proxy.GetAllProvincias();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAmbitos()
        {
            var result = proxy.GetAllAmbitos();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}
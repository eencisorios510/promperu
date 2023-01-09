using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Mvc;


namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    //[ErrorFilter]
    [AuthorizeUser]
    public class BannerRegistroController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public BannerRegistroController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Consultas ]

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetListBannerRegistro(BannerRegistro model)
        {
            return Json(new { data = proxy.GetListBannerRegistro_Adm(ref model), model.COUNT }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CrearEditar(string ID_BANNER_REGISTRO)
        {
            var model = new BannerRegistro();
            if (!String.IsNullOrEmpty(ID_BANNER_REGISTRO))
            {
                //int ID_BANNER_REGISTROP = Convert.ToInt32(Utils.Decrypt(ID_BANNER_REGISTRO));
                model = proxy.GetOneBannerRegistro(Convert.ToInt32(ID_BANNER_REGISTRO));
            }
            model.ListIdiomas = proxy.GetAllIdiomas();
            return View(model);
        }

        #endregion

        #region [ Métodos ]
        public ActionResult DeleteBannerRegistro(BannerRegistro model)
        {
            model.Instance = InstanceEntity.Delete;
            var result = proxy.DeleteBannerRegistro(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult SaveBannerRegistro(BannerRegistro model)
        {
            model.USUARIO = Session["ID_USUARIOS"].ToString();

            //--------------------------------------sube archivo---------------------------------
            Dictionary<string, HttpPostedFile> hashDocumentos = (Dictionary<string, HttpPostedFile>)Session["hashDocumentos"];

            if (hashDocumentos != null)
            {
                var file = hashDocumentos["-1"];

                String ext = System.IO.Path.GetExtension(file.FileName);

                string directorio_virtual = ConfigurationManager.AppSettings["RutaAdjuntoBannerRegistro"];
                if (!Directory.Exists(directorio_virtual))
                {
                    Directory.CreateDirectory(directorio_virtual);
                }
                if (file.ContentLength > 0)
                {
                    var sFileLocation = Path.Combine(directorio_virtual, file.FileName);
                    model.ARCHIVO = file.FileName;
                    if (System.IO.File.Exists(sFileLocation))
                    {
                        System.IO.File.SetAttributes(sFileLocation, FileAttributes.Normal);
                        System.IO.File.Delete(sFileLocation);
                    }
                    file.SaveAs(sFileLocation);

                }
            }
         
            //--------------------------------------sube archivo---------------------------------

            model.Instance = model.ID_BANNER_REGISTRO > 0 ? InstanceEntity.Modify : InstanceEntity.New;
            bool result = proxy.SaveBannerRegistro(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        public JsonResult GetIdiomas()
        {
            var result = proxy.GetAllIdiomas();
            return Json((result), JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult GetOneBannerRegistroPorIdioma(string ID_IDIOMAS)
        {
            bool isValid = proxy.GetOneBannerRegistroPorIdioma(Convert.ToInt32(ID_IDIOMAS)) == null ? true : false;

            return Json(isValid, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}
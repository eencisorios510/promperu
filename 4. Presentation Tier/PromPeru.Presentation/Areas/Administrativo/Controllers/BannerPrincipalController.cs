using DocumentFormat.OpenXml.Office2010.Excel;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Web;
using System.Web.Mvc;


namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    //[ErrorFilter]
    [AuthorizeUser]
    public class BannerPrincipalController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public BannerPrincipalController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Consultas ]

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetListBannerPrincipal(BannerPrincipal model)
        {
            return Json(new { data = proxy.GetListBannerPrincipal_Adm(ref model), model.COUNT }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CrearEditar(string ID_BANNER_PRINCIPAL)
        {
            var model = new BannerPrincipal();
            if (!String.IsNullOrEmpty(ID_BANNER_PRINCIPAL))
            {
                //int ID_BANNER_PRINCIPALP = Convert.ToInt32(Utils.Decrypt(ID_BANNER_PRINCIPAL));
                model = proxy.GetOneBannerPrincipal(Convert.ToInt32(ID_BANNER_PRINCIPAL));
            }
            model.ListIdiomas = proxy.GetAllIdiomas();
            return View(model);
        }

        #endregion

        #region [ Métodos ]
        public ActionResult DeleteBannerPrincipal(BannerPrincipal model)
        {
            model.Instance = InstanceEntity.Delete;
            var result = proxy.DeleteBannerPrincipal(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult SaveBannerPrincipal(BannerPrincipal model)
        {
            model.USUARIO = Session["ID_USUARIOS"].ToString();

            //--------------------------------------sube archivo---------------------------------
            Dictionary<string, HttpPostedFile> hashDocumentos = (Dictionary<string, HttpPostedFile>)Session["hashDocumentos"];
            if (hashDocumentos != null)
            {
                try
                {
                    var file = hashDocumentos["-1"];

                    String ext = System.IO.Path.GetExtension(file.FileName);

                    string directorio_virtual = ConfigurationManager.AppSettings["RutaAdjuntoBannerPrincipal"];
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
                catch (Exception)
                {
                    throw;
                }

               
            }
          
            //--------------------------------------sube archivo---------------------------------

            model.Instance = model.ID_BANNER_PRINCIPAL > 0 ? InstanceEntity.Modify : InstanceEntity.New;
            bool result = proxy.SaveBannerPrincipal(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult GetOneBannerPrincipalPorIdioma(string ID_IDIOMAS)
        {
            bool isValid = proxy.GetOneBannerPrincipalPorIdioma(Convert.ToInt32(ID_IDIOMAS)) == null ? true : false;

            return Json(isValid, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}
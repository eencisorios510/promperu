using Newtonsoft.Json;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using PromPeru.Presentation.helpers.Excel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Mvc;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    [ErrorFilter]
    [AuthorizeUser]
    public class LicenciatariosController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]


        public LicenciatariosController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Consultas ]

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetListLicenciatarios(Licenciatarios model)
        {
            var listLicenciatariosAll = proxy.GetListLicenciatariosAll_Adm(model);

            Session["LISTEXPORT1"] = listLicenciatariosAll;

            return Json(new { data = proxy.GetListLicenciatarios_Adm(ref model), model.COUNT }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public FileResult ExportarGridLicenciatarios()
        {
       
            MemoryStream resultado = null;
            try
            {
                resultado = this.ExportarGridLicenciatariosMemory();
                return File(resultado.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Licenciatarios" + DateTime.Now.ToShortDateString() + ".xlsx");
            }
            catch (Exception)
            {

                throw;
            }
        }
        public MemoryStream ExportarGridLicenciatariosMemory()
        {
            try
            {
                MemoryStream exportacion = null;

                var resultado = Session["LISTEXPORT1"] as ObservableCollection<Licenciatarios>;

                exportacion = ExportacionExcel.Exportar(resultado);

                return exportacion;
            }
            catch (Exception)
            {

                throw;
            }

        }
        public ActionResult CrearEditar(string ID_LICENCIATARIOS)
        {
            var model = new Licenciatarios();
            if (!String.IsNullOrEmpty(ID_LICENCIATARIOS))
            {
                int ID_LICENCIATARIOSP = Convert.ToInt32(Utils.Decrypt(ID_LICENCIATARIOS));
                model = proxy.GetOneLicenciatario(Convert.ToInt32(ID_LICENCIATARIOSP));
            }
            model.ListDepartamentos = proxy.GetAllDepartamentos();
            model.ListProvincias = proxy.GetAllProvincias();
            model.ListPaises = proxy.GetAllPaiss();
            model.ListGiros = proxy.GetAllGiros();
            return View(model);
        }

        #endregion

        #region [ Métodos ]
        public ActionResult DeleteLicenciatario(Licenciatarios model)
        {
            model.Instance = InstanceEntity.Delete;
            var result = proxy.DeleteLicenciatario(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveLicenciatario(Licenciatarios model)
        {
            model.USUARIO = Session["ID_USUARIOS"].ToString();

            //--------------------------------------sube archivo---------------------------------
            Dictionary<string, HttpPostedFile> hashDocumentos = (Dictionary<string, HttpPostedFile>)Session["hashDocumentos"];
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
            //--------------------------------------sube archivo---------------------------------

            if (model.RENOVACION == null)
            {
                model.RENOVACION = false;
            }
            model.Instance = model.ID_LICENCIATARIOS > 0 ? InstanceEntity.Modify : InstanceEntity.New;
            bool result = proxy.SaveLicenciatario(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}
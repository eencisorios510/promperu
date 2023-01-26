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
            var listLicenciatariosAllds = proxy.GetListLicenciatariosAll_Adm(model);

            Session["GRID_LICEN"] = listLicenciatariosAllds;


            var result = proxy.GetListLicenciatarios_Adm(ref model);


            return Json(new { data = result, model.COUNT }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public FileResult ExportarGridLicenciatarios()
        {
            try
            {
                string nombreArchivo = CrearExcelLicenciatarios();


                string RutaRaiz = Server.MapPath("~/ArchivosLicenciatarios/");
                string RaizDocumento = RutaRaiz + @"Documentos\";
                string RutaDocumentoArchivo = System.IO.Path.Combine(RaizDocumento, nombreArchivo);


                byte[] fileContent = null;

                if (!System.IO.File.Exists(RutaDocumentoArchivo))
                {
                    return null;
                }

                fileContent = System.IO.File.ReadAllBytes(RutaDocumentoArchivo);

                return File(fileContent, System.Net.Mime.MediaTypeNames.Application.Octet, nombreArchivo);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string CrearExcelLicenciatarios()
        {
            string RutaRaiz = Server.MapPath("~/ArchivosLicenciatarios/");

            string RaizDocumento = RutaRaiz + @"Documentos\";
            string NombreDocumentoArchivo = "Licenciatarios-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

            string RutaDocumentoArchivo = System.IO.Path.Combine(RaizDocumento, NombreDocumentoArchivo);

            string RutaPlantillaArchivo = RutaRaiz + @"Plantillas\PlantillaExporLicenciatarios.xlsx";

            if (System.IO.File.Exists(RutaDocumentoArchivo))
                System.IO.File.Delete(RutaDocumentoArchivo);

            System.IO.File.Copy(RutaPlantillaArchivo, RutaDocumentoArchivo);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage pck = new ExcelPackage(new FileInfo(RutaDocumentoArchivo)))
            {
                var ss = pck;
                var ssss = pck.Workbook;
                var ws = pck.Workbook.Worksheets[0];


                int iFila = 9;
                var oLista = Session["GRID_LICEN"] as ObservableCollection<Licenciatarios>;

                foreach (var oItem in oLista)
                {
                    ws.Cells["C" + 3].Value = DateTime.Now.ToString("dd/MM/yyyy");


                    //agregar campos
                    ws.Cells["A" + iFila].Value = oItem.ID_LICENCIATARIOS;
                    ws.Cells["B" + iFila].Value = oItem.NRO_LICENCIA;
                    ws.Cells["C" + iFila].Value = oItem.NOMBRE_LICENCIATARIO;

                    ws.Cells["D" + iFila].Value = oItem.NRO_DOCUMENTO;
                    ws.Cells["E" + iFila].Value = oItem.DESC_GIRO;
                    ws.Cells["F" + iFila].Value = oItem.DESC_TIPOUSO;
                    ws.Cells["G" + iFila].Value = oItem.VIGENCIA;
                    ws.Cells["H" + iFila].Value = oItem.DESC_CADUCAD;
                    ws.Cells["I" + iFila].Value = oItem.RENOVACION;
                    ws.Cells["J" + iFila].Value = oItem.DESC_PAIS;
                    ws.Cells["K" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["L" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["M" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["N" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["O" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["P" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["Q" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["R" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["S" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["T" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["U" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["V" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["W" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["X" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["Y" + iFila].Value = oItem.ARCHIVO_LOGO;
                    //ws.Cells["Z" + iFila].Value = oItem.ARCHIVO_LOGO;


                    iFila++;
                }


                int iFilaFin = iFila;

                pck.Save();
                oLista = null;
            }


            return NombreDocumentoArchivo;
        }

        public ActionResult CrearEditar(string ID_LICENCIATARIOS)
        {
            var model = new Licenciatarios();
            if (!String.IsNullOrEmpty(ID_LICENCIATARIOS))
            {
                //int ID_LICENCIATARIOSP = Convert.ToInt32(Utils.Decrypt(ID_LICENCIATARIOS));
                model = proxy.GetOneLicenciatario(Convert.ToInt32(ID_LICENCIATARIOS));

                model.EXIST_ARCHIVO = true;
                string directorio_virtual = ConfigurationManager.AppSettings["RutaAdjuntoLogo"];
                if (model.ARCHIVO_LOGO != null)
                {
                    var sFileLocation = Path.Combine(directorio_virtual, model.ARCHIVO_LOGO);

                    if (!System.IO.File.Exists(sFileLocation))
                    {
                        model.EXIST_ARCHIVO = false;
                    }
                }
                else
                {
                    model.EXIST_ARCHIVO = false;
                }

            }else
            {
                model.VIGENCIA = DateTime.Now.ToString("yyyyMMdd");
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
            model.Instance = model.ID_LICENCIATARIOS > 0 ? InstanceEntity.Modify : InstanceEntity.New;
            bool result = proxy.SaveLicenciatario(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult TipoDescripcion(string ID_LICENCIATARIOS)
        {
            var model = new Licenciatarios();
            if (!String.IsNullOrEmpty(ID_LICENCIATARIOS))
            {
                //int ID_LICENCIATARIOSP = Convert.ToInt32(Utils.Decrypt(ID_LICENCIATARIOS));
                model.ListLicenciatarioIdioma = proxy.GetLicenciatarioIdiomaByIdLicenciatario(Convert.ToInt32(ID_LICENCIATARIOS));
                model.ID_LICENCIATARIOS = Convert.ToInt32(ID_LICENCIATARIOS);
            }
            model.ListIdiomas = proxy.GetAllIdiomas();

            return View(model);
        }

        public ActionResult SaveTipoDescripcion(LicenciatariosIdiomas licenciatarioIdiomas)
        {
            licenciatarioIdiomas.Instance = licenciatarioIdiomas.ID_LICENCIATARIOS_IDIOMAS > 0 ? InstanceEntity.Modify : InstanceEntity.New;
            var result = proxy.SaveLicenciatariosIdioma(ref licenciatarioIdiomas);
            var modelTipoDescripcion = proxy.GetOneLicenciatariosIdioma(licenciatarioIdiomas.ID_LICENCIATARIOS_IDIOMAS);
            var model = new { result, modelTipoDescripcion };
            return Json(model, JsonRequestBehavior.AllowGet);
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
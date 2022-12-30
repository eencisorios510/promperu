using DocumentFormat.OpenXml.Wordprocessing;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;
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
    //[ErrorFilter]
    [AuthorizeUser]
    public class InportacionController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public InportacionController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        public class ViewModel_CargaLicenciatarios
        {
            public Licenciatarios entry { get; set; }

        }
        #endregion

        #region [ Consultas ]

        public ActionResult Index()
        {
  
            ViewModel_CargaLicenciatarios model = new ViewModel_CargaLicenciatarios();
            model.entry = new Licenciatarios
            {
                ACCION = "NEW"
            };
            return View(model);
        }


        [HttpPost, ValidateInput(false)]
        public JsonResult CargaLicenciatarios_Guardar(Licenciatarios resumen)
        {
            bool ok = false;
            Dictionary<string, HttpPostedFile> hashDocumentos = (Dictionary<string, HttpPostedFile>)Session["hashDocumentos"];
            if (hashDocumentos != null)
            {
                var file = hashDocumentos["-1"];
                byte[] fileData = null;
                using (var binaryReader = new BinaryReader(file.InputStream))
                {
                    fileData = binaryReader.ReadBytes(file.ContentLength);
                }
                int invalidos = 0;
                ObservableCollection<Licenciatarios> licenciatarios = proxy.GetAllLicenciatarios_Carga(fileData, Session["ID_USUARIOS"].ToString(), ref invalidos);


                if (licenciatarios.Count > 0)
                    ok = proxy.SaveLicenciatarioCargaArchivoAll(ref licenciatarios, ref resumen);
                resumen.REGISTROS_LEIDOS += invalidos;
                resumen.REGISTROS_INVALIDOS += invalidos;

                return Json(new { OK = ok, LICENCIATARIOS = licenciatarios, RESUMEN = resumen }, JsonRequestBehavior.AllowGet);

            }
            else {
                return Json(new { OK = ok, RESUMEN = resumen }, JsonRequestBehavior.AllowGet);
            }



           

           
        }
        #endregion

    }
}
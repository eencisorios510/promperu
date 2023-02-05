using Microsoft.Ajax.Utilities;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using static PromPeru.Presentation.Controllers.MasterController;

namespace PromPeru.Presentation.Areas.Landing.Controllers
{
    [ErrorFilter]
    public class LandingController : Controller
    {
        #region [ proxy ]
        readonly IServiceProxyClient proxy;
        #endregion

        #region [ Constructor ]
        public LandingController() { }
        public LandingController(IServiceProxyClient proxy) { this.proxy = proxy; }
        #endregion

        #region [ Métodos ]
        public ActionResult Inicio()
        {
            return View();
        }

        public JsonResult GetTraduccion()
        {
            var idIdioma = Session["IDIOMA"];//ESPANOL IDIOMA POR DEFECTO
            if (idIdioma == null)
            {
                idIdioma = 10;
            }
            var result = proxy.GetOnePorIdioma(Convert.ToInt32(idIdioma));
            return Json((result), JsonRequestBehavior.AllowGet);
        }
        public ActionResult Detalle(string ID_LICENCIATARIOS,string SECTION)
                {
            var model = new Licenciatarios();
            if (!String.IsNullOrEmpty(ID_LICENCIATARIOS))
            {
                model = proxy.GetOneLicenciatario(Convert.ToInt32(ID_LICENCIATARIOS));

                if (model.ARCHIVO_LOGO == null)
                    model.ARCHIVO_LOGO = "DefaulEnterprise.jpeg";
                model.ARCHIVO_LOGO = "/images/ArchivosPromPeru/Logo/" + model.ARCHIVO_LOGO;

                var listaInteres = proxy.GetListLicenciatarios_TePuedeInteresar_Lnd(new Licenciatarios() { ID_GIROS = model.ID_GIROS});
                var listaInteres2 = listaInteres.Where(x=>x.ID_LICENCIATARIOS != Convert.ToInt32(ID_LICENCIATARIOS)).ToList();

                foreach (var item in listaInteres2)
                {
                    if (item.ARCHIVO_LOGO == null)
                        item.ARCHIVO_LOGO = "DefaulEnterprise.jpeg";
                }


                model.ListLicenciatariosTePuedeInteresar = listaInteres2;
                var idIdioma = Session["IDIOMA"];//ESPANOL IDIOMA POR DEFECTO
                if (idIdioma == null)
                {
                    idIdioma = 10;
                }
                var licenIdioma = proxy.GetOnePorIdiomaIdLicenciatario(Convert.ToInt32(ID_LICENCIATARIOS), Convert.ToInt32(idIdioma));
                if (licenIdioma != null)
                model.DESCRIPCION = proxy.GetOnePorIdiomaIdLicenciatario(Convert.ToInt32(ID_LICENCIATARIOS), Convert.ToInt32(idIdioma)).DESCRIPCION;

            }
            return View(model);
        }

        public ActionResult _FooterLanding()
        {
            var idIdioma = Session["IDIOMA"];//ESPANOL IDIOMA POR DEFECTO
            if (idIdioma == null)
            {
                idIdioma = 10;
            }

            var model = new BannerRegistro();
            var banner = proxy.GetOneBannerRegistroPorIdioma(Convert.ToInt32(idIdioma));
            if (banner != null)
            {
                model.DESCRIPCION = banner.DESCRIPCION;
            }
            return PartialView(model);
        }
        public ActionResult _HeaderLanding()
        {
            var idIdioma = Session["IDIOMA"];//ESPANOL IDIOMA POR DEFECTO
            if (idIdioma == null)
            {
                idIdioma = 10;
            }

            var model = new BannerPrincipal();
            var banner = proxy.GetOneBannerPrincipalPorIdioma(Convert.ToInt32(idIdioma));
            if(banner != null)
            {
                model.DESCRIPCION = banner.DESCRIPCION;
                model.ARCHIVO = banner.ARCHIVO;
                model.ARCHIVO = "/images/ArchivosPromPeru/BannerPrincipal/" + model.ARCHIVO;
            }
            model.ListIdiomas = proxy.GetAllIdiomas();
            return PartialView(model);
        }

        public ActionResult GetListLicenciatariosLnd(Licenciatarios model)
        {
            var result = proxy.GetListLicenciatarios_Lnd(model);

            foreach (var item in result)
            {
                if (item.ARCHIVO_LOGO == null)
                    item.ARCHIVO_LOGO = "DefaulEnterprise.jpeg";
                item.ARCHIVO_LOGO = "/images/ArchivosPromPeru/Logo/"+ item.ARCHIVO_LOGO;
            }
            return Json(new { data = result, model.COUNT }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult CambiarIdioma(Idiomas result)
        {
            Session["IDIOMA"] = result.ID_IDIOMAS;
            return Json(true, JsonRequestBehavior.AllowGet);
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


        public JsonResult GetConfiguracion()
        {
            var result = proxy.GetAllConfiguracions();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}

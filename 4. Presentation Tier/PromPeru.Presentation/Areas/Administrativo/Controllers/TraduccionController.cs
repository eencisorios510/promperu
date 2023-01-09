using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Configuration;
using System.Web.Mvc;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    //[ErrorFilter]
    [AuthorizeUser]
    public class TraduccionController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public TraduccionController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Consultas ]

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetListTraduccion(Traduccion model)
        {
            return Json(new { data = proxy.GetListTraduccion_Adm(ref model), model.COUNT }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CrearEditar(string ID_TRADUCCION)
        {
            var model = new Traduccion();
            if (!String.IsNullOrEmpty(ID_TRADUCCION))
            {
                //int ID_TRADUCCIONP = Convert.ToInt32(Utils.Decrypt(ID_TRADUCCION));
                model = proxy.GetOneTraduccion(Convert.ToInt32(ID_TRADUCCION));
            }

            model.ListIdiomas = proxy.GetAllIdiomas();
            return View(model);
        }

        #endregion

        #region [ Métodos ]
        public ActionResult DeleteTraduccion(Traduccion model)
        {
            model.Instance = InstanceEntity.Delete;
            var result = proxy.DeleteTraduccion(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveTraduccion(Traduccion model)
        {
            model.USUARIO = Session["ID_USUARIOS"].ToString();
            model.Instance = model.ID_TRADUCCION > 0 ? InstanceEntity.Modify : InstanceEntity.New;
            bool result = proxy.SaveTraduccion(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetIdiomas()
        {
            var result = proxy.GetAllIdiomas();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ValidarIdIdioma(string ID_IDIOMAS)
        {
            bool isValid = proxy.GetOnePorIdioma(Convert.ToInt32(ID_IDIOMAS)) == null ? true : false;

            return Json(isValid, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}
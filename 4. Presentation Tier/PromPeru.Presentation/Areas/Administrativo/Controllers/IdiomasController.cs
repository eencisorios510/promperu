using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Web.Mvc;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    //[ErrorFilter]
    [AuthorizeUser]
    public class IdiomasController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public IdiomasController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Consultas ]

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetListIdiomas(Idiomas model)
        {
            return Json(new { data = proxy.GetListIdiomas_Adm(ref model), model.COUNT }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CrearEditar(string ID_IDIOMAS)
        {
            var model = new Idiomas();
            if (!String.IsNullOrEmpty(ID_IDIOMAS))
            {
                //int ID_IDIOMASP = Convert.ToInt32(Utils.Decrypt(ID_IDIOMAS));
                model = proxy.GetOneIdioma(Convert.ToInt32(ID_IDIOMAS));
            }
            return View(model);
        }

        #endregion

        #region [ Métodos ]
        public ActionResult DeleteIdioma(Idiomas model)
        {
            model.Instance = InstanceEntity.Delete;
            var result = proxy.DeleteIdioma(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveIdioma(Idiomas model)
        {
            model.USUARIO = Session["ID_USUARIOS"].ToString();
            model.Instance = model.ID_IDIOMAS > 0 ? InstanceEntity.Modify : InstanceEntity.New;
            bool result = proxy.SaveIdioma(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ValidarDescripcionCorta(string DESCRIPCION_CORTO)
        {
            bool isValid = proxy.GetOneIdiomaPorDescripcionCorta(DESCRIPCION_CORTO) == null ? true : false;

            return Json(isValid, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult GetOneIdiomaPorDescripcionLarga(string DESCRIPCION_LARGO)
        {
            bool isValid = proxy.GetOneIdiomaPorDescripcionLarga(DESCRIPCION_LARGO) == null ? true : false;

            return Json(isValid, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}
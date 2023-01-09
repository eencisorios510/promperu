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
    public class UsuariosController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public UsuariosController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Consultas ]

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetListUsuarios(Usuarios model)
        {
            return Json(new { data = proxy.GetListUsuarios_Adm(ref model), model.COUNT }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CrearEditar(string ID_USUARIOS)
        {
            var model = new Usuarios();
            if (!String.IsNullOrEmpty(ID_USUARIOS))
            {
                int ID_USUARIOSP = Convert.ToInt32(Utils.Desencriptar(ID_USUARIOS));
                model = proxy.GetOneUsuario(Convert.ToInt32(ID_USUARIOSP));
                model.CONFIRCLAVE = model.CLAVE;
            }
            return View(model);
        }

        #endregion

        #region [ Métodos ]
        public ActionResult DeleteUsuario(Usuarios model)
        {
            model.Instance = InstanceEntity.Delete;
            var result = proxy.DeleteUsuario(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult SaveUsuario(Usuarios model)
        {
            model.USUARIO = Session["ID_USUARIOS"].ToString();
            model.Instance = model.ID_USUARIOS > 0 ? InstanceEntity.Modify : InstanceEntity.New;
            bool result = proxy.SaveUsuario(ref model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetOnePorEmail(string EMAIL)
        {
            bool isValid = proxy.GetOnePorEmail(EMAIL) == null ? true : false;

            return Json(isValid, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}
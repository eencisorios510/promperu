using DocumentFormat.OpenXml.EMMA;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System.Collections.ObjectModel;
using System.Web.Mvc;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    //[ErrorFilter]
    public class DashBoardController : Controller
    {

        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public DashBoardController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Models ]

        public class ViewModelMenu
        {
            public ObservableCollection<Menu> menu { get; set; }
            public ObservableCollection<Submenu> submenu { get; set; }
            public Usuarios usuario { get; set; }
        }

        #endregion

        #region [ Métodos ]

        public ActionResult DashBoard()
        {
            return RedirectToAction("_DashBoard", "DashBoard");
        }

        public ActionResult _DashBoard()
        {
            var result = new Licenciatarios();
            result.COL1 = null;
            result.COL2 = null;
            result.COL3 = null;
            result.COL4 = 0;
            result.COL5 = null;
            result.COL6 = null;
            result.COL7 = null;
            result.COL8 = 0;
            result.COL9 = 0;
            result.COL10 = 0;
            result.COL11 = null;
            result.COL12 = null;
            result.COL13 = null;
            result.COL14 = null;
            result.COL15 = null;
            result.COL16 = "";
            result.COL17 = null;
            result.COL18 = null;
            result.COL19 = null;
            result.COL20 = 0;
            result.COL21 = 0;
            result.COL22 = null;

            var data = proxy.GetDashBoard_With_Filters(result);
            return PartialView(data);
        }
        public ActionResult _TopNavbar()
        {
            var model = new Usuarios();
            return PartialView(model);
        }

        public JsonResult GetListLicenciatarios_Dashboard(Licenciatarios model)
        {
            var result = proxy.GetDashBoard_With_Filters(model);

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult _Menu()
        {

            ViewModelMenu model = new ViewModelMenu();
   
              model.menu = proxy.GetAllMenu();
              model.submenu = proxy.GetAllSubMenu(Session["TIPOUSUARIO"].ToString());                        
              Session["Menu"] = model;

            return PartialView(model);
        }

        #endregion

    }
}
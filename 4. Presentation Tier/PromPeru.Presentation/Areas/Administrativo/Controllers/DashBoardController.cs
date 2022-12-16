using System;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Web.Mvc;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [ErrorFilter]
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
            return PartialView();
        }
        public ActionResult _TopNavbar()
        {
            var model = new Usuarios();
            return PartialView(model);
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
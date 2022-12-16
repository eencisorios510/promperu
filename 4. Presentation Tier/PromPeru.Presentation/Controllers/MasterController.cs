using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;

namespace PromPeru.Presentation.Controllers
{
    [ErrorFilter]
    public class MasterController : Controller
    {
        readonly IServiceProxyClient proxy;
        public MasterController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }
        
        public class ViewModelAdmin
        {
            public Usuarios usuario { get; set; }
        }

        public ActionResult _ActualizaContacto()
        {
            return PartialView();
        }
        
        public ActionResult _NavBar()
        {
            ViewModelAdmin model = new ViewModelAdmin();

            model.usuario = proxy.GetOneUsuario(Convert.ToInt32(Session["ID_USUARIOS"].ToString()));

            
            return PartialView(model);
        }

        public ActionResult _MainPerfil()
        {
            ViewModelAdmin model = new ViewModelAdmin();

             model.usuario = proxy.GetOneUsuario(Convert.ToInt32(Session["EMAIL"].ToString()));

            return PartialView(model);
        }


    }
}
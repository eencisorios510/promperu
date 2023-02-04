using System.Web.Mvc;
using Unity.AspNet.Mvc;
using Unity;
using Unity.Injection;
using PromPeru.Entities;
using PromPeru.DataAccess;
using System.Configuration;
using System;

namespace PromPeru.Presentation
{
    public static class UnityConfig
    {
     
        #region Unity Container
        private static Lazy<IUnityContainer> container =
          new Lazy<IUnityContainer>(() =>
          {
              var container = new UnityContainer();
              RegisterTypes(container);
              return container;
          });

        /// <summary>
        /// Configured Unity Container.
        /// </summary>
        public static IUnityContainer Container => container.Value;
        #endregion

        /// <summary>
        /// Registers the type mappings with the Unity container.
        /// </summary>
        /// <param name="container">The unity container to configure.</param>
        /// <remarks>
        /// There is no need to register concrete types such as controllers or
        /// API controllers (unless you want to change the defaults), as Unity
        /// allows resolving a concrete type even if it was not previously
        /// registered.
        /// </remarks>
        public static void RegisterTypes(IUnityContainer container)
        {
            // NOTE: To load from web.config uncomment the line below.
            // Make sure to add a Unity.Configuration to the using statements.
            // container.LoadConfiguration();
            // TODO: Register your type's mappings here.
            // container.RegisterType<IProductRepository, ProductRepository>();
            string connectionString = ConfigurationManager.ConnectionStrings["Connection"].ToString();
            container.RegisterType<IDbFactory, DbFactory>(new InjectionConstructor(connectionString));
            container.RegisterType<PromPeru.DataAccess.IDataAccessEnterprise, PromPeru.DataAccess.DataAccessEnterprise>(new PerRequestLifetimeManager());


            //----------------------[BEGIN DATA-ACCESS CLASS/INTERFACE MAPPING]------------------------------------------------
            container.RegisterType<PromPeru.DataAccess.IDAUsuarios, PromPeru.DataAccess.DAUsuarios>();
            container.RegisterType<PromPeru.DataAccess.IDAMenu, PromPeru.DataAccess.DAMenu>();
            container.RegisterType<PromPeru.DataAccess.IDAPerfil, PromPeru.DataAccess.DAPerfil>();
            container.RegisterType<PromPeru.DataAccess.IDASubmenu, PromPeru.DataAccess.DASubmenu>();
            container.RegisterType<PromPeru.DataAccess.IDAIdiomas, PromPeru.DataAccess.DAIdiomas>();
            container.RegisterType<PromPeru.DataAccess.IDALicenciatarios, PromPeru.DataAccess.DALicenciatarios>();
            container.RegisterType<PromPeru.DataAccess.IDALicenciatariosIdiomas, PromPeru.DataAccess.DALicenciatariosIdiomas>();
            container.RegisterType<PromPeru.DataAccess.IDADepartamentos, PromPeru.DataAccess.DADepartamentos>();
            container.RegisterType<PromPeru.DataAccess.IDAProvincias, PromPeru.DataAccess.DAProvincias>();
            container.RegisterType<PromPeru.DataAccess.IDAPaises, PromPeru.DataAccess.DAPaises>();
            container.RegisterType<PromPeru.DataAccess.IDAGiros, PromPeru.DataAccess.DAGiros>();
            container.RegisterType<PromPeru.DataAccess.IDABannerPrincipal, PromPeru.DataAccess.DABannerPrincipal>();
            container.RegisterType<PromPeru.DataAccess.IDABannerRegistro, PromPeru.DataAccess.DABannerRegistro>();
            container.RegisterType<PromPeru.DataAccess.IDATraduccion, PromPeru.DataAccess.DATraduccion>();
            container.RegisterType<PromPeru.DataAccess.IDAAmbitos, PromPeru.DataAccess.DAAmbitos>();
            container.RegisterType<PromPeru.DataAccess.IDATipousos, PromPeru.DataAccess.DATipousos>();
            container.RegisterType<PromPeru.DataAccess.IDAConfiguracion, PromPeru.DataAccess.DAConfiguracion>();


            //----------------------[END DATA-ACCESS CLASS/INTERFACE MAPPING]------------------------------------------------

            //----------------------[BEGIN BUSINESS LOGIC CLASS/INTERFACE MAPPING]-------------------------------------------
            container.RegisterType<PromPeru.BusinessLogic.IBLUsuarios, PromPeru.BusinessLogic.BLUsuarios>();
            container.RegisterType<PromPeru.BusinessLogic.IBLMenu, PromPeru.BusinessLogic.BLMenu>();
            container.RegisterType<PromPeru.BusinessLogic.IBLPerfil, PromPeru.BusinessLogic.BLPerfil>();
            container.RegisterType<PromPeru.BusinessLogic.IBLSubmenu, PromPeru.BusinessLogic.BLSubmenu>();
            container.RegisterType<PromPeru.BusinessLogic.IBLIdiomas, PromPeru.BusinessLogic.BLIdiomas>();
            container.RegisterType<PromPeru.BusinessLogic.IBLLicenciatarios, PromPeru.BusinessLogic.BLLicenciatarios>();
            container.RegisterType<PromPeru.BusinessLogic.IBLLicenciatariosIdiomas, PromPeru.BusinessLogic.BLLicenciatariosIdiomas>();
            container.RegisterType<PromPeru.BusinessLogic.IBLDepartamentos, PromPeru.BusinessLogic.BLDepartamentos>();
            container.RegisterType<PromPeru.BusinessLogic.IBLProvincias, PromPeru.BusinessLogic.BLProvincias>();
            container.RegisterType<PromPeru.BusinessLogic.IBLPaises, PromPeru.BusinessLogic.BLPaises>();
            container.RegisterType<PromPeru.BusinessLogic.IBLGiros, PromPeru.BusinessLogic.BLGiros>();
            container.RegisterType<PromPeru.BusinessLogic.IBLBannerPrincipal, PromPeru.BusinessLogic.BLBannerPrincipal>();
            container.RegisterType<PromPeru.BusinessLogic.IBLBannerRegistro, PromPeru.BusinessLogic.BLBannerRegistro>();
            container.RegisterType<PromPeru.BusinessLogic.IBLTraduccion, PromPeru.BusinessLogic.BLTraduccion>();
            container.RegisterType<PromPeru.BusinessLogic.IBLAmbitos, PromPeru.BusinessLogic.BLAmbitos>();
            container.RegisterType<PromPeru.BusinessLogic.IBLTipousos, PromPeru.BusinessLogic.BLTipousos>();
            container.RegisterType<PromPeru.BusinessLogic.IBLConfiguracion, PromPeru.BusinessLogic.BLConfiguracion>();

            //----------------------[END BUSINESS LOGIC CLASS/INTERFACE MAPPING]-------------------------------------------

            container.RegisterType<PromPeru.IServiceProxyClient, PromPeru.ServiceProxyClient>(new PerRequestLifetimeManager());
        
        }
     
    }
}
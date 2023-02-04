using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using System;
using System.Collections.ObjectModel;
using System.Web.Mvc;


namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    [ErrorFilter]
    [AuthorizeUser]
    public class ConfiguracionController : Controller
    {
        #region [ Proxy ]

        readonly IServiceProxyClient proxy;

        #endregion

        #region [ Constructor ]

        public ConfiguracionController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        #region [ Models ] 

        public class ViewModel_Configuracion
        {
            public bool EMAIL { get; set; }
            public bool PAGINA_WEB { get; set; }
            public bool DOMICILIO { get; set; }
            public bool PROVINCIAS { get; set; }
            public bool DEPARTAMENTOS { get; set; }
            public bool PAISES { get; set; }
            public bool NRO_TELEFONO { get; set; }
            public bool NRO_LICENCIA { get; set; }
            public bool TIPOUSOS { get; set; }
            public bool APLICAR_EN { get; set; }
            public bool AMBITOS { get; set; }
            public bool VIGENCIA { get; set; }
            public bool LICENCIA { get; set; }
            public bool NRO_COMITE { get; set; }
            public bool ANIO { get; set; }
            public bool CADUCADAS { get; set; }
            public bool RENOVADOS { get; set; }
            public bool DESCRIPCION { get; set; }
        };
    

        #endregion

        #region [ Consultas ]

        public ActionResult Editar()
        {
            var config1 = proxy.GetOneConfiguracion(1);
            var config2 = proxy.GetOneConfiguracion(2);
            var config3 = proxy.GetOneConfiguracion(3);
            var config4 = proxy.GetOneConfiguracion(4);
            var config5 = proxy.GetOneConfiguracion(5);
            var config6 = proxy.GetOneConfiguracion(6);
            var config7 = proxy.GetOneConfiguracion(7);
            var config8 = proxy.GetOneConfiguracion(8);
            var config9 = proxy.GetOneConfiguracion(9);
            var config10 = proxy.GetOneConfiguracion(10);
            var config11 = proxy.GetOneConfiguracion(11);
            var config12 = proxy.GetOneConfiguracion(12);
            var config13 = proxy.GetOneConfiguracion(13);
            var config14 = proxy.GetOneConfiguracion(14);
            var config15 = proxy.GetOneConfiguracion(15);
            var config16 = proxy.GetOneConfiguracion(16);
            var config17 = proxy.GetOneConfiguracion(17);
            var config18 = proxy.GetOneConfiguracion(18);

            var model = new ViewModel_Configuracion();
            model.EMAIL = config1.VALOR_CONFIGURACION == 1;
            model.PAGINA_WEB = config2.VALOR_CONFIGURACION == 1;
            model.DOMICILIO = config3.VALOR_CONFIGURACION == 1;
            model.PROVINCIAS = config4.VALOR_CONFIGURACION == 1;
            model.DEPARTAMENTOS = config5.VALOR_CONFIGURACION == 1;
            model.PAISES = config6.VALOR_CONFIGURACION == 1;
            model.NRO_TELEFONO = config7.VALOR_CONFIGURACION == 1;
            model.NRO_LICENCIA = config8.VALOR_CONFIGURACION == 1;
            model.TIPOUSOS = config9.VALOR_CONFIGURACION == 1;
            model.APLICAR_EN = config10.VALOR_CONFIGURACION == 1;
            model.AMBITOS = config11.VALOR_CONFIGURACION == 1;
            model.VIGENCIA = config12.VALOR_CONFIGURACION == 1;
            model.LICENCIA = config13.VALOR_CONFIGURACION == 1;
            model.NRO_COMITE = config14.VALOR_CONFIGURACION == 1;
            model.ANIO = config15.VALOR_CONFIGURACION == 1;
            model.CADUCADAS = config16.VALOR_CONFIGURACION == 1;
            model.RENOVADOS = config17.VALOR_CONFIGURACION == 1;
            model.DESCRIPCION = config18.VALOR_CONFIGURACION == 1;


            return View(model);
        }

        #endregion

        #region [ Métodos ]
        [HttpPost]
        public ActionResult SaveConfiguracion(ViewModel_Configuracion model)
        {
            var config1 = new Configuracion();
            config1.Instance = InstanceEntity.Modify;
            config1.VALOR_CONFIGURACION = model.EMAIL == true ? 1 : 0;
            config1.ID_CONFIGURACION = 1;
            bool result1 = proxy.SaveConfiguracion(ref config1);

            var config2 = new Configuracion();
            config2.Instance = InstanceEntity.Modify;
            config2.VALOR_CONFIGURACION = model.PAGINA_WEB == true ? 1 : 0;
            config2.ID_CONFIGURACION = 2;
            bool result2 = proxy.SaveConfiguracion(ref config2);

            var config3 = new Configuracion();
            config3.Instance = InstanceEntity.Modify;
            config3.VALOR_CONFIGURACION = model.DOMICILIO == true ? 1 : 0;
            config3.ID_CONFIGURACION = 3;
            bool result3 = proxy.SaveConfiguracion(ref config3);

            var config4 = new Configuracion();
            config4.Instance = InstanceEntity.Modify;
            config4.VALOR_CONFIGURACION = model.PROVINCIAS == true ? 1 : 0;
            config4.ID_CONFIGURACION = 4;
            bool result4 = proxy.SaveConfiguracion(ref config4);

            var config5 = new Configuracion();
            config5.Instance = InstanceEntity.Modify;
            config5.VALOR_CONFIGURACION = model.DEPARTAMENTOS == true ? 1 : 0;
            config5.ID_CONFIGURACION = 5;
            bool result5 = proxy.SaveConfiguracion(ref config5);

            var config6 = new Configuracion();
            config6.Instance = InstanceEntity.Modify;
            config6.VALOR_CONFIGURACION = model.PAISES == true ? 1 : 0;
            config6.ID_CONFIGURACION = 6;
            bool result6 = proxy.SaveConfiguracion(ref config6);

            var config7 = new Configuracion();
            config7.Instance = InstanceEntity.Modify;
            config7.VALOR_CONFIGURACION = model.NRO_TELEFONO == true ? 1 : 0;
            config7.ID_CONFIGURACION = 7;
            bool result7 = proxy.SaveConfiguracion(ref config7);

            var config8 = new Configuracion();
            config8.Instance = InstanceEntity.Modify;
            config8.VALOR_CONFIGURACION = model.NRO_LICENCIA == true ? 1 : 0;
            config8.ID_CONFIGURACION = 8;
            bool result8 = proxy.SaveConfiguracion(ref config8);

            var config9 = new Configuracion();
            config9.Instance = InstanceEntity.Modify;
            config9.VALOR_CONFIGURACION = model.TIPOUSOS == true ? 1 : 0;
            config9.ID_CONFIGURACION = 9;
            bool result9 = proxy.SaveConfiguracion(ref config9);


            var config10 = new Configuracion();
            config10.Instance = InstanceEntity.Modify;
            config10.VALOR_CONFIGURACION = model.APLICAR_EN == true ? 1 : 0;
            config10.ID_CONFIGURACION = 10;
            bool result10 = proxy.SaveConfiguracion(ref config10);

            var config11 = new Configuracion();
            config11.Instance = InstanceEntity.Modify;
            config11.VALOR_CONFIGURACION = model.AMBITOS == true ? 1 : 0;
            config11.ID_CONFIGURACION = 11;
            bool result11 = proxy.SaveConfiguracion(ref config11);

            var config12 = new Configuracion();
            config12.Instance = InstanceEntity.Modify;
            config12.VALOR_CONFIGURACION = model.VIGENCIA == true ? 1 : 0;
            config12.ID_CONFIGURACION = 12;
            bool result12 = proxy.SaveConfiguracion(ref config12);

            var config13 = new Configuracion();
            config13.Instance = InstanceEntity.Modify;
            config13.VALOR_CONFIGURACION = model.LICENCIA == true ? 1 : 0;
            config13.ID_CONFIGURACION = 13;
            bool result13 = proxy.SaveConfiguracion(ref config13);

            var config14 = new Configuracion();
            config14.Instance = InstanceEntity.Modify;
            config14.VALOR_CONFIGURACION = model.NRO_COMITE == true ? 1 : 0;
            config14.ID_CONFIGURACION = 14;
            bool result14 = proxy.SaveConfiguracion(ref config14);

            var config15 = new Configuracion();
            config15.Instance = InstanceEntity.Modify;
            config15.VALOR_CONFIGURACION = model.ANIO == true ? 1 : 0;
            config15.ID_CONFIGURACION = 15;
            bool result15 = proxy.SaveConfiguracion(ref config15);

            var config16 = new Configuracion();
            config16.Instance = InstanceEntity.Modify;
            config16.VALOR_CONFIGURACION = model.CADUCADAS == true ? 1 : 0;
            config16.ID_CONFIGURACION = 16;
            bool result16 = proxy.SaveConfiguracion(ref config16);

            var config17 = new Configuracion();
            config17.Instance = InstanceEntity.Modify;
            config17.VALOR_CONFIGURACION = model.RENOVADOS == true ? 1 : 0;
            config17.ID_CONFIGURACION = 17;
            bool result17 = proxy.SaveConfiguracion(ref config17);

            var config18 = new Configuracion();
            config18.Instance = InstanceEntity.Modify;
            config18.VALOR_CONFIGURACION = model.DESCRIPCION == true ? 1 : 0;
            config18.ID_CONFIGURACION = 18;
            bool result18 = proxy.SaveConfiguracion(ref config18);


            return Json(true, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}
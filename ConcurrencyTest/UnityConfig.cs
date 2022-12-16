using System.Web.Mvc;
using Unity.AspNet.Mvc;
using Unity;
using Unity.Injection;
using V4mvc.Entities;
using V4mvc.DataAccess;
using System.Configuration;
using System;



namespace V4mvc.ConcurrencyTest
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
            container.RegisterType<V4mvc.DataAccess.IDataAccessEnterprise, V4mvc.DataAccess.DataAccessEnterprise>(new PerRequestLifetimeManager());


            //----------------------[BEGIN DATA-ACCESS CLASS/INTERFACE MAPPING]------------------------------------------------
            container.RegisterType<V4mvc.DataAccess.IDAAdmin, V4mvc.DataAccess.DAAdmin>();
            container.RegisterType<V4mvc.DataAccess.IDABonosValor, V4mvc.DataAccess.DABonosValor>();
            container.RegisterType<V4mvc.DataAccess.IDAColab_Usuario, V4mvc.DataAccess.DAColab_Usuario>();
            container.RegisterType<V4mvc.DataAccess.IDACasino, V4mvc.DataAccess.DACasino>();
            container.RegisterType<V4mvc.DataAccess.IDACcostos, V4mvc.DataAccess.DACcostos>();
            container.RegisterType<V4mvc.DataAccess.IDACert_Auditoria, V4mvc.DataAccess.DACert_Auditoria>();
            container.RegisterType<V4mvc.DataAccess.IDACTRLing, V4mvc.DataAccess.DACTRLing>();
            container.RegisterType<V4mvc.DataAccess.IDACTRLultimo, V4mvc.DataAccess.DACTRLultimo>();
            container.RegisterType<V4mvc.DataAccess.IDADepartamento, V4mvc.DataAccess.DADepartamento>();
            container.RegisterType<V4mvc.DataAccess.IDADestinatarios, V4mvc.DataAccess.DADestinatarios>();
            container.RegisterType<V4mvc.DataAccess.IDADireccion, V4mvc.DataAccess.DADireccion>();
            container.RegisterType<V4mvc.DataAccess.IDADivisiones, V4mvc.DataAccess.DADivisiones>();
            container.RegisterType<V4mvc.DataAccess.IDAEnterprise, V4mvc.DataAccess.DAEnterprise>();
            container.RegisterType<V4mvc.DataAccess.IDAGerencia, V4mvc.DataAccess.DAGerencia>();
            container.RegisterType<V4mvc.DataAccess.IDAInformes_Certificacion, V4mvc.DataAccess.DAInformes_Certificacion>();
            container.RegisterType<V4mvc.DataAccess.IDALocal, V4mvc.DataAccess.DALocal>();
            container.RegisterType<V4mvc.DataAccess.IDAOST, V4mvc.DataAccess.DAOST>();
            container.RegisterType<V4mvc.DataAccess.IDAOSTArbol, V4mvc.DataAccess.DAOSTArbol>();
            container.RegisterType<V4mvc.DataAccess.IDAReservas_Exsico, V4mvc.DataAccess.DAReservas_Exsico>();
            container.RegisterType<V4mvc.DataAccess.IDARol, V4mvc.DataAccess.DARol>();
            container.RegisterType<V4mvc.DataAccess.IDARoles, V4mvc.DataAccess.DARoles>();
            container.RegisterType<V4mvc.DataAccess.IDASector, V4mvc.DataAccess.DASector>();
            container.RegisterType<V4mvc.DataAccess.IDAServicio, V4mvc.DataAccess.DAServicio>();
            container.RegisterType<V4mvc.DataAccess.IDATab_Reservasico, V4mvc.DataAccess.DATab_Reservasico>();
            container.RegisterType<V4mvc.DataAccess.IDATab_TipoPase, V4mvc.DataAccess.DATab_TipoPase>();
            container.RegisterType<V4mvc.DataAccess.IDATab_TipoExsico, V4mvc.DataAccess.DATab_TipoExsico>();
            container.RegisterType<V4mvc.DataAccess.IDATab_TipoPase_Division, V4mvc.DataAccess.DATab_TipoPase_Division>();
            container.RegisterType<V4mvc.DataAccess.IDATipo_Sector, V4mvc.DataAccess.DATipo_Sector>();
            container.RegisterType<V4mvc.DataAccess.IDATurnos, V4mvc.DataAccess.DATurnos>();
            container.RegisterType<V4mvc.DataAccess.IDAWC_Informes_Certificacion, V4mvc.DataAccess.DAWC_Informes_Certificacion>();
            container.RegisterType<V4mvc.DataAccess.IDAWC_Menu, V4mvc.DataAccess.DAWC_Menu>();
            container.RegisterType<V4mvc.DataAccess.IDAWC_SubMenu, V4mvc.DataAccess.DAWC_SubMenu>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkers, V4mvc.DataAccess.DAWorkers>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersLocal, V4mvc.DataAccess.DAWorkersLocal>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersLocal_Bono_Resumen, V4mvc.DataAccess.DAWorkersLocal_Bono_Resumen>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Enterprise, V4mvc.DataAccess.DADocs_Enterprise>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_TipoPase, V4mvc.DataAccess.DADocs_TipoPase>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Workers, V4mvc.DataAccess.DADocs_Workers>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Disputa, V4mvc.DataAccess.DADocs_Disputa>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Fec_TipoPase, V4mvc.DataAccess.DADocs_Fec_TipoPase>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Fec, V4mvc.DataAccess.DADocs_Fec>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Ost, V4mvc.DataAccess.DADocs_Ost>();
            container.RegisterType<V4mvc.DataAccess.IDADocs, V4mvc.DataAccess.DADocs>();
            container.RegisterType<V4mvc.DataAccess.IDALicencias, V4mvc.DataAccess.DALicencias>();
            container.RegisterType<V4mvc.DataAccess.IDALotePases, V4mvc.DataAccess.DALotePases>();
            container.RegisterType<V4mvc.DataAccess.IDALotePasesFun, V4mvc.DataAccess.DALotePasesFun>();
            container.RegisterType<V4mvc.DataAccess.IDATab_TipoContrato, V4mvc.DataAccess.DATab_TipoContrato>();
            container.RegisterType<V4mvc.DataAccess.IDAMutualidad, V4mvc.DataAccess.DAMutualidad>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Formato, V4mvc.DataAccess.DADocs_Formato>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Fec_Workers, V4mvc.DataAccess.DADocs_Fec_Workers>();
            container.RegisterType<V4mvc.DataAccess.IDAReqVal_Docs, V4mvc.DataAccess.DAReqVal_Docs>();
            container.RegisterType<V4mvc.DataAccess.IDAArchivos, V4mvc.DataAccess.DAArchivos>();
            container.RegisterType<V4mvc.DataAccess.IDAA054_MotivoFiniquito, V4mvc.DataAccess.DAA054_MotivoFiniquito>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Workers_Mutual, V4mvc.DataAccess.DADocs_Workers_Mutual>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Workers_Data, V4mvc.DataAccess.DADocs_Workers_Data>();
            container.RegisterType<V4mvc.DataAccess.IDADotacion_Servicios_Ost, V4mvc.DataAccess.DADotacion_Servicios_Ost>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkers_MotivoFiniquito, V4mvc.DataAccess.DAWorkers_MotivoFiniquito>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkers_Licencias, V4mvc.DataAccess.DAWorkers_Licencias>();
            container.RegisterType<V4mvc.DataAccess.IDATurno_Disputa, V4mvc.DataAccess.DATurno_Disputa>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Disputa_Rechazo, V4mvc.DataAccess.DADocs_Disputa_Rechazo>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Tipo_Rechazo, V4mvc.DataAccess.DADocs_Tipo_Rechazo>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_ControlAcceso_Laboral, V4mvc.DataAccess.DADocs_ControlAcceso_Laboral>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_ControlAcceso_Laboral_Disputa, V4mvc.DataAccess.DADocs_ControlAcceso_Laboral_Disputa>();
            container.RegisterType<V4mvc.DataAccess.IDALiquidacion, V4mvc.DataAccess.DALiquidacion>();
            container.RegisterType<V4mvc.DataAccess.IDALiquidacion_Disputa, V4mvc.DataAccess.DALiquidacion_Disputa>();
            container.RegisterType<V4mvc.DataAccess.IDATransport_Division_Pases, V4mvc.DataAccess.DATransport_Division_Pases>();
            container.RegisterType<V4mvc.DataAccess.IDATypeTrans, V4mvc.DataAccess.DATypeTrans>();
            container.RegisterType<V4mvc.DataAccess.IDATransport, V4mvc.DataAccess.DATransport>();
            container.RegisterType<V4mvc.DataAccess.IDATransport_Division, V4mvc.DataAccess.DATransport_Division>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Transport, V4mvc.DataAccess.DADocs_Transport>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Transport_Rechazo, V4mvc.DataAccess.DADocs_Transport_Rechazo>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Disputa_Trans, V4mvc.DataAccess.DADocs_Disputa_Trans>();
            container.RegisterType<V4mvc.DataAccess.IDAWC_Informes_Certificacion, V4mvc.DataAccess.DAWC_Informes_Certificacion>();
            container.RegisterType<V4mvc.DataAccess.IDAInformes_Certificacion, V4mvc.DataAccess.DAInformes_Certificacion>();
            container.RegisterType<V4mvc.DataAccess.IDATab_Combustible, V4mvc.DataAccess.DATab_Combustible>();
            container.RegisterType<V4mvc.DataAccess.IDATab_Traccion, V4mvc.DataAccess.DATab_Traccion>();
            container.RegisterType<V4mvc.DataAccess.IDAFiniquitos, V4mvc.DataAccess.DAFiniquitos>();
            container.RegisterType<V4mvc.DataAccess.IDAMotivo_Finiquito, V4mvc.DataAccess.DAMotivo_Finiquito>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Workers_Rechazo, V4mvc.DataAccess.DADocs_Workers_Rechazo>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkerCategory, V4mvc.DataAccess.DAWorkerCategory>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkerSubCategory, V4mvc.DataAccess.DAWorkerSubCategory>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkerZonaPase, V4mvc.DataAccess.DAWorkerZonaPase>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkerZonaPaseHst, V4mvc.DataAccess.DAWorkerZonaPaseHst>();
            container.RegisterType<V4mvc.DataAccess.IDADivAprobacionMedico, V4mvc.DataAccess.DADivAprobacionMedico>();
            container.RegisterType<V4mvc.DataAccess.IDACharlas, V4mvc.DataAccess.DACharlas>();
            container.RegisterType<V4mvc.DataAccess.IDACharlhist, V4mvc.DataAccess.DACharlhist>();
            container.RegisterType<V4mvc.DataAccess.IDACursoProg, V4mvc.DataAccess.DACursoProg>();
            container.RegisterType<V4mvc.DataAccess.IDACursoReserva, V4mvc.DataAccess.DACursoReserva>();
            container.RegisterType<V4mvc.DataAccess.IDACursosSalas, V4mvc.DataAccess.DACursosSalas>();
            container.RegisterType<V4mvc.DataAccess.IDAProgBus, V4mvc.DataAccess.DAProgBus>();
            container.RegisterType<V4mvc.DataAccess.IDAReserva_Bus, V4mvc.DataAccess.DAReserva_Bus>();
            container.RegisterType<V4mvc.DataAccess.IDAViajes_Parametros, V4mvc.DataAccess.DAViajes_Parametros>();
            container.RegisterType<V4mvc.DataAccess.IDABusOrigen, V4mvc.DataAccess.DABusOrigen>();
            container.RegisterType<V4mvc.DataAccess.IDABusDestino, V4mvc.DataAccess.DABusDestino>();
            container.RegisterType<V4mvc.DataAccess.IDAOSTAdmin, V4mvc.DataAccess.DAOSTAdmin>();
            container.RegisterType<V4mvc.DataAccess.IDAOSTCombust, V4mvc.DataAccess.DAOSTCombust>();
            container.RegisterType<V4mvc.DataAccess.IDAOSTSubc, V4mvc.DataAccess.DAOSTSubc>();
            container.RegisterType<V4mvc.DataAccess.IDAOSTDivLocal, V4mvc.DataAccess.DAOSTDivLocal>();
            container.RegisterType<V4mvc.DataAccess.IDAInstalacionFaena, V4mvc.DataAccess.DAInstalacionFaena>();
            container.RegisterType<V4mvc.DataAccess.IDALogDocsOST2, V4mvc.DataAccess.DALogDocsOST2>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_OST_Prevencionista, V4mvc.DataAccess.DADocs_OST_Prevencionista>();
            container.RegisterType<V4mvc.DataAccess.IDAColab_WC_SubMenu, V4mvc.DataAccess.DAColab_WC_SubMenu>();
            container.RegisterType<V4mvc.DataAccess.IDATab_ModuloEc, V4mvc.DataAccess.DATab_ModuloEc>();
            container.RegisterType<V4mvc.DataAccess.IDAReservas_Revision_Vehicular, V4mvc.DataAccess.DAReservas_Revision_Vehicular>();
            container.RegisterType<V4mvc.DataAccess.IDAV_Ctrl_Lab_Ultimo, V4mvc.DataAccess.DAV_Ctrl_Lab_Ultimo>();
            container.RegisterType<V4mvc.DataAccess.IDATimeline, V4mvc.DataAccess.DATimeline>();
            container.RegisterType<V4mvc.DataAccess.IDAPolizas, V4mvc.DataAccess.DAPolizas>();
            container.RegisterType<V4mvc.DataAccess.IDACert_Deudas, V4mvc.DataAccess.DACert_Deudas>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_Disputa_CLaboral, V4mvc.DataAccess.DADocs_Disputa_CLaboral>();
            container.RegisterType<V4mvc.DataAccess.IDACert_Tasas, V4mvc.DataAccess.DACert_Tasas>();
            container.RegisterType<V4mvc.DataAccess.IDACert_No_Deuda, V4mvc.DataAccess.DACert_No_Deuda>();
            container.RegisterType<V4mvc.DataAccess.IDAComprobante_Sueldo, V4mvc.DataAccess.DAComprobante_Sueldo>();
            container.RegisterType<V4mvc.DataAccess.IDA_F29, V4mvc.DataAccess.DA_F29>();
            container.RegisterType<V4mvc.DataAccess.IDAA056_Form30, V4mvc.DataAccess.DAA056_Form30>();
            container.RegisterType<V4mvc.DataAccess.IDAA056_Form30_1, V4mvc.DataAccess.DAA056_Form30_1>();
            container.RegisterType<V4mvc.DataAccess.IDARemuneraciones_Propio, V4mvc.DataAccess.DARemuneraciones_Propio>();
            container.RegisterType<V4mvc.DataAccess.IDAPlanilla_Cotizacion, V4mvc.DataAccess.DAPlanilla_Cotizacion>();
            container.RegisterType<V4mvc.DataAccess.IDAPoliza_Muerte, V4mvc.DataAccess.DAPoliza_Muerte>();
            container.RegisterType<V4mvc.DataAccess.IDAPoliza_MuerteNatural, V4mvc.DataAccess.DAPoliza_MuerteNatural>();
            container.RegisterType<V4mvc.DataAccess.IDAPoliza_Salud, V4mvc.DataAccess.DAPoliza_Salud>();
            container.RegisterType<V4mvc.DataAccess.IDARegion, V4mvc.DataAccess.DARegion>();
            container.RegisterType<V4mvc.DataAccess.IDACheck, V4mvc.DataAccess.DACheck>();
            container.RegisterType<V4mvc.DataAccess.IDACheck_Checkinginghead, V4mvc.DataAccess.DACheck_Checkinginghead>();
            container.RegisterType<V4mvc.DataAccess.IDAA024_Divisiones, V4mvc.DataAccess.DAA024_Divisiones>();
            container.RegisterType<V4mvc.DataAccess.IDAA027_Mandantes, V4mvc.DataAccess.DAA027_Mandantes>();
            container.RegisterType<V4mvc.DataAccess.IDAA036_CursoProg_Docs, V4mvc.DataAccess.DAA036_CursoProg_Docs>();
            container.RegisterType<V4mvc.DataAccess.IDAA036_CursoParametros, V4mvc.DataAccess.DAA036_CursoParametros>();
            container.RegisterType<V4mvc.DataAccess.IDAA056_Form30_1_Det, V4mvc.DataAccess.DAA056_Form30_1_Det>();
            container.RegisterType<V4mvc.DataAccess.IDAA407_dotacion_docs_emp_2, V4mvc.DataAccess.DAA407_dotacion_docs_emp_2>();
            container.RegisterType<V4mvc.DataAccess.IDARemulogproceso, V4mvc.DataAccess.DARemulogproceso>();
            container.RegisterType<V4mvc.DataAccess.IDADocs_OST2, V4mvc.DataAccess.DADocs_OST2>();
            container.RegisterType<V4mvc.DataAccess.IDAParametros_V2, V4mvc.DataAccess.DAParametros_V2>();
            container.RegisterType<V4mvc.DataAccess.IDAA400_Auditoria, V4mvc.DataAccess.DAA400_Auditoria>();
            container.RegisterType<V4mvc.DataAccess.IDALinksVideosV4, V4mvc.DataAccess.DALinksVideosV4>();
            container.RegisterType<V4mvc.DataAccess.IDAVideos, V4mvc.DataAccess.DAVideos>();
            container.RegisterType<V4mvc.DataAccess.IDAModulos_Videos_v4, V4mvc.DataAccess.DAModulos_Videos_v4>();
            container.RegisterType<V4mvc.DataAccess.IDAAprobacion_SubContratos, V4mvc.DataAccess.DAAprobacion_SubContratos>();
            container.RegisterType<V4mvc.DataAccess.IDATabEstadoPase, V4mvc.DataAccess.DATabEstadoPase>();
            container.RegisterType<V4mvc.DataAccess.IDAA036Cursoprog, V4mvc.DataAccess.DAA036Cursoprog>();
            container.RegisterType<V4mvc.DataAccess.IDAAAQ_Categorias, V4mvc.DataAccess.DAAAQ_Categorias>();
            container.RegisterType<V4mvc.DataAccess.IDAAAQ_Regimen, V4mvc.DataAccess.DAAAQ_Regimen>();
            container.RegisterType<V4mvc.DataAccess.IDACertDesautorizacionTransport, V4mvc.DataAccess.DACertDesautorizacionTransport>();
            container.RegisterType<V4mvc.DataAccess.IDAEmpresascertificadoras, V4mvc.DataAccess.DAEmpresascertificadoras>();
            container.RegisterType<V4mvc.DataAccess.IDAAAQ_Puestos, V4mvc.DataAccess.DAAAQ_Puestos>();
            container.RegisterType<V4mvc.DataAccess.IDAEvaluacionesOficio, V4mvc.DataAccess.DAEvaluacionesOficio>();
            container.RegisterType<V4mvc.DataAccess.IDACharlas_Division, V4mvc.DataAccess.DACharlas_Division>();
            container.RegisterType<V4mvc.DataAccess.IDAA025Area, V4mvc.DataAccess.DAA025Area>();
            container.RegisterType<V4mvc.DataAccess.IDACursoClasificaciones, V4mvc.DataAccess.DACursoClasificaciones>();
            container.RegisterType<V4mvc.DataAccess.IDACursoAmbitos, V4mvc.DataAccess.DACursoAmbitos>();
            container.RegisterType<V4mvc.DataAccess.IDACursosProgramados, V4mvc.DataAccess.DACursosProgramados>();
            container.RegisterType<V4mvc.DataAccess.IDADocumentosContratistas, V4mvc.DataAccess.DADocumentosContratistas>();
            container.RegisterType<V4mvc.DataAccess.IDAFlotaBus, V4mvc.DataAccess.DAFlotaBus>();
            container.RegisterType<V4mvc.DataAccess.IDARecorridos, V4mvc.DataAccess.DARecorridos>();
            container.RegisterType<V4mvc.DataAccess.IDADocsGrupos, V4mvc.DataAccess.DADocsGrupos>();
            container.RegisterType<V4mvc.DataAccess.IDATalleresVeh, V4mvc.DataAccess.DATalleresVeh>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersdatos, V4mvc.DataAccess.DAWorkersdatos>();
            container.RegisterType<V4mvc.DataAccess.IDACenso_Div, V4mvc.DataAccess.DACenso_Div>();
            //container.RegisterType<V4mvc.DataAccess.IDACheckListTiempoInspeccion, V4mvc.DataAccess.DACheckListTiempoInspeccion>();
            container.RegisterType<V4mvc.DataAccess.IDAChecklistTiempo, V4mvc.DataAccess.DAChecklistTiempo>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersLicEntrega, V4mvc.DataAccess.DAWorkersLicEntrega>();
            container.RegisterType<V4mvc.DataAccess.IDAChecklistTipo, V4mvc.DataAccess.DAChecklistTipo>();
            container.RegisterType<V4mvc.DataAccess.IDACheckTipo, V4mvc.DataAccess.DACheckTipo>();
            container.RegisterType<V4mvc.DataAccess.IDACheckGroup, V4mvc.DataAccess.DACheckGroup>();
            container.RegisterType<V4mvc.DataAccess.IDACheckGrouptype, V4mvc.DataAccess.DACheckGrouptype>();
            container.RegisterType<V4mvc.DataAccess.IDACheckDetail, V4mvc.DataAccess.DACheckDetail>();
            //container.RegisterType<V4mvc.DataAccess.IDACheckGroupLog, V4mvc.DataAccess.DACheckGroupLog>();
            container.RegisterType<V4mvc.DataAccess.IDADocsManuales, V4mvc.DataAccess.DADocsManuales>();
            container.RegisterType<V4mvc.DataAccess.IDADocsProc, V4mvc.DataAccess.DADocsProc>();
            container.RegisterType<V4mvc.DataAccess.IDAA059_Gpscoord, V4mvc.DataAccess.DAA059_Gpscoord>();
            container.RegisterType<V4mvc.DataAccess.IDABloqueosHst, V4mvc.DataAccess.DABloqueosHst>();
            container.RegisterType<V4mvc.DataAccess.IDADocsBloqueos, V4mvc.DataAccess.DADocsBloqueos>();
            container.RegisterType<V4mvc.DataAccess.IDACheckCargaDocs, V4mvc.DataAccess.DACheckCargaDocs>();
            container.RegisterType<V4mvc.DataAccess.IDACheckCargaCorreo, V4mvc.DataAccess.DACheckCargaCorreo>();
            container.RegisterType<V4mvc.DataAccess.IDACheckCheckingdetail, V4mvc.DataAccess.DACheckCheckingdetail>();
            container.RegisterType<V4mvc.DataAccess.IDAExcepciones_Solicitud, V4mvc.DataAccess.DAExcepciones_Solicitud>();
            container.RegisterType<V4mvc.DataAccess.IDATipo_Excepcion, V4mvc.DataAccess.DATipo_Excepcion>();
            container.RegisterType<V4mvc.DataAccess.IDAFacilityCode, V4mvc.DataAccess.DAFacilityCode>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersZonaAut, V4mvc.DataAccess.DAWorkersZonaAut>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersTarjeta, V4mvc.DataAccess.DAWorkersTarjeta>();
            container.RegisterType<V4mvc.DataAccess.IDAServicioReemplazo, V4mvc.DataAccess.DAServicioReemplazo>();
            container.RegisterType<V4mvc.DataAccess.IDADisponibilidadAsientos, V4mvc.DataAccess.DADisponibilidadAsientos>();
            container.RegisterType<V4mvc.DataAccess.IDAAviso_Wcs, V4mvc.DataAccess.DAAviso_Wcs>();
            container.RegisterType<V4mvc.DataAccess.IDACheckZona, V4mvc.DataAccess.DACheckZona>();
            container.RegisterType<V4mvc.DataAccess.IDABloqueoOstempresaHist, V4mvc.DataAccess.DABloqueoOstempresaHist>();
            container.RegisterType<V4mvc.DataAccess.IDABloqueoOstempresaHist, V4mvc.DataAccess.DABloqueoOstempresaHist>();
            container.RegisterType<V4mvc.DataAccess.IDAExcepcionesFlujosAprobacion, V4mvc.DataAccess.DAExcepcionesFlujosAprobacion>();
            container.RegisterType<V4mvc.DataAccess.IDAReservaBusConvenios, V4mvc.DataAccess.DAReservaBusConvenios>();
            container.RegisterType<V4mvc.DataAccess.IDAExcepcionesSolicitudFuncionariosDet, V4mvc.DataAccess.DAExcepcionesSolicitudFuncionariosDet>();
            container.RegisterType<V4mvc.DataAccess.IDAExcepcionesSolicitudVehiculosDet, V4mvc.DataAccess.DAExcepcionesSolicitudVehiculosDet>();
            container.RegisterType<V4mvc.DataAccess.IDAHotel, V4mvc.DataAccess.DAHotel>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelEstadoHabitacion, V4mvc.DataAccess.DAHotelEstadoHabitacion>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelTipoHabitacion, V4mvc.DataAccess.DAHotelTipoHabitacion>();
            container.RegisterType<V4mvc.DataAccess.IDAOstTransporteCuota, V4mvc.DataAccess.DAOstTransporteCuota>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersFotocheck, V4mvc.DataAccess.DAWorkersFotocheck>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelCamas, V4mvc.DataAccess.DAHotelCamas>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelCamasHechas, V4mvc.DataAccess.DAHotelCamasHechas>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelCamasHechasLog, V4mvc.DataAccess.DAHotelCamasHechasLog>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelPieza, V4mvc.DataAccess.DAHotelPieza>();
            container.RegisterType<V4mvc.DataAccess.IDADocsWorkersFaltas, V4mvc.DataAccess.DADocsWorkersFaltas>();
            container.RegisterType<V4mvc.DataAccess.IDAFaltas, V4mvc.DataAccess.DAFaltas>();
            container.RegisterType<V4mvc.DataAccess.IDAExcepcionesDocumentosVehi, V4mvc.DataAccess.DAExcepcionesDocumentosVehi>();
            container.RegisterType<V4mvc.DataAccess.IDATabUsuario, V4mvc.DataAccess.DATabUsuario>();
            container.RegisterType<V4mvc.DataAccess.IDASuptcia, V4mvc.DataAccess.DASuptcia>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelPieza, V4mvc.DataAccess.DAHotelPieza>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelCamas, V4mvc.DataAccess.DAHotelCamas>();
            container.RegisterType<V4mvc.DataAccess.IDAExcepcionesDocumentosVehi, V4mvc.DataAccess.DAExcepcionesDocumentosVehi>();
            container.RegisterType<V4mvc.DataAccess.IDAExcepcionesDocumentosWorkers, V4mvc.DataAccess.DAExcepcionesDocumentosWorkers>();
            container.RegisterType<V4mvc.DataAccess.IDAAAQ_Lotizacion, V4mvc.DataAccess.DAAAQ_Lotizacion>();
            container.RegisterType<V4mvc.DataAccess.IDACheckChecking, V4mvc.DataAccess.DACheckChecking>();
            container.RegisterType<V4mvc.DataAccess.IDACheckCheckzona, V4mvc.DataAccess.DACheckCheckzona>();
            container.RegisterType<V4mvc.DataAccess.IDAAAQ_ASI_Tipopapeleta, V4mvc.DataAccess.DAAAQ_ASI_Tipopapeleta>();
            container.RegisterType<V4mvc.DataAccess.IDASublocal, V4mvc.DataAccess.DASublocal>();
            container.RegisterType<V4mvc.DataAccess.IDABonosPactados, V4mvc.DataAccess.DABonosPactados>();
            container.RegisterType<V4mvc.DataAccess.IDATipo_Bono, V4mvc.DataAccess.DATipo_Bono>();
            container.RegisterType<V4mvc.DataAccess.IDATramos, V4mvc.DataAccess.DATramos>();
            container.RegisterType<V4mvc.DataAccess.IDATramosServicios, V4mvc.DataAccess.DATramosServicios>();
            container.RegisterType<V4mvc.DataAccess.IDADocsEspecificoTipo, V4mvc.DataAccess.DADocsEspecificoTipo>();
            container.RegisterType<V4mvc.DataAccess.IDATipoAlertaEspecifico, V4mvc.DataAccess.DATipoAlertaEspecifico>();
            container.RegisterType<V4mvc.DataAccess.IDADocsEspecificoTablas, V4mvc.DataAccess.DADocsEspecificoTablas>();
            container.RegisterType<V4mvc.DataAccess.IDADocsEspecificoCampos, V4mvc.DataAccess.DADocsEspecificoCampos>();
            container.RegisterType<V4mvc.DataAccess.IDADocsEspecificoUnion, V4mvc.DataAccess.DADocsEspecificoUnion>();
            container.RegisterType<V4mvc.DataAccess.IDADocsEspecificoClaves, V4mvc.DataAccess.DADocsEspecificoClaves>();
            container.RegisterType<V4mvc.DataAccess.IDARemuneraciones, V4mvc.DataAccess.DARemuneraciones>();
            container.RegisterType<V4mvc.DataAccess.IDALogCertAuditoria, V4mvc.DataAccess.DALogCertAuditoria>();
            container.RegisterType<V4mvc.DataAccess.IDABonosPactados_Hist, V4mvc.DataAccess.DABonosPactados_Hist>();
            container.RegisterType<V4mvc.DataAccess.IDABonosValor_Hist, V4mvc.DataAccess.DABonosValor_Hist>();
            container.RegisterType<V4mvc.DataAccess.IDAExtranjero, V4mvc.DataAccess.DAExtranjero>();
            container.RegisterType<V4mvc.DataAccess.IDAPolizasPago, V4mvc.DataAccess.DAPolizasPago>();
            container.RegisterType<V4mvc.DataAccess.IDAAreaConduccion, V4mvc.DataAccess.DAAreaConduccion>();
            container.RegisterType<V4mvc.DataAccess.IDAAreasTematicas, V4mvc.DataAccess.DAAreasTematicas>();
            container.RegisterType<V4mvc.DataAccess.IDAAsiste, V4mvc.DataAccess.DAAsiste>();
            container.RegisterType<V4mvc.DataAccess.IDAPartescursados, V4mvc.DataAccess.DAPartescursados>();
            container.RegisterType<V4mvc.DataAccess.IDABloqueoSocios, V4mvc.DataAccess.DABloqueoSocios>();
            container.RegisterType<V4mvc.DataAccess.IDAUsuarioCertLocal, V4mvc.DataAccess.DAUsuarioCertLocal>();
            container.RegisterType<V4mvc.DataAccess.IDAOSTArbol, V4mvc.DataAccess.DAOSTArbol>();

            container.RegisterType<V4mvc.DataAccess.IDACharlas_Doc, V4mvc.DataAccess.DACharlas_Doc>();
            container.RegisterType<V4mvc.DataAccess.IDACursosEvaluaciones, V4mvc.DataAccess.DACursosEvaluaciones>();
            container.RegisterType<V4mvc.DataAccess.IDACursosSecciones, V4mvc.DataAccess.DACursosSecciones>();
            container.RegisterType<V4mvc.DataAccess.IDACursosPreguntas, V4mvc.DataAccess.DACursosPreguntas>();
            container.RegisterType<V4mvc.DataAccess.IDACursosRespuestas, V4mvc.DataAccess.DACursosRespuestas>();
            container.RegisterType<V4mvc.DataAccess.IDAEvaluacionPersona, V4mvc.DataAccess.DAEvaluacionPersona>();
            container.RegisterType<V4mvc.DataAccess.IDAPreguntaEvaluacionPersona, V4mvc.DataAccess.DAPreguntaEvaluacionPersona>();
            container.RegisterType<V4mvc.DataAccess.IDACursosReservaSeparacion, V4mvc.DataAccess.DACursosReservaSeparacion>();
            container.RegisterType<V4mvc.DataAccess.IDAMensajes, V4mvc.DataAccess.DAMensajes>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersLicenciasAnexoa1, V4mvc.DataAccess.DAWorkersLicenciasAnexoa1>();
            container.RegisterType<V4mvc.DataAccess.IDAWorkersLicenciasAnexoa1Temp, V4mvc.DataAccess.DAWorkersLicenciasAnexoa1Temp>();
            container.RegisterType<V4mvc.DataAccess.IDADocsCompNpisos, V4mvc.DataAccess.DADocsCompNpisos>();
            container.RegisterType<V4mvc.DataAccess.IDATalleres, V4mvc.DataAccess.DATalleres>();
            container.RegisterType<V4mvc.DataAccess.IDADocsWorkersTaller, V4mvc.DataAccess.DADocsWorkersTaller>();
            container.RegisterType<V4mvc.DataAccess.IDATabRevisionveh, V4mvc.DataAccess.DATabRevisionveh>();
            container.RegisterType<V4mvc.DataAccess.IDAA036_Cursosalas, V4mvc.DataAccess.DAA036_Cursosalas>();
            container.RegisterType<V4mvc.DataAccess.IDARegdispositivo, V4mvc.DataAccess.DARegdispositivo>();
            container.RegisterType<V4mvc.DataAccess.IDATranquerasGrupos, V4mvc.DataAccess.DATranquerasGrupos>();
            container.RegisterType<V4mvc.DataAccess.IDACredencial, V4mvc.DataAccess.DACredencial>();
            container.RegisterType<V4mvc.DataAccess.IDAHotelReserva, V4mvc.DataAccess.DAHotelReserva>();
            container.RegisterType<V4mvc.DataAccess.IDABonoIp, V4mvc.DataAccess.DABonoIp>();
            container.RegisterType<V4mvc.DataAccess.IDABonoItc, V4mvc.DataAccess.DABonoItc>();
            container.RegisterType<V4mvc.DataAccess.IDABonoIts, V4mvc.DataAccess.DABonoIts>();
            container.RegisterType<V4mvc.DataAccess.IDAAvisosMailing, V4mvc.DataAccess.DAAvisosMailing>();
            container.RegisterType<V4mvc.DataAccess.IDATramosReajusteDivision, V4mvc.DataAccess.DATramosReajusteDivision>();
            container.RegisterType<V4mvc.DataAccess.IDAPais, V4mvc.DataAccess.DAPais>();
            container.RegisterType<V4mvc.DataAccess.IDAReservaBusDetalle, V4mvc.DataAccess.DAReservaBusDetalle>();

        
        }
     
    }
}
using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Unity;

using PromPeru.BusinessLogic;
using PromPeru.Entities;

namespace PromPeru
{
	public partial class ServiceProxyClient : IServiceProxyClient
	{

		#region [ Propiedades ]

		[Dependency]
		public IBLConfiguracion BL_Configuracion { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLConfiguracion BL_Configuracion)
		{
			this.BL_Configuracion = BL_Configuracion;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Configuracion> GetAllConfiguracions()
		{
			try
			{
				return this.BL_Configuracion.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Configuracion GetOneConfiguracion(Int32 ID_CONFIGURACION)
		{
			try
			{
				return this.BL_Configuracion.GetOne(ID_CONFIGURACION);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveConfiguracion(ref Configuracion item)
		{
			try
			{
				return this.BL_Configuracion.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteConfiguracion(ref Configuracion item)
		{
			try
			{
				return this.BL_Configuracion.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveConfiguracions(ref ObservableCollection<Configuracion> items)
		{
			try
			{
				return this.BL_Configuracion.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

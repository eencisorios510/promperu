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
		public IBLTraduccion BL_Traduccion { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLTraduccion BL_Traduccion)
		{
			this.BL_Traduccion = BL_Traduccion;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Traduccion> GetAllTraduccions()
		{
			try
			{
				return this.BL_Traduccion.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Traduccion GetOneTraduccion(Int32 ID_TRADUCCION)
		{
			try
			{
				return this.BL_Traduccion.GetOne(ID_TRADUCCION);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveTraduccion(ref Traduccion item)
		{
			try
			{
				return this.BL_Traduccion.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteTraduccion(ref Traduccion item)
		{
			try
			{
				return this.BL_Traduccion.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveTraduccions(ref ObservableCollection<Traduccion> items)
		{
			try
			{
				return this.BL_Traduccion.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

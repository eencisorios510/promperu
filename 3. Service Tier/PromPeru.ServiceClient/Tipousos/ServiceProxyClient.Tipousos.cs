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
		public IBLTipousos BL_Tipousos { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLTipousos BL_Tipousos)
		{
			this.BL_Tipousos = BL_Tipousos;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Tipousos> GetAllTipousos()
		{
			try
			{
				return this.BL_Tipousos.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Tipousos GetOneTipouso(Int32 ID_TIPOUSOS)
		{
			try
			{
				return this.BL_Tipousos.GetOne(ID_TIPOUSOS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveTipouso(ref Tipousos item)
		{
			try
			{
				return this.BL_Tipousos.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteTipouso(ref Tipousos item)
		{
			try
			{
				return this.BL_Tipousos.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveTipousos(ref ObservableCollection<Tipousos> items)
		{
			try
			{
				return this.BL_Tipousos.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

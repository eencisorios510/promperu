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
		public IBLGiros BL_Giros { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLGiros BL_Giros)
		{
			this.BL_Giros = BL_Giros;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Giros> GetAllGiros()
		{
			try
			{
				return this.BL_Giros.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Giros GetOneGiro(Int32 ID_GIROS)
		{
			try
			{
				return this.BL_Giros.GetOne(ID_GIROS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveGiro(ref Giros item)
		{
			try
			{
				return this.BL_Giros.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteGiro(ref Giros item)
		{
			try
			{
				return this.BL_Giros.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveGiros(ref ObservableCollection<Giros> items)
		{
			try
			{
				return this.BL_Giros.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

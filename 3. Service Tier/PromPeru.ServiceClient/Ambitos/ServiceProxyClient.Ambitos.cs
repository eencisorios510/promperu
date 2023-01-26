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
		public IBLAmbitos BL_Ambitos { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLAmbitos BL_Ambitos)
		{
			this.BL_Ambitos = BL_Ambitos;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Ambitos> GetAllAmbitos()
		{
			try
			{
				return this.BL_Ambitos.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Ambitos GetOneAmbito(Int32 ID_AMBITOS)
		{
			try
			{
				return this.BL_Ambitos.GetOne(ID_AMBITOS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveAmbito(ref Ambitos item)
		{
			try
			{
				return this.BL_Ambitos.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteAmbito(ref Ambitos item)
		{
			try
			{
				return this.BL_Ambitos.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveAmbitos(ref ObservableCollection<Ambitos> items)
		{
			try
			{
				return this.BL_Ambitos.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

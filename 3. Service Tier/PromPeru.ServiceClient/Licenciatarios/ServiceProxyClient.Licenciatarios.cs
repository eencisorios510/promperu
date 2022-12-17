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
		public IBLLicenciatarios BL_Licenciatarios { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLLicenciatarios BL_Licenciatarios)
		{
			this.BL_Licenciatarios = BL_Licenciatarios;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Licenciatarios> GetAllLicenciatarios()
		{
			try
			{
				return this.BL_Licenciatarios.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Licenciatarios GetOneLicenciatario(Int32 ID_LICENCIATARIOS)
		{
			try
			{
				return this.BL_Licenciatarios.GetOne(ID_LICENCIATARIOS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveLicenciatario(ref Licenciatarios item)
		{
			try
			{
				return this.BL_Licenciatarios.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteLicenciatario(ref Licenciatarios item)
		{
			try
			{
				return this.BL_Licenciatarios.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveLicenciatarios(ref ObservableCollection<Licenciatarios> items)
		{
			try
			{
				return this.BL_Licenciatarios.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

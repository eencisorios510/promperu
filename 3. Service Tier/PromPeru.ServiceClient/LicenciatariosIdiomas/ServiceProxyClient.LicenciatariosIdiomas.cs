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
		public IBLLicenciatariosIdiomas BL_LicenciatariosIdiomas { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLLicenciatariosIdiomas BL_LicenciatariosIdiomas)
		{
			this.BL_LicenciatariosIdiomas = BL_LicenciatariosIdiomas;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<LicenciatariosIdiomas> GetAllLicenciatariosIdiomas()
		{
			try
			{
				return this.BL_LicenciatariosIdiomas.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public LicenciatariosIdiomas GetOneLicenciatariosIdioma(Int32 ID_LICENCIATARIOS_IDIOMAS)
		{
			try
			{
				return this.BL_LicenciatariosIdiomas.GetOne(ID_LICENCIATARIOS_IDIOMAS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveLicenciatariosIdioma(ref LicenciatariosIdiomas item)
		{
			try
			{
				return this.BL_LicenciatariosIdiomas.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteLicenciatariosIdioma(ref LicenciatariosIdiomas item)
		{
			try
			{
				return this.BL_LicenciatariosIdiomas.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveLicenciatariosIdiomas(ref ObservableCollection<LicenciatariosIdiomas> items)
		{
			try
			{
				return this.BL_LicenciatariosIdiomas.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

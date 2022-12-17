using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.BusinessLogic;
using PromPeru.Entities;

namespace PromPeru
{
	public partial interface IServiceProxyClient
	{

		#region [ Consultas ]

		ObservableCollection<LicenciatariosIdiomas> GetAllLicenciatariosIdiomas();

		LicenciatariosIdiomas GetOneLicenciatariosIdioma(Int32 ID_LICENCIATARIOS_IDIOMAS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveLicenciatariosIdioma(ref LicenciatariosIdiomas item);
		
		bool DeleteLicenciatariosIdioma(ref LicenciatariosIdiomas item);
		
		bool SaveLicenciatariosIdiomas(ref ObservableCollection<LicenciatariosIdiomas> items);
		
		#endregion

	}
}

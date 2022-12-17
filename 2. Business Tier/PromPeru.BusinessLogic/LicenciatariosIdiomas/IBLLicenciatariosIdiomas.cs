using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLLicenciatariosIdiomas
	{
		#region [ Consultas ]

		ObservableCollection<LicenciatariosIdiomas> GetAll();

		LicenciatariosIdiomas GetOne(Int32 ID_LICENCIATARIOS_IDIOMAS);

		#endregion

		#region [ Metodos ]

		bool Save(ref LicenciatariosIdiomas item);

		bool Delete(ref LicenciatariosIdiomas item);

		bool Save(ref ObservableCollection<LicenciatariosIdiomas> items);

		#endregion
	}
}

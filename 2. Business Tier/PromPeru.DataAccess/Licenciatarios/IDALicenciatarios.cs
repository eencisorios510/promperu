using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDALicenciatarios
	{
		#region [ Consultas ]

		ObservableCollection<Licenciatarios> GetAll();

		Licenciatarios GetOne(Int32 ID_LICENCIATARIOS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Licenciatarios item);

		bool Delete(ref Licenciatarios item);

		#endregion
	}
}

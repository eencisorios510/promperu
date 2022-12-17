using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLLicenciatarios
	{
		#region [ Consultas ]

		ObservableCollection<Licenciatarios> GetAll();

		Licenciatarios GetOne(Int32 ID_LICENCIATARIOS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Licenciatarios item);

		bool Delete(ref Licenciatarios item);

		bool Save(ref ObservableCollection<Licenciatarios> items);

		#endregion
	}
}

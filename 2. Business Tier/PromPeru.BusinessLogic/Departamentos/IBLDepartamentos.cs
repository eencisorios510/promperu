using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLDepartamentos
	{
		#region [ Consultas ]

		ObservableCollection<Departamentos> GetAll();

		Departamentos GetOne(Int32 ID_DEPARTAMENTOS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Departamentos item);

		bool Delete(ref Departamentos item);

		bool Save(ref ObservableCollection<Departamentos> items);

		#endregion
	}
}

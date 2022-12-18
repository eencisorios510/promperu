using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLPaises
	{
		#region [ Consultas ]

		ObservableCollection<Paises> GetAll();

		Paises GetOne(Int32 ID_PAISES);

		#endregion

		#region [ Metodos ]

		bool Save(ref Paises item);

		bool Delete(ref Paises item);

		bool Save(ref ObservableCollection<Paises> items);

		#endregion
	}
}

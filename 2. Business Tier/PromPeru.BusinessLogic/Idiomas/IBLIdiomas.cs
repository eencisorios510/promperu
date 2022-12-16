using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLIdiomas
	{
		#region [ Consultas ]

		ObservableCollection<Idiomas> GetAll();

		Idiomas GetOne(Int32 ID_IDIOMAS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Idiomas item);

		bool Delete(ref Idiomas item);

		bool Save(ref ObservableCollection<Idiomas> items);

		#endregion
	}
}

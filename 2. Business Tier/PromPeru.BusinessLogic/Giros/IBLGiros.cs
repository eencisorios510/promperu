using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLGiros
	{
		#region [ Consultas ]

		ObservableCollection<Giros> GetAll();

		Giros GetOne(Int32 ID_GIROS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Giros item);

		bool Delete(ref Giros item);

		bool Save(ref ObservableCollection<Giros> items);

		#endregion
	}
}

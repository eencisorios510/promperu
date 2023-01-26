using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLTipousos
	{
		#region [ Consultas ]

		ObservableCollection<Tipousos> GetAll();

		Tipousos GetOne(Int32 ID_TIPOUSOS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Tipousos item);

		bool Delete(ref Tipousos item);

		bool Save(ref ObservableCollection<Tipousos> items);

		#endregion
	}
}

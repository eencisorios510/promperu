using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLAmbitos
	{
		#region [ Consultas ]

		ObservableCollection<Ambitos> GetAll();

		Ambitos GetOne(Int32 ID_AMBITOS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Ambitos item);

		bool Delete(ref Ambitos item);

		bool Save(ref ObservableCollection<Ambitos> items);

		#endregion
	}
}

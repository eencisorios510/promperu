using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAAmbitos
	{
		#region [ Consultas ]

		ObservableCollection<Ambitos> GetAll();

		Ambitos GetOne(Int32 ID_AMBITOS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Ambitos item);

		bool Delete(ref Ambitos item);

		#endregion
	}
}

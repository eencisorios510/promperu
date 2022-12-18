using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAGiros
	{
		#region [ Consultas ]

		ObservableCollection<Giros> GetAll();

		Giros GetOne(Int32 ID_GIROS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Giros item);

		bool Delete(ref Giros item);

		#endregion
	}
}

using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDATraduccion
	{
		#region [ Consultas ]

		ObservableCollection<Traduccion> GetAll();

		Traduccion GetOne(Int32 ID_TRADUCCION);

		#endregion

		#region [ Metodos ]

		bool Save(ref Traduccion item);

		bool Delete(ref Traduccion item);

		#endregion
	}
}

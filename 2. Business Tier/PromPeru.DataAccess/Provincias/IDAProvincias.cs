using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAProvincias
	{
		#region [ Consultas ]

		ObservableCollection<Provincias> GetAll();

		Provincias GetOne(Int32 ID_PROVINCIAS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Provincias item);

		bool Delete(ref Provincias item);

		#endregion
	}
}

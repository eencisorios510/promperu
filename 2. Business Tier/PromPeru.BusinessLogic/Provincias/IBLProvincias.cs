using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLProvincias
	{
		#region [ Consultas ]

		ObservableCollection<Provincias> GetAll();

		Provincias GetOne(Int32 ID_PROVINCIAS);

		#endregion

		#region [ Metodos ]

		bool Save(ref Provincias item);

		bool Delete(ref Provincias item);

		bool Save(ref ObservableCollection<Provincias> items);

		#endregion
	}
}

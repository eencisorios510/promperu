using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAConfiguracion
	{
		#region [ Consultas ]

		ObservableCollection<Configuracion> GetAll();

		Configuracion GetOne(Int32 ID_CONFIGURACION);

		#endregion

		#region [ Metodos ]

		bool Save(ref Configuracion item);

		bool Delete(ref Configuracion item);

		#endregion
	}
}

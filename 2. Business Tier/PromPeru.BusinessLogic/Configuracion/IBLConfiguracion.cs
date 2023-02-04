using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLConfiguracion
	{
		#region [ Consultas ]

		ObservableCollection<Configuracion> GetAll();

		Configuracion GetOne(Int32 ID_CONFIGURACION);

		#endregion

		#region [ Metodos ]

		bool Save(ref Configuracion item);

		bool Delete(ref Configuracion item);

		bool Save(ref ObservableCollection<Configuracion> items);

		#endregion
	}
}

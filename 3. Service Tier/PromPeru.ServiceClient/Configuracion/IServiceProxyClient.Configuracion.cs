using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.BusinessLogic;
using PromPeru.Entities;

namespace PromPeru
{
	public partial interface IServiceProxyClient
	{

		#region [ Consultas ]

		ObservableCollection<Configuracion> GetAllConfiguracions();

		Configuracion GetOneConfiguracion(Int32 ID_CONFIGURACION);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveConfiguracion(ref Configuracion item);
		
		bool DeleteConfiguracion(ref Configuracion item);
		
		bool SaveConfiguracions(ref ObservableCollection<Configuracion> items);
		
		#endregion

	}
}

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

		ObservableCollection<Traduccion> GetAllTraduccions();

		Traduccion GetOneTraduccion(Int32 ID_TRADUCCION);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveTraduccion(ref Traduccion item);
		
		bool DeleteTraduccion(ref Traduccion item);
		
		bool SaveTraduccions(ref ObservableCollection<Traduccion> items);
		
		#endregion

	}
}

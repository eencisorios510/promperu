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

		ObservableCollection<Tipousos> GetAllTipousos();

		Tipousos GetOneTipouso(Int32 ID_TIPOUSOS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveTipouso(ref Tipousos item);
		
		bool DeleteTipouso(ref Tipousos item);
		
		bool SaveTipousos(ref ObservableCollection<Tipousos> items);
		
		#endregion

	}
}

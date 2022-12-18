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

		ObservableCollection<Giros> GetAllGiros();

		Giros GetOneGiro(Int32 ID_GIROS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveGiro(ref Giros item);
		
		bool DeleteGiro(ref Giros item);
		
		bool SaveGiros(ref ObservableCollection<Giros> items);
		
		#endregion

	}
}

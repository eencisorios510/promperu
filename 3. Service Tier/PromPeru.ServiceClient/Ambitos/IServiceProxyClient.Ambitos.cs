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

		ObservableCollection<Ambitos> GetAllAmbitos();

		Ambitos GetOneAmbito(Int32 ID_AMBITOS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveAmbito(ref Ambitos item);
		
		bool DeleteAmbito(ref Ambitos item);
		
		bool SaveAmbitos(ref ObservableCollection<Ambitos> items);
		
		#endregion

	}
}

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

		ObservableCollection<Paises> GetAllPaiss();

		Paises GetOnePais(Int32 ID_PAISES);
		
		#endregion

		#region [ Metodos ]
		
		bool SavePais(ref Paises item);
		
		bool DeletePais(ref Paises item);
		
		bool SavePaiss(ref ObservableCollection<Paises> items);
		
		#endregion

	}
}

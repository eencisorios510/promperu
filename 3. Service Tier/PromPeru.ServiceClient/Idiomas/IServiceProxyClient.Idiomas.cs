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

		ObservableCollection<Idiomas> GetAllIdiomas();

		Idiomas GetOneIdioma(Int32 ID_IDIOMAS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveIdioma(ref Idiomas item);
		
		bool DeleteIdioma(ref Idiomas item);
		
		bool SaveIdiomas(ref ObservableCollection<Idiomas> items);
		
		#endregion

	}
}

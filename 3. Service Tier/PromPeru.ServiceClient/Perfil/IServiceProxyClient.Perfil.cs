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

		ObservableCollection<Perfil> GetAllPerfils();

		Perfil GetOnePerfil(string TIPO);
		
		#endregion

		#region [ Metodos ]
		
		bool SavePerfil(ref Perfil item);
		
		bool DeletePerfil(ref Perfil item);
		
		bool SavePerfils(ref ObservableCollection<Perfil> items);
		
		#endregion

	}
}

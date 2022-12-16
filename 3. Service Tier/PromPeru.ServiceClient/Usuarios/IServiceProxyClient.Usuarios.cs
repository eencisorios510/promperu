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

		ObservableCollection<Usuarios> GetAllUsuarios();

		Usuarios GetOneUsuario(int ID_USUARIOS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveUsuario(ref Usuarios item);
		
		bool DeleteUsuario(ref Usuarios item);
		
		bool SaveUsuarios(ref ObservableCollection<Usuarios> items);
		
		#endregion

	}
}

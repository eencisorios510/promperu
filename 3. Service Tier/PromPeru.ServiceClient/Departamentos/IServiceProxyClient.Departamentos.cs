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

		ObservableCollection<Departamentos> GetAllDepartamentos();

		Departamentos GetOneDepartamento(Int32 ID_DEPARTAMENTOS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveDepartamento(ref Departamentos item);
		
		bool DeleteDepartamento(ref Departamentos item);
		
		bool SaveDepartamentos(ref ObservableCollection<Departamentos> items);
		
		#endregion

	}
}

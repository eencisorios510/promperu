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

		ObservableCollection<Provincias> GetAllProvincias();

		Provincias GetOneProvincia(Int32 ID_PROVINCIAS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveProvincia(ref Provincias item);
		
		bool DeleteProvincia(ref Provincias item);
		
		bool SaveProvincias(ref ObservableCollection<Provincias> items);
		
		#endregion

	}
}

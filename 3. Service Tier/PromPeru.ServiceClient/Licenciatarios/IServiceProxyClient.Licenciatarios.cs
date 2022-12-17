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

		ObservableCollection<Licenciatarios> GetAllLicenciatarios();

		Licenciatarios GetOneLicenciatario(Int32 ID_LICENCIATARIOS);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveLicenciatario(ref Licenciatarios item);
		
		bool DeleteLicenciatario(ref Licenciatarios item);
		
		bool SaveLicenciatarios(ref ObservableCollection<Licenciatarios> items);
		
		#endregion

	}
}

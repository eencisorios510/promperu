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

		ObservableCollection<Submenu> GetAllSubmenus();

		Submenu GetOneSubmenu(decimal CODMENU);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveSubmenu(ref Submenu item);
		
		bool DeleteSubmenu(ref Submenu item);
		
		bool SaveSubmenus(ref ObservableCollection<Submenu> items);
		
		#endregion

	}
}

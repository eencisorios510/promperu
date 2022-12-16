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

		ObservableCollection<Menu> GetAllMenus();

		Menu GetOneMenu(decimal CODMENU);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveMenu(ref Menu item);
		
		bool DeleteMenu(ref Menu item);
		
		bool SaveMenus(ref ObservableCollection<Menu> items);
		
		#endregion

	}
}

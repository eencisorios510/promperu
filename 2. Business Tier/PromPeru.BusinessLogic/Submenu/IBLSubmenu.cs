using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLSubmenu
	{
		#region [ Consultas ]

		ObservableCollection<Submenu> GetAll();

		Submenu GetOne(decimal CODMENU);

		#endregion

		#region [ Metodos ]

		bool Save(ref Submenu item);

		bool Delete(ref Submenu item);

		bool Save(ref ObservableCollection<Submenu> items);

		#endregion
	}
}

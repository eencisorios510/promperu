using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLMenu
	{
		#region [ Consultas ]

		ObservableCollection<Menu> GetAll();

		Menu GetOne(decimal CODMENU);

		#endregion

		#region [ Metodos ]

		bool Save(ref Menu item);

		bool Delete(ref Menu item);

		bool Save(ref ObservableCollection<Menu> items);

		#endregion
	}
}

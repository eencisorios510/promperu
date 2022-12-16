using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLMenu
	{
        #region [ Consultas ]
        ObservableCollection<Menu> GetAllMenu();
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

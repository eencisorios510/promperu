using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAMenu
	{
        #region [ Consultas ]
        ObservableCollection<Menu> GetAllMenu();
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDASubmenu
	{
        #region [ Consultas ]
        bool ValidateAuthorizUser(Submenu submenu);
        ObservableCollection<Submenu> GetAllSubMenu(String TIPO);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

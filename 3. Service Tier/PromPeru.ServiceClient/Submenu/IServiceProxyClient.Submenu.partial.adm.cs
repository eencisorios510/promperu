using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Unity;
using PromPeru.BusinessLogic;
using PromPeru.Entities;

namespace PromPeru
{
	public partial interface IServiceProxyClient
	{

        #region [ Consultas ]
        bool ValidateAuthorizUser(Submenu submenu);
        ObservableCollection<Submenu> GetAllSubMenu(String TIPO);
        #endregion

        #region [ Metodos ]

        #endregion

    }
}

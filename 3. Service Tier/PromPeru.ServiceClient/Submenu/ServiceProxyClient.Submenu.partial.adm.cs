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
	public partial class ServiceProxyClient
	{

        #region [ Consultas ]
        public bool ValidateAuthorizUser(Submenu submenu)
        {
            try
            {
                return this.BL_Submenu.ValidateAuthorizUser(submenu);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Submenu> GetAllSubMenu(String TIPO)
        {
            try
            {
                return this.BL_Submenu.GetAllSubMenu(TIPO);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

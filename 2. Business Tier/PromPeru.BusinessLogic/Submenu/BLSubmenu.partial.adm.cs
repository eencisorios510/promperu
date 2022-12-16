using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLSubmenu
	{
        #region [ Consultas ]
        public bool ValidateAuthorizUser(Submenu submenu)
        {
            try
            {
                return this.Repository.ValidateAuthorizUser(submenu);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Submenu> GetAllSubMenu(String TIPO)
        {
            try
            {
                return this.Repository.GetAllSubMenu(TIPO);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

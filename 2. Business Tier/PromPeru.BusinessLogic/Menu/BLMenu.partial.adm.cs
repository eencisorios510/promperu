using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLMenu
	{
        #region [ Consultas ]
        public ObservableCollection<Menu> GetAllMenu()
        {
            try
            {
                return this.Repository.GetAllMenu();
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

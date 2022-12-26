using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLLicenciatarios
	{
        #region [ Consultas ]
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_Lnd(Licenciatarios item)
        {
            try
            {
                return this.Repository.GetListLicenciatarios_Lnd(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_TePuedeInteresar_Lnd(Licenciatarios item)
        {
            try
            {
                return this.Repository.GetListLicenciatarios_TePuedeInteresar_Lnd(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

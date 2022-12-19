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
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_Adm(ref Licenciatarios item)
        {
            try
            {
                return this.Repository.GetListLicenciatarios_Adm(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm(Licenciatarios item)
        {
            try
            {
                return this.Repository.GetListLicenciatariosAll_Adm(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

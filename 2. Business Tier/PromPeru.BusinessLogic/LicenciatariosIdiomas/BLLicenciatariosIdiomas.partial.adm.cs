using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLLicenciatariosIdiomas
	{
        #region [ Consultas ]
        public ObservableCollection<LicenciatariosIdiomas> GetLicenciatarioIdiomaByIdLicenciatario(int ID_LICENCIATARIOS)
        {
            try
            {
                return this.Repository.GetLicenciatarioIdiomaByIdLicenciatario(ID_LICENCIATARIOS);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLTraduccion
	{
        #region [ Consultas ]
        public ObservableCollection<Traduccion> GetListTraduccion_Adm(ref Traduccion item)
        {
            try
            {
                return this.Repository.GetListTraduccion_Adm(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

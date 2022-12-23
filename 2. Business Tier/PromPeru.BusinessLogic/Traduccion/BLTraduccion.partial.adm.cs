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
        public Traduccion GetOnePorIdioma(Int32 ID_IDIOMAS)
        {
            try
            {
                return this.Repository.GetOnePorIdioma(ID_IDIOMAS);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

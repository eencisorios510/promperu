using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLBannerPrincipal
	{
		#region [ Consultas ]
		public ObservableCollection<BannerPrincipal> GetListBannerPrincipal_Adm(ref BannerPrincipal item)
		{
			try
			{
				return this.Repository.GetListBannerPrincipal_Adm(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}
        public BannerPrincipal GetOneBannerPrincipalPorIdioma(int ID_IDIOMAS)
        {
            try
            {
                return this.Repository.GetOneBannerPrincipalPorIdioma(ID_IDIOMAS);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

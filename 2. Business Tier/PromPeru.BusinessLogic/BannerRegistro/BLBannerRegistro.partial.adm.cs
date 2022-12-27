using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLBannerRegistro
	{
		#region [ Consultas ]
		public ObservableCollection<BannerRegistro> GetListBannerRegistro_Adm(ref BannerRegistro item)
		{
			try
			{
				return this.Repository.GetListBannerRegistro_Adm(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}
        public BannerRegistro GetOneBannerRegistroPorIdioma(int ID_IDIOMAS)
        {
            try
            {
                return this.Repository.GetOneBannerRegistroPorIdioma(ID_IDIOMAS);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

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
		public ObservableCollection<BannerRegistro> GetListBannerRegistro_Adm(ref BannerRegistro item)
		{
			try
			{
				return this.BL_BannerRegistro.GetListBannerRegistro_Adm(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}
        public BannerRegistro GetOneBannerRegistroPorIdioma(int ID_IDIOMAS)
        {
            try
            {
                return this.BL_BannerRegistro.GetOneBannerRegistroPorIdioma(ID_IDIOMAS);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

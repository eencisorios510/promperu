using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLBannerPrincipal
	{
		#region [ Consultas ]
		ObservableCollection<BannerPrincipal> GetListBannerPrincipal_Adm(ref BannerPrincipal item);
        BannerPrincipal GetOneBannerPrincipalPorIdioma(int ID_IDIOMAS);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

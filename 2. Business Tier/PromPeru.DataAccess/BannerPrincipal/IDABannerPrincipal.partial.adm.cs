using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDABannerPrincipal
	{
		#region [ Consultas ]
		ObservableCollection<BannerPrincipal> GetListBannerPrincipal_Adm(ref BannerPrincipal item);
        BannerPrincipal GetOneBannerPrincipalPorIdioma(int ID_IDIOMAS);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

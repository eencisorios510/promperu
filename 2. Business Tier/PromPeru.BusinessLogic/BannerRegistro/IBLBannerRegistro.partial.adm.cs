using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLBannerRegistro
	{
		#region [ Consultas ]
		ObservableCollection<BannerRegistro> GetListBannerRegistro_Adm(ref BannerRegistro item);
        BannerRegistro GetOneBannerRegistroPorIdioma(int ID_IDIOMAS);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

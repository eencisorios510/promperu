using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDABannerRegistro
	{
		#region [ Consultas ]
		ObservableCollection<BannerRegistro> GetListBannerRegistro_Adm(ref BannerRegistro item);
        BannerRegistro GetOneBannerRegistroPorIdioma(int ID_IDIOMAS);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

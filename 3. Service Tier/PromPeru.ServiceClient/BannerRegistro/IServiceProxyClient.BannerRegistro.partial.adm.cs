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
	public partial interface IServiceProxyClient
	{

		#region [ Consultas ]
		ObservableCollection<BannerRegistro> GetListBannerRegistro_Adm(ref BannerRegistro item);
        BannerRegistro GetOneBannerRegistroPorIdioma(int ID_IDIOMAS);
        #endregion

        #region [ Metodos ]

        #endregion

    }
}

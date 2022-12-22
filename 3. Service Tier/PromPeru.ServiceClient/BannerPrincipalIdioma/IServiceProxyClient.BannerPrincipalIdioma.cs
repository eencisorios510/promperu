using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.BusinessLogic;
using PromPeru.Entities;

namespace PromPeru
{
	public partial interface IServiceProxyClient
	{

		#region [ Consultas ]

		ObservableCollection<BannerPrincipalIdioma> GetAllBannerPrincipalIdiomas();

		BannerPrincipalIdioma GetOneBannerPrincipalIdioma(Int32 BANNER_PRINCIPAL_IDIOMA);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveBannerPrincipalIdioma(ref BannerPrincipalIdioma item);
		
		bool DeleteBannerPrincipalIdioma(ref BannerPrincipalIdioma item);
		
		bool SaveBannerPrincipalIdiomas(ref ObservableCollection<BannerPrincipalIdioma> items);
		
		#endregion

	}
}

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

		ObservableCollection<BannerPrincipal> GetAllBannerPrincipals();

		BannerPrincipal GetOneBannerPrincipal(Int32 ID_BANNER_PRINCIPAL);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveBannerPrincipal(ref BannerPrincipal item);
		
		bool DeleteBannerPrincipal(ref BannerPrincipal item);
		
		bool SaveBannerPrincipals(ref ObservableCollection<BannerPrincipal> items);
		
		#endregion

	}
}

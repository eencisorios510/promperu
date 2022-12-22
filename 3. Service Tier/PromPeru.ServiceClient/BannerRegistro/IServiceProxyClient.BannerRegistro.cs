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

		ObservableCollection<BannerRegistro> GetAllBannerRegistros();

		BannerRegistro GetOneBannerRegistro(Int32 ID_BANNER_REGISTRO);
		
		#endregion

		#region [ Metodos ]
		
		bool SaveBannerRegistro(ref BannerRegistro item);
		
		bool DeleteBannerRegistro(ref BannerRegistro item);
		
		bool SaveBannerRegistros(ref ObservableCollection<BannerRegistro> items);
		
		#endregion

	}
}

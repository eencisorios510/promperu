using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Unity;

using PromPeru.BusinessLogic;
using PromPeru.Entities;

namespace PromPeru
{
	public partial class ServiceProxyClient : IServiceProxyClient
	{

		#region [ Propiedades ]

		[Dependency]
		public IBLBannerPrincipalIdioma BL_BannerPrincipalIdioma { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLBannerPrincipalIdioma BL_BannerPrincipalIdioma)
		{
			this.BL_BannerPrincipalIdioma = BL_BannerPrincipalIdioma;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<BannerPrincipalIdioma> GetAllBannerPrincipalIdiomas()
		{
			try
			{
				return this.BL_BannerPrincipalIdioma.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public BannerPrincipalIdioma GetOneBannerPrincipalIdioma(Int32 BANNER_PRINCIPAL_IDIOMA)
		{
			try
			{
				return this.BL_BannerPrincipalIdioma.GetOne(BANNER_PRINCIPAL_IDIOMA);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveBannerPrincipalIdioma(ref BannerPrincipalIdioma item)
		{
			try
			{
				return this.BL_BannerPrincipalIdioma.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteBannerPrincipalIdioma(ref BannerPrincipalIdioma item)
		{
			try
			{
				return this.BL_BannerPrincipalIdioma.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveBannerPrincipalIdiomas(ref ObservableCollection<BannerPrincipalIdioma> items)
		{
			try
			{
				return this.BL_BannerPrincipalIdioma.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

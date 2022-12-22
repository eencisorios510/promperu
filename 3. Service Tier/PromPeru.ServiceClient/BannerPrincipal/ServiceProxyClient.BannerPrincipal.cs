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
		public IBLBannerPrincipal BL_BannerPrincipal { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLBannerPrincipal BL_BannerPrincipal)
		{
			this.BL_BannerPrincipal = BL_BannerPrincipal;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<BannerPrincipal> GetAllBannerPrincipals()
		{
			try
			{
				return this.BL_BannerPrincipal.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public BannerPrincipal GetOneBannerPrincipal(Int32 ID_BANNER_PRINCIPAL)
		{
			try
			{
				return this.BL_BannerPrincipal.GetOne(ID_BANNER_PRINCIPAL);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveBannerPrincipal(ref BannerPrincipal item)
		{
			try
			{
				return this.BL_BannerPrincipal.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteBannerPrincipal(ref BannerPrincipal item)
		{
			try
			{
				return this.BL_BannerPrincipal.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveBannerPrincipals(ref ObservableCollection<BannerPrincipal> items)
		{
			try
			{
				return this.BL_BannerPrincipal.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

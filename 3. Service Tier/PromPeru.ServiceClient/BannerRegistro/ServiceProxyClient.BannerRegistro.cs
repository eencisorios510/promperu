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
		public IBLBannerRegistro BL_BannerRegistro { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLBannerRegistro BL_BannerRegistro)
		{
			this.BL_BannerRegistro = BL_BannerRegistro;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<BannerRegistro> GetAllBannerRegistros()
		{
			try
			{
				return this.BL_BannerRegistro.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public BannerRegistro GetOneBannerRegistro(Int32 ID_BANNER_REGISTRO)
		{
			try
			{
				return this.BL_BannerRegistro.GetOne(ID_BANNER_REGISTRO);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveBannerRegistro(ref BannerRegistro item)
		{
			try
			{
				return this.BL_BannerRegistro.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteBannerRegistro(ref BannerRegistro item)
		{
			try
			{
				return this.BL_BannerRegistro.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveBannerRegistros(ref ObservableCollection<BannerRegistro> items)
		{
			try
			{
				return this.BL_BannerRegistro.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

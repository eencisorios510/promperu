using System;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Unity;
using PromPeru.Entities;
using PromPeru.DataAccess;

namespace PromPeru.BusinessLogic
{
	public partial class BLBannerPrincipal : IBLBannerPrincipal
	{
		#region [ Propiedades ]

		public IUnityContainer ContainerService { get; set; }

		[Dependency]
		public IDABannerPrincipal Repository { get; set; }

		#endregion

		#region [ Constructores ]

		public BLBannerPrincipal(IDABannerPrincipal x_container)
		{
			Repository = x_container;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<BannerPrincipal> GetAll()
		{
			try
			{
				return this.Repository.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public BannerPrincipal GetOne(Int32 ID_BANNER_PRINCIPAL)
		{
			try
			{
				return this.Repository.GetOne(ID_BANNER_PRINCIPAL);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion

		#region [ Metodos ]

		public bool Save(ref BannerPrincipal item)
		{
			try
			{
				return this.Repository.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool Delete(ref BannerPrincipal item)
		{
			try
			{
				return this.Repository.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool Save(ref ObservableCollection<BannerPrincipal> items)
		{
			try
			{
				for (int i = 0; i < items.Count; ++i)
				{
					var item = items.ElementAt(i);
					this.Repository.Save(ref item);
				}
				return true;
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

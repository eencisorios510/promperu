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
	public partial class BLLicenciatarios : IBLLicenciatarios
	{
		#region [ Propiedades ]

		public IUnityContainer ContainerService { get; set; }

		[Dependency]
		public IDALicenciatarios Repository { get; set; }

		#endregion

		#region [ Constructores ]

		public BLLicenciatarios(IDALicenciatarios x_container)
		{
			Repository = x_container;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Licenciatarios> GetAll()
		{
			try
			{
				return this.Repository.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Licenciatarios GetOne(Int32 ID_LICENCIATARIOS)
		{
			try
			{
				return this.Repository.GetOne(ID_LICENCIATARIOS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion

		#region [ Metodos ]

		public bool Save(ref Licenciatarios item)
		{
			try
			{
				return this.Repository.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool Delete(ref Licenciatarios item)
		{
			try
			{
				return this.Repository.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool Save(ref ObservableCollection<Licenciatarios> items)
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

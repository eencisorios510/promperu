using System;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Practices.EnterpriseLibrary.Data;
using PromPeru.Entities;
using Unity;

namespace PromPeru.DataAccess
{
	public partial class DABannerPrincipal : IDABannerPrincipal
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<BannerPrincipal> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DABannerPrincipal(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<BannerPrincipal>();
			var item = new BannerPrincipal();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<BannerPrincipal> GetAll()
		{
			try
			{
				var items = new ObservableCollection<BannerPrincipal>();
				Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new BannerPrincipal();
						Loader.LoadEntity(reader, item);
						item.Instance = InstanceEntity.Unchanged;
						items.Add(item);
					}
				}
				return items;
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public BannerPrincipal GetOne(Int32 ID_BANNER_PRINCIPAL)
		{
			try
			{
				var item = new BannerPrincipal();
				Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_SELECT_ONE");
				Instance.DAAgregarParametro("@ID_BANNER_PRINCIPAL", ID_BANNER_PRINCIPAL, SqlDbType.Int, 4, ParameterDirection.Input);
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					if (reader.Read())
					{
						Loader.LoadEntity(reader, item);
						item.Instance = InstanceEntity.Unchanged;
					}
					else
					{ return null; }
				}
				return item;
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
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_INSERT");
							Instance.DAAgregarParametro("@ID_BANNER_PRINCIPAL", item.ID_BANNER_PRINCIPAL, SqlDbType.Int, 4, ParameterDirection.Output);
							break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_UPDATE");
							Instance.DAAgregarParametro("@ID_BANNER_PRINCIPAL", item.ID_BANNER_PRINCIPAL, SqlDbType.Int, 4, ParameterDirection.Input);
							break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
                        Instance.DAAgregarParametro("@ID_IDIOMAS", item.ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
                        Instance.DAAgregarParametro("@DESCRIPCION", item.DESCRIPCION, SqlDbType.NVarChar, 1000, ParameterDirection.Input,true);
                        Instance.DAAgregarParametro("@ARCHIVO", item.ARCHIVO, SqlDbType.NVarChar, 400, ParameterDirection.Input);
						Instance.DAAgregarParametro("@HABILITADO", item.HABILITADO, SqlDbType.NVarChar, 2, ParameterDirection.Input);
						Instance.DAAgregarParametro("@USUARIO", item.USRMOD, SqlDbType.NVarChar, 20, ParameterDirection.Input);
					
		
					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@ID_BANNER_PRINCIPAL"].Value != null)
						{
							item.ID_BANNER_PRINCIPAL = Int32.Parse(Instance.DASqlCommand.Parameters["@ID_BANNER_PRINCIPAL"].Value.ToString());
						}
						return true;
					}
					else
					{ return false; }
				}
				else
				{ return false; }
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool Delete(ref BannerPrincipal item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_DELETE");
					Instance.DAAgregarParametro("@ID_BANNER_PRINCIPAL", item.ID_BANNER_PRINCIPAL, SqlDbType.Int, 4, ParameterDirection.Input);
					if (Instance.DAExecuteNonQuery() > 0)
					{ return true; }
					return false;
				}
				else
				{ return false; }
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

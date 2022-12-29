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
	public partial class DABannerRegistro : IDABannerRegistro
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<BannerRegistro> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DABannerRegistro(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<BannerRegistro>();
			var item = new BannerRegistro();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<BannerRegistro> GetAll()
		{
			try
			{
				var items = new ObservableCollection<BannerRegistro>();
				Instance.DAAsignarProcedure("PROMPERU_BANNER_REGISTRO_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new BannerRegistro();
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

		public BannerRegistro GetOne(Int32 ID_BANNER_REGISTRO)
		{
			try
			{
				var item = new BannerRegistro();
				Instance.DAAsignarProcedure("PROMPERU_BANNER_REGISTRO_SELECT_ONE");
				Instance.DAAgregarParametro("@ID_BANNER_REGISTRO", ID_BANNER_REGISTRO, SqlDbType.Int, 4, ParameterDirection.Input);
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

		public bool Save(ref BannerRegistro item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_BANNER_REGISTRO_INSERT");
							Instance.DAAgregarParametro("@ID_BANNER_REGISTRO", item.ID_BANNER_REGISTRO, SqlDbType.Int, 4, ParameterDirection.Output);
							break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_BANNER_REGISTRO_UPDATE");
							Instance.DAAgregarParametro("@ID_BANNER_REGISTRO", item.ID_BANNER_REGISTRO, SqlDbType.Int, 4, ParameterDirection.Input);
							break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@ID_IDIOMAS", item.ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@DESCRIPCION", item.DESCRIPCION, SqlDbType.NVarChar, 1000, ParameterDirection.Input,true);
						Instance.DAAgregarParametro("@ARCHIVO", item.ARCHIVO, SqlDbType.NVarChar, 400, ParameterDirection.Input);
						Instance.DAAgregarParametro("@USUARIO", item.USUARIO, SqlDbType.NVarChar, 20, ParameterDirection.Input);
						Instance.DAAgregarParametro("@HABILITADO", item.HABILITADO, SqlDbType.NVarChar, 2, ParameterDirection.Input);

					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@ID_BANNER_REGISTRO"].Value != null)
						{
							item.ID_BANNER_REGISTRO = Int32.Parse(Instance.DASqlCommand.Parameters["@ID_BANNER_REGISTRO"].Value.ToString());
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

		public bool Delete(ref BannerRegistro item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_BANNER_REGISTRO_DELETE");
					Instance.DAAgregarParametro("@ID_BANNER_REGISTRO", item.ID_BANNER_REGISTRO, SqlDbType.Int, 4, ParameterDirection.Input);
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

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
	public partial class DALicenciatariosIdiomas : IDALicenciatariosIdiomas
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<LicenciatariosIdiomas> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DALicenciatariosIdiomas(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<LicenciatariosIdiomas>();
			var item = new LicenciatariosIdiomas();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<LicenciatariosIdiomas> GetAll()
		{
			try
			{
				var items = new ObservableCollection<LicenciatariosIdiomas>();
				Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_IDIOMAS_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new LicenciatariosIdiomas();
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

		public LicenciatariosIdiomas GetOne(Int32 ID_LICENCIATARIOS_IDIOMAS)
		{
			try
			{
				var item = new LicenciatariosIdiomas();
				Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_IDIOMAS_SELECT_ONE");
				Instance.DAAgregarParametro("@ID_LICENCIATARIOS_IDIOMAS", ID_LICENCIATARIOS_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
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

		public bool Save(ref LicenciatariosIdiomas item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_IDIOMAS_INSERT");
                            Instance.DAAgregarParametro("@ID_LICENCIATARIOS_IDIOMAS", item.ID_LICENCIATARIOS_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Output);
                            break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_IDIOMAS_UPDATE");
                            Instance.DAAgregarParametro("@ID_LICENCIATARIOS_IDIOMAS", item.ID_LICENCIATARIOS_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
                            break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@ID_LICENCIATARIOS", item.ID_LICENCIATARIOS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_IDIOMAS", item.ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@DESCRIPCION", item.DESCRIPCION, SqlDbType.NVarChar, 1000, ParameterDirection.Input,true);

					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@ID_LICENCIATARIOS_IDIOMAS"].Value != null)
						{
							item.ID_LICENCIATARIOS_IDIOMAS = Int32.Parse(Instance.DASqlCommand.Parameters["@ID_LICENCIATARIOS_IDIOMAS"].Value.ToString());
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

		public bool Delete(ref LicenciatariosIdiomas item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_IDIOMAS_DELETE");
					Instance.DAAgregarParametro("@ID_LICENCIATARIOS_IDIOMAS", item.ID_LICENCIATARIOS_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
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

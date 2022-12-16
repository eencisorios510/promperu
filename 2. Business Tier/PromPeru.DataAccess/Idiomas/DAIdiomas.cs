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
	public partial class DAIdiomas : IDAIdiomas
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<Idiomas> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DAIdiomas(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<Idiomas>();
			var item = new Idiomas();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<Idiomas> GetAll()
		{
			try
			{
				var items = new ObservableCollection<Idiomas>();
				Instance.DAAsignarProcedure("PROMPERU_IDIOMAS_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new Idiomas();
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

		public Idiomas GetOne(Int32 ID_IDIOMAS)
		{
			try
			{
				var item = new Idiomas();
				Instance.DAAsignarProcedure("PROMPERU_IDIOMAS_SELECT_ONE");
				Instance.DAAgregarParametro("@ID_IDIOMAS", ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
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

		public bool Save(ref Idiomas item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_IDIOMAS_INSERT");
                            Instance.DAAgregarParametro("@ID_IDIOMAS", item.ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Output);

                            break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_IDIOMAS_UPDATE");
                            Instance.DAAgregarParametro("@ID_IDIOMAS", item.ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
                            break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
              
                        Instance.DAAgregarParametro("@DESCRIPCION_LARGO", item.DESCRIPCION_LARGO, SqlDbType.NVarChar, 400, ParameterDirection.Input);
                        Instance.DAAgregarParametro("@DESCRIPCION_CORTO", item.DESCRIPCION_CORTO, SqlDbType.NVarChar, 400, ParameterDirection.Input);
                        Instance.DAAgregarParametro("@USUARIO", item.USUARIO, SqlDbType.NVarChar, 40, ParameterDirection.Input);
                    }

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@ID_IDIOMAS"].Value != null)
						{
							item.ID_IDIOMAS = Int32.Parse(Instance.DASqlCommand.Parameters["@ID_IDIOMAS"].Value.ToString());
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

		public bool Delete(ref Idiomas item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_IDIOMAS_DELETE");
					Instance.DAAgregarParametro("@ID_IDIOMAS", item.ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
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

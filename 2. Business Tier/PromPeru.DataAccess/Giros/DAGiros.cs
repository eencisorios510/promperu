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
	public partial class DAGiros : IDAGiros
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<Giros> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DAGiros(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<Giros>();
			var item = new Giros();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<Giros> GetAll()
		{
			try
			{
				var items = new ObservableCollection<Giros>();
				Instance.DAAsignarProcedure("PROMPERU_GIROS_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new Giros();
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

		public Giros GetOne(Int32 ID_GIROS)
		{
			try
			{
				var item = new Giros();
				Instance.DAAsignarProcedure("PROMPERU_GIROS_SELECT_ONE");
				Instance.DAAgregarParametro("@ID_GIROS", ID_GIROS, SqlDbType.Int, 4, ParameterDirection.Input);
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

		public bool Save(ref Giros item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_GIROS_INSERT");
							break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_GIROS_UPDATE");
							break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@DESCRIPCION_LARGO", item.DESCRIPCION_LARGO, SqlDbType.NVarChar, 400, ParameterDirection.Input);
						Instance.DAAgregarParametro("@DESCRIPCION_CORTO", item.DESCRIPCION_CORTO, SqlDbType.NVarChar, 400, ParameterDirection.Input);
						Instance.DAAgregarParametro("@USRMOD", item.USRMOD, SqlDbType.NVarChar, 40, ParameterDirection.Input);
						Instance.DAAgregarParametro("@FECHAMOD", item.FECHAMOD, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@HORAMOD", item.HORAMOD, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@FECREGISTRO", item.FECREGISTRO, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@HORAREGISTRO", item.HORAREGISTRO, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@USRREGISTRO", item.USRREGISTRO, SqlDbType.NVarChar, 40, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_GIROS", item.ID_GIROS, SqlDbType.Int, 4, ParameterDirection.Output);
					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@ID_GIROS"].Value != null)
						{
							item.ID_GIROS = Int32.Parse(Instance.DASqlCommand.Parameters["@ID_GIROS"].Value.ToString());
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

		public bool Delete(ref Giros item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_GIROS_DELETE");
					Instance.DAAgregarParametro("@ID_GIROS", item.ID_GIROS, SqlDbType.Int, 4, ParameterDirection.Input);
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

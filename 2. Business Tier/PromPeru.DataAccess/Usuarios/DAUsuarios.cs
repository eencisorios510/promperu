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
	public partial class DAUsuarios : IDAUsuarios
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<Usuarios> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DAUsuarios(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<Usuarios>();
			var item = new Usuarios();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<Usuarios> GetAll()
		{
			try
			{
				var items = new ObservableCollection<Usuarios>();
				Instance.DAAsignarProcedure("PROMPERU_USUARIOS_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new Usuarios();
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

		public Usuarios GetOne(Int32 ID_USUARIOS)
		{
			try
			{
				var item = new Usuarios();
				Instance.DAAsignarProcedure("PROMPERU_USUARIOS_SELECT_ONE");
				Instance.DAAgregarParametro("@ID_USUARIOS", ID_USUARIOS, SqlDbType.Int, 4, ParameterDirection.Input);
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

		public bool Save(ref Usuarios item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_USUARIOS_INSERT");
							Instance.DAAgregarParametro("@ID_USUARIOS", item.ID_USUARIOS, SqlDbType.Int, 4, ParameterDirection.Output);

                            break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_USUARIOS_UPDATE");
							Instance.DAAgregarParametro("@ID_USUARIOS", item.ID_USUARIOS, SqlDbType.Int, 4, ParameterDirection.Input);

                            break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@EMAIL", item.EMAIL, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@CLAVE", item.CLAVE, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@TIPO", item.TIPO, SqlDbType.NVarChar, 16, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@NOMBRES", item.NOMBRES, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@APELLIDOS", item.APELLIDOS, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@ACTIVO", item.ACTIVO, SqlDbType.NVarChar, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@FECHAVENCE", item.FECHAVENCE, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@USUARIO", item.USUARIO, SqlDbType.NVarChar, 40, ParameterDirection.Input);
					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@ID_USUARIOS"].Value != null)
						{
							item.ID_USUARIOS = Int32.Parse(Instance.DASqlCommand.Parameters["@ID_USUARIOS"].Value.ToString());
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

		public bool Delete(ref Usuarios item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_USUARIOS_DELETE");
					Instance.DAAgregarParametro("@ID_USUARIOS", item.ID_USUARIOS, SqlDbType.Int, 4, ParameterDirection.Input);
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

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
	public partial class DALicenciatarios : IDALicenciatarios
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<Licenciatarios> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DALicenciatarios(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<Licenciatarios>();
			var item = new Licenciatarios();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<Licenciatarios> GetAll()
		{
			try
			{
				var items = new ObservableCollection<Licenciatarios>();
				Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new Licenciatarios();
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

		public Licenciatarios GetOne(Int32 ID_LICENCIATARIOS)
		{
			try
			{
				var item = new Licenciatarios();
				Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_SELECT_ONE");
				Instance.DAAgregarParametro("@ID_LICENCIATARIOS", ID_LICENCIATARIOS, SqlDbType.Int, 4, ParameterDirection.Input);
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

		public bool Save(ref Licenciatarios item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_INSERT");
                            Instance.DAAgregarParametro("@ID_LICENCIATARIOS", item.ID_LICENCIATARIOS, SqlDbType.Int, 4, ParameterDirection.Output);
                            Instance.DAAgregarParametro("@FLG_ART11", item.FLG_ART11, SqlDbType.Bit, 4, ParameterDirection.Input);
                            break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_UPDATE");
                            Instance.DAAgregarParametro("@ID_LICENCIATARIOS", item.ID_LICENCIATARIOS, SqlDbType.Int, 4, ParameterDirection.Input);
                            break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@ID_GIROS", item.ID_GIROS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_TIPOUSOS", item.ID_TIPOUSOS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_AMBITOS", item.ID_AMBITOS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_CADUCADAS", item.ID_CADUCADAS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_PAISES", item.ID_PAISES, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_DEPARTAMENTOS", item.ID_DEPARTAMENTOS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_PROVINCIAS", item.ID_PROVINCIAS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@NRO_LICENCIA", item.NRO_LICENCIA, SqlDbType.NVarChar, 20, ParameterDirection.Input);
						Instance.DAAgregarParametro("@NOMBRE_LICENCIATARIO", item.NOMBRE_LICENCIATARIO, SqlDbType.NVarChar, 1000, ParameterDirection.Input,true);
						Instance.DAAgregarParametro("@NRO_DOCUMENTO", item.NRO_DOCUMENTO, SqlDbType.NVarChar, 40, ParameterDirection.Input);
						Instance.DAAgregarParametro("@MARCA_SOLICITADA", item.MARCA_SOLICITADA, SqlDbType.NVarChar, 1000, ParameterDirection.Input);
						Instance.DAAgregarParametro("@APLICAR_EN", item.APLICAR_EN, SqlDbType.NVarChar, 1000, ParameterDirection.Input,true);
						Instance.DAAgregarParametro("@VIGENCIA", item.VIGENCIA_EDIT_BD, SqlDbType.NVarChar, 8, ParameterDirection.Input);
						Instance.DAAgregarParametro("@LICENCIA", item.LICENCIA, SqlDbType.NVarChar, 1000, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ANIO", item.ANIO, SqlDbType.NVarChar, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@NRO_COMITE", item.NRO_COMITE, SqlDbType.NVarChar, 20, ParameterDirection.Input);
						Instance.DAAgregarParametro("@RENOVACION", item.RENOVACION, SqlDbType.Bit, 1, ParameterDirection.Input);
						Instance.DAAgregarParametro("@DOMICILIO", item.DOMICILIO, SqlDbType.NVarChar, 1000, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@CODIGO_POSTAL1", item.CODIGO_POSTAL1, SqlDbType.NVarChar, 10, ParameterDirection.Input);
						Instance.DAAgregarParametro("@NRO_TELEFONO1", item.NRO_TELEFONO1, SqlDbType.NVarChar, 20, ParameterDirection.Input);
						Instance.DAAgregarParametro("@CODIGO_POSTAL2", item.CODIGO_POSTAL2, SqlDbType.NVarChar, 10, ParameterDirection.Input);
						Instance.DAAgregarParametro("@NRO_TELEFONO2", item.NRO_TELEFONO2, SqlDbType.NVarChar, 20, ParameterDirection.Input);
						Instance.DAAgregarParametro("@EMAIL", item.EMAIL, SqlDbType.NVarChar, 100, ParameterDirection.Input,true);
						Instance.DAAgregarParametro("@PAGINA_WEB", item.PAGINA_WEB, SqlDbType.NVarChar, 200, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@RS_FACEBOOK", item.RS_FACEBOOK, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@RS_TWITTER", item.RS_TWITTER, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@RS_INSTAGRAM", item.RS_INSTAGRAM, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@RS_YOUTUBE", item.RS_YOUTUBE, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@RS_LINKEDIN", item.RS_LINKEDIN, SqlDbType.NVarChar, 100, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@USUARIO", item.USUARIO, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                        Instance.DAAgregarParametro("@ARCHIVO_LOGO", item.ARCHIVO_LOGO, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                        

                    }

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@ID_LICENCIATARIOS"].Value != null)
						{
							item.ID_LICENCIATARIOS = Int32.Parse(Instance.DASqlCommand.Parameters["@ID_LICENCIATARIOS"].Value.ToString());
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

		public bool Delete(ref Licenciatarios item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_DELETE");
					Instance.DAAgregarParametro("@ID_LICENCIATARIOS", item.ID_LICENCIATARIOS, SqlDbType.Int, 4, ParameterDirection.Input);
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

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
	public partial class DATraduccion : IDATraduccion
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<Traduccion> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DATraduccion(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<Traduccion>();
			var item = new Traduccion();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<Traduccion> GetAll()
		{
			try
			{
				var items = new ObservableCollection<Traduccion>();
				Instance.DAAsignarProcedure("PROMPERU_TRADUCCION_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new Traduccion();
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

		public Traduccion GetOne(Int32 ID_TRADUCCION)
		{
			try
			{
				var item = new Traduccion();
				Instance.DAAsignarProcedure("PROMPERU_TRADUCCION_SELECT_ONE");
				Instance.DAAgregarParametro("@ID_TRADUCCION", ID_TRADUCCION, SqlDbType.Int, 4, ParameterDirection.Input);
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

		public bool Save(ref Traduccion item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_TRADUCCION_INSERT");
							Instance.DAAgregarParametro("@ID_TRADUCCION", item.ID_TRADUCCION, SqlDbType.Int, 4, ParameterDirection.Output);
							break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_TRADUCCION_UPDATE");
							Instance.DAAgregarParametro("@ID_TRADUCCION", item.ID_TRADUCCION, SqlDbType.Int, 4, ParameterDirection.Input);
							break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@ID_IDIOMAS", item.ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@TITULO", item.TITULO, SqlDbType.NVarChar, 400, ParameterDirection.Input,true);
						Instance.DAAgregarParametro("@SUBTITULO", item.SUBTITULO, SqlDbType.NVarChar, 400, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@CAMPO_BUSQUEDA", item.CAMPO_BUSQUEDA, SqlDbType.NVarChar, 400, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@BOTON_BUSQUEDA", item.BOTON_BUSQUEDA, SqlDbType.NVarChar, 400, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@RESULTADO_BUSQUEDA", item.RESULTADO_BUSQUEDA, SqlDbType.NVarChar, 400, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@NOHAY_RESULTADOS", item.NOHAY_RESULTADOS, SqlDbType.NVarChar, 400, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@TITULO_SUGERENCIAS", item.TITULO_SUGERENCIAS, SqlDbType.NVarChar, 400, ParameterDirection.Input, true);
						Instance.DAAgregarParametro("@USUARIO", item.USUARIO, SqlDbType.NVarChar, 20, ParameterDirection.Input);


					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@ID_TRADUCCION"].Value != null)
						{
							item.ID_TRADUCCION = Int32.Parse(Instance.DASqlCommand.Parameters["@ID_TRADUCCION"].Value.ToString());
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

		public bool Delete(ref Traduccion item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_TRADUCCION_DELETE");
					Instance.DAAgregarParametro("@ID_TRADUCCION", item.ID_TRADUCCION, SqlDbType.Int, 4, ParameterDirection.Input);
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

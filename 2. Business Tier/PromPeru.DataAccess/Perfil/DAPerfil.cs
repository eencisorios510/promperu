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
	public partial class DAPerfil : IDAPerfil
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<Perfil> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DAPerfil(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<Perfil>();
			var item = new Perfil();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<Perfil> GetAll()
		{
			try
			{
				var items = new ObservableCollection<Perfil>();
				Instance.DAAsignarProcedure("PROMPERU_PERFIL_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new Perfil();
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

		public Perfil GetOne(string TIPO)
		{
			try
			{
				var item = new Perfil();
				Instance.DAAsignarProcedure("PROMPERU_PERFIL_SELECT_ONE");
				Instance.DAAgregarParametro("@TIPO", TIPO, SqlDbType.NVarChar, 16, ParameterDirection.Input);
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

		public bool Save(ref Perfil item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_PERFIL_INSERT");
							break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_PERFIL_UPDATE");
							break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@TIPO", item.TIPO, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@CODMENU", item.CODMENU, SqlDbType.Decimal, 5, ParameterDirection.Input);
						Instance.DAAgregarParametro("@CODSUBMENU", item.CODSUBMENU, SqlDbType.Decimal, 5, ParameterDirection.Input);
						Instance.DAAgregarParametro("@TIPO", item.TIPO, SqlDbType.NVarChar, 16, ParameterDirection.Output);
					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@TIPO"].Value != null)
						{
							item.TIPO = (Instance.DASqlCommand.Parameters["@TIPO"].Value.ToString());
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

		public bool Delete(ref Perfil item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_PERFIL_DELETE");
					Instance.DAAgregarParametro("@TIPO", item.TIPO, SqlDbType.NVarChar, 16, ParameterDirection.Input);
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

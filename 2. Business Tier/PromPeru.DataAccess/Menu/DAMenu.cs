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
	public partial class DAMenu : IDAMenu
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<Menu> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DAMenu(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<Menu>();
			var item = new Menu();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<Menu> GetAll()
		{
			try
			{
				var items = new ObservableCollection<Menu>();
				Instance.DAAsignarProcedure("PROMPERU_MENU_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new Menu();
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

		public Menu GetOne(decimal CODMENU)
		{
			try
			{
				var item = new Menu();
				Instance.DAAsignarProcedure("PROMPERU_MENU_SELECT_ONE");
				Instance.DAAgregarParametro("@CODMENU", CODMENU, SqlDbType.Decimal, 5, ParameterDirection.Input);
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

		public bool Save(ref Menu item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_MENU_INSERT");
							break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_MENU_UPDATE");
							break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@CODMENU", item.CODMENU, SqlDbType.Decimal, 5, ParameterDirection.Input);
						Instance.DAAgregarParametro("@DESCMENU", item.DESCMENU, SqlDbType.NVarChar, 100, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ICONO", item.ICONO, SqlDbType.NVarChar, 100, ParameterDirection.Input);
						Instance.DAAgregarParametro("@CODMENU", item.CODMENU, SqlDbType.Decimal, 5, ParameterDirection.Output);
					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@CODMENU"].Value != null)
						{
							item.CODMENU = decimal.Parse(Instance.DASqlCommand.Parameters["@CODMENU"].Value.ToString());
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

		public bool Delete(ref Menu item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_MENU_DELETE");
					Instance.DAAgregarParametro("@CODMENU", item.CODMENU, SqlDbType.Decimal, 5, ParameterDirection.Input);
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

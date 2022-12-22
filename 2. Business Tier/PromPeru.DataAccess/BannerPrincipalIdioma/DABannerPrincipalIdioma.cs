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
	public partial class DABannerPrincipalIdioma : IDABannerPrincipalIdioma
	{
		#region [ Propiedades ]

		public IUnityContainer containerService { get; set; }
		public LoaderEntity<BannerPrincipalIdioma> Loader { get; set; }
		public IDataAccessEnterprise Instance { get; set; }
		
		#endregion

		#region [ Constructores ]

		public DABannerPrincipalIdioma(IDataAccessEnterprise container)
		{
			Loader = new LoaderEntity<BannerPrincipalIdioma>();
			var item = new BannerPrincipalIdioma();
			Loader.EntityType = item.GetType();
			Instance = container;
		}
		
		#endregion

		#region [ Consultas ]

		public ObservableCollection<BannerPrincipalIdioma> GetAll()
		{
			try
			{
				var items = new ObservableCollection<BannerPrincipalIdioma>();
				Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_IDIOMA_SELECT");
				using (IDataReader reader = Instance.DAExecuteReader())
				{
					while (reader.Read())
					{
						var item = new BannerPrincipalIdioma();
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

		public BannerPrincipalIdioma GetOne(Int32 BANNER_PRINCIPAL_IDIOMA)
		{
			try
			{
				var item = new BannerPrincipalIdioma();
				Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_IDIOMA_SELECT_ONE");
				Instance.DAAgregarParametro("@BANNER_PRINCIPAL_IDIOMA", BANNER_PRINCIPAL_IDIOMA, SqlDbType.Int, 4, ParameterDirection.Input);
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

		public bool Save(ref BannerPrincipalIdioma item)
		{
			try
			{
				if (item.Instance != InstanceEntity.Unchanged)
				{
					switch (item.Instance)
					{
						case InstanceEntity.New:
							Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_IDIOMA_INSERT");
							break;
						case InstanceEntity.Modify:
							Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_IDIOMA_UPDATE");
							break;
					}
					if (item.Instance == InstanceEntity.New || item.Instance == InstanceEntity.Modify)
					{
						Instance.DAAgregarParametro("@ID_BANNER_PRINCIPAL", item.ID_BANNER_PRINCIPAL, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@ID_IDIOMAS", item.ID_IDIOMAS, SqlDbType.Int, 4, ParameterDirection.Input);
						Instance.DAAgregarParametro("@DESCRIPCION", item.DESCRIPCION, SqlDbType.NVarChar, 400, ParameterDirection.Input);
						Instance.DAAgregarParametro("@USRMOD", item.USRMOD, SqlDbType.NVarChar, 40, ParameterDirection.Input);
						Instance.DAAgregarParametro("@FECHAMOD", item.FECHAMOD, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@HORAMOD", item.HORAMOD, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@FECREGISTRO", item.FECREGISTRO, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@HORAREGISTRO", item.HORAREGISTRO, SqlDbType.NVarChar, 16, ParameterDirection.Input);
						Instance.DAAgregarParametro("@USRREGISTRO", item.USRREGISTRO, SqlDbType.NVarChar, 40, ParameterDirection.Input);
						Instance.DAAgregarParametro("@BANNER_PRINCIPAL_IDIOMA", item.BANNER_PRINCIPAL_IDIOMA, SqlDbType.Int, 4, ParameterDirection.Output);
					}

					if (Instance.DAExecuteNonQuery() > 0)
					{
						
						if (Instance.DASqlCommand.Parameters["@BANNER_PRINCIPAL_IDIOMA"].Value != null)
						{
							item.BANNER_PRINCIPAL_IDIOMA = Int32.Parse(Instance.DASqlCommand.Parameters["@BANNER_PRINCIPAL_IDIOMA"].Value.ToString());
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

		public bool Delete(ref BannerPrincipalIdioma item)
		{
			try
			{
				if (item.Instance == InstanceEntity.Delete)
				{
					Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_IDIOMA_DELETE");
					Instance.DAAgregarParametro("@BANNER_PRINCIPAL_IDIOMA", item.BANNER_PRINCIPAL_IDIOMA, SqlDbType.Int, 4, ParameterDirection.Input);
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

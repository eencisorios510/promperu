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
	public partial class DABannerPrincipal
	{
        #region [ Consultas ]
        public ObservableCollection<BannerPrincipal> GetListBannerPrincipal_Adm(ref BannerPrincipal item)
        {
            try
            {
                var items = new ObservableCollection<BannerPrincipal>();
                Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_SELECT_LISTABANNER_PRINCIPAL_ADM");
                Instance.DAAgregarParametro("@START", item.START, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@LENGTH", item.LENGTH, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@COLUMN", item.COLUMN, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DIRECTION", item.DIRECTION, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_IDIOMAS", item.COL1, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DESCRIPCION", item.COL2, SqlDbType.NVarChar, 400, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ARCHIVO", item.COL3, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@HABILITADO", item.COL4, SqlDbType.NVarChar, 2, ParameterDirection.Input);

                using (IDataReader reader = Instance.DAExecuteReader())
                {
                    while (reader.Read())
                    {
                        item = new BannerPrincipal();
                        Loader.LoadEntity(reader, item);
                        item.Instance = InstanceEntity.Unchanged;
                        items.Add(item);
                    }
                }
                item.COUNT = items.Count > 0 ? items[0].COUNT : 0;
                return items;
            }
            catch (Exception ex)
            { throw ex; }
        }

        public BannerPrincipal GetOneBannerPrincipalPorIdioma(int ID_IDIOMAS)
        {
            try
            {
                var item = new BannerPrincipal();
                Instance.DAAsignarProcedure("PROMPERU_BANNER_PRINCIPAL_SELECT_ONE_POR_IDIOMA");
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

        #endregion
    }
}

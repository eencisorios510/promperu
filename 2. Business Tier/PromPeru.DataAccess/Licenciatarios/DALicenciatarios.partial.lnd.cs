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
	public partial class DALicenciatarios
	{
        #region [ Consultas ]
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_Lnd(Licenciatarios item)
        {
            try
            {
                var items = new ObservableCollection<Licenciatarios>();
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_SELECT_LISTALICENCIATARIOS_LND");
                Instance.DAAgregarParametro("@START", item.START, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@LENGTH", item.LENGTH, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@COLUMN", item.COLUMN, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DIRECTION", item.DIRECTION, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NOMBRE_LICENCIATARIO", item.COL1, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@GIRO", item.COL2, SqlDbType.NVarChar, 20, ParameterDirection.Input);
               

                using (IDataReader reader = Instance.DAExecuteReader())
                {
                    while (reader.Read())
                    {
                        item = new Licenciatarios();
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

        public ObservableCollection<Licenciatarios> GetListLicenciatarios_TePuedeInteresar_Lnd(Licenciatarios item)
        {
            try
            {
                var items = new ObservableCollection<Licenciatarios>();
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_SELECT_LISTALICENCIATARIOS_PUEDEINTERESAR_LND");
                Instance.DAAgregarParametro("@ID_GIROS", item.ID_GIROS, SqlDbType.Int, 4, ParameterDirection.Input);


                using (IDataReader reader = Instance.DAExecuteReader())
                {
                    while (reader.Read())
                    {
                        item = new Licenciatarios();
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
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

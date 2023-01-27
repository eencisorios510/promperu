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
                Instance.DAAgregarParametro("@NRO_LICENCIA", item.COL1, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NRO_DOCUMENTO", item.COL2, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NOMBRE_LICENCIATARIO", item.COL3, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_GIROS", item.COL4, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@EMAIL", item.COL5, SqlDbType.NVarChar, 100, ParameterDirection.Input);
                Instance.DAAgregarParametro("@PAGINA_WEB", item.COL6, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DOMICILIO", item.COL7, SqlDbType.NVarChar, 800, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_PROVINCIAS", item.COL8, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_DEPARTAMENTOS", item.COL9, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_PAISES", item.COL10, SqlDbType.Int, 4, ParameterDirection.Input);

                Instance.DAAgregarParametro("@NRO_TELEFONO1", item.COL11, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@MARCA_SOLICITADA", item.COL12, SqlDbType.NVarChar, 800, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_TIPOUSOS", item.COL13, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@APLICAR_EN", item.COL14, SqlDbType.NVarChar, 800, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_AMBITOS", item.COL15, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@VIGENCIA", item.COL16_BD, SqlDbType.NVarChar, 8, ParameterDirection.Input);

                Instance.DAAgregarParametro("@LICENCIA", item.COL17, SqlDbType.NVarChar, 800, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NRO_COMITE", item.COL18, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ANIO", item.COL19, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_CADUCADAS", item.COL20, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_RENOVADOS", item.COL21, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DESCRIPCION", item.COL22, SqlDbType.NVarChar, 800, ParameterDirection.Input);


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

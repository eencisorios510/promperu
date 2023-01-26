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
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_Adm(ref Licenciatarios item)
        {
            try
            {
                var items = new ObservableCollection<Licenciatarios>();
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_SELECT_LISTALICENCIATARIOS_ADM");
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
        public Licenciatarios GetDashBoard_With_Filters(Licenciatarios item)
        {
            try
            {
                Licenciatarios result = new Licenciatarios();
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_SELECT_LISTALICENCIATARIOS_ADM_DASHBOARD");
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
                    if (reader.Read())
                    {
                        Loader.LoadEntity(reader, result);
                        result.Instance = InstanceEntity.Unchanged;
                    }
                    else
                    { return null; }
                }
                return result;
            }
            catch (Exception ex)
            { throw ex; }
        }
       

        public ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm(Licenciatarios item)
        {
            try
            {
                var items = new ObservableCollection<Licenciatarios>();
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_SELECT_LISTALICENCIATARIOS_ALL_ADM");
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
        public DataSet GetListLicenciatariosAll_Adm_ds(Licenciatarios request)
        {
            try
            {
                DataSet ds = new DataSet();
                Licenciatarios item = new Licenciatarios();
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_SELECT_LISTALICENCIATARIOS_ALL_ADM");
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
                ds = Instance.DAExecuteDataSet();
                return ds;
            }
            catch (Exception ex)
            { throw ex; }
        }

        public bool SaveLicenciatarioCargaArchivo(ref Licenciatarios item)
        {
            try
            {
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_INSERT_CARGA_ADM");
                Instance.DAAgregarParametro("@ID_GIROS", item.ID_GIROS, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_TIPOUSOS", item.ID_TIPOUSOS, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_AMBITOS", item.ID_AMBITOS, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_CADUCADAS", item.ID_CADUCADAS, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_PAISES", item.ID_PAISES, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_DEPARTAMENTOS", item.ID_DEPARTAMENTOS, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ID_PROVINCIAS", item.ID_PROVINCIAS, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NRO_LICENCIA", item.NRO_LICENCIA, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NOMBRE_LICENCIATARIO", item.NOMBRE_LICENCIATARIO, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NRO_DOCUMENTO", item.NRO_DOCUMENTO, SqlDbType.NVarChar, 40, ParameterDirection.Input);
                Instance.DAAgregarParametro("@MARCA_SOLICITADA", item.MARCA_SOLICITADA, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@APLICAR_EN", item.APLICAR_EN, SqlDbType.NVarChar, 1000, ParameterDirection.Input);
                Instance.DAAgregarParametro("@VIGENCIA", item.VIGENCIA, SqlDbType.NVarChar, 8, ParameterDirection.Input);
                Instance.DAAgregarParametro("@LICENCIA", item.LICENCIA, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@ANIO", item.ANIO, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NRO_COMITE", item.NRO_COMITE, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@RENOVACION", item.RENOVACION, SqlDbType.Bit, 1, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DOMICILIO", item.DOMICILIO, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@CODIGO_POSTAL1", item.CODIGO_POSTAL1, SqlDbType.NVarChar, 10, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NRO_TELEFONO1", item.NRO_TELEFONO1, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@CODIGO_POSTAL2", item.CODIGO_POSTAL2, SqlDbType.NVarChar, 10, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NRO_TELEFONO2", item.NRO_TELEFONO2, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@EMAIL", item.EMAIL, SqlDbType.NVarChar, 100, ParameterDirection.Input);
                Instance.DAAgregarParametro("@PAGINA_WEB", item.PAGINA_WEB, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@RS_FACEBOOK", item.RS_FACEBOOK, SqlDbType.NVarChar, 100, ParameterDirection.Input);
                Instance.DAAgregarParametro("@RS_TWITTER", item.RS_TWITTER, SqlDbType.NVarChar, 100, ParameterDirection.Input);
                Instance.DAAgregarParametro("@RS_INSTAGRAM", item.RS_INSTAGRAM, SqlDbType.NVarChar, 100, ParameterDirection.Input);
                Instance.DAAgregarParametro("@RS_YOUTUBE", item.RS_YOUTUBE, SqlDbType.NVarChar, 100, ParameterDirection.Input);
                Instance.DAAgregarParametro("@RS_LINKEDIN", item.RS_LINKEDIN, SqlDbType.NVarChar, 100, ParameterDirection.Input);
                Instance.DAAgregarParametro("@USUARIO", item.USUARIO, SqlDbType.NVarChar, 20, ParameterDirection.Input);

                Instance.DAAgregarParametro("@RANGO_FECHA_INVALIDO", item.RANGO_FECHA_INVALIDO, SqlDbType.Int, 20, ParameterDirection.Output);
                Instance.DAAgregarParametro("@NRO_DOCUMENTO_INVALIDO", item.NRO_DOCUMENTO_INVALIDO, SqlDbType.Int, 20, ParameterDirection.Output);
                Instance.DAAgregarParametro("@VIGENCIA_INVALIDO", item.VIGENCIA_INVALIDO, SqlDbType.Int, 20, ParameterDirection.Output);

                Instance.DAAgregarParametro("@VIGENCIA_ERR", item.VIGENCIA_ERR, SqlDbType.NVarChar, 8, ParameterDirection.Output);
                Instance.DAAgregarParametro("@DOC_PROCESADO_ERR", item.DOC_PROCESADO_ERR, SqlDbType.NVarChar, 20, ParameterDirection.Output);
                Instance.DAAgregarParametro("@NRO_DOCUMENTOL_ERR", item.NRO_DOCUMENTOL_ERR, SqlDbType.NVarChar, 20, ParameterDirection.Output);

                Instance.DAAgregarParametro("@NRO_DOCUMENTO_VACIO", item.NRO_DOCUMENTO_VACIO, SqlDbType.Int, 20, ParameterDirection.Output);
                Instance.DAAgregarParametro("@REPETIDO", item.REPETIDO, SqlDbType.Int, 20, ParameterDirection.Output);


                var rows_exec = (Instance.DAExecuteNonQuery() > 0);

                if (Instance.DASqlCommand.Parameters["@RANGO_FECHA_INVALIDO"].Value != null)
                {
                    item.RANGO_FECHA_INVALIDO = Convert.ToInt32(Instance.DASqlCommand.Parameters["@RANGO_FECHA_INVALIDO"].Value.ToString());
                }
                else
                {
                    item.RANGO_FECHA_INVALIDO = 0;
                }
                if (Instance.DASqlCommand.Parameters["@NRO_DOCUMENTO_INVALIDO"].Value != null)
                {
                    item.NRO_DOCUMENTO_INVALIDO = Convert.ToInt32(Instance.DASqlCommand.Parameters["@NRO_DOCUMENTO_INVALIDO"].Value.ToString());
                }
                else
                {
                    item.NRO_DOCUMENTO_INVALIDO = 0;
                }
                if (Instance.DASqlCommand.Parameters["@VIGENCIA_INVALIDO"].Value != null)
                {
                    item.VIGENCIA_INVALIDO = Convert.ToInt32(Instance.DASqlCommand.Parameters["@VIGENCIA_INVALIDO"].Value.ToString());
                }
                else
                {
                    item.VIGENCIA_INVALIDO = 0;
                }


                if (Instance.DASqlCommand.Parameters["@VIGENCIA_ERR"].Value != null)
                {
                    item.VIGENCIA_ERR = Instance.DASqlCommand.Parameters["@VIGENCIA_ERR"].Value.ToString();
                }
                if (Instance.DASqlCommand.Parameters["@DOC_PROCESADO_ERR"].Value != null)
                {
                    item.DOC_PROCESADO_ERR = Instance.DASqlCommand.Parameters["@DOC_PROCESADO_ERR"].Value.ToString();
                }
                if (Instance.DASqlCommand.Parameters["@NRO_DOCUMENTOL_ERR"].Value != null)
                {
                    item.NRO_DOCUMENTOL_ERR = Instance.DASqlCommand.Parameters["@NRO_DOCUMENTOL_ERR"].Value.ToString();
                }


                if (Instance.DASqlCommand.Parameters["@NRO_DOCUMENTO_VACIO"].Value != null)
                {
                    item.NRO_DOCUMENTO_VACIO = Convert.ToInt32(Instance.DASqlCommand.Parameters["@NRO_DOCUMENTO_VACIO"].Value.ToString());
                }
                else
                {
                    item.NRO_DOCUMENTO_VACIO = 0;
                }
                if (Instance.DASqlCommand.Parameters["@REPETIDO"].Value != null)
                {
                    item.REPETIDO = Convert.ToInt32(Instance.DASqlCommand.Parameters["@REPETIDO"].Value.ToString());
                }
                else
                {
                    item.REPETIDO = 0;
                }

                var INSERCION_NOT_OK = (item.NRO_DOCUMENTO_VACIO == 1 || item.NRO_DOCUMENTO_INVALIDO == 1 || item.RANGO_FECHA_INVALIDO == 1 || item.VIGENCIA_INVALIDO == 1);

                item.INSERCION_OK = (INSERCION_NOT_OK ? 0 : 1);

                return rows_exec;
            }
            catch (Exception ex)
            { throw ex; }


        }

        public Licenciatarios GetDashBoard()
        {
            try
            {
                Licenciatarios item = new Licenciatarios();
                Instance.DAAsignarProcedure("PROMPERU_DASHBOARD");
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

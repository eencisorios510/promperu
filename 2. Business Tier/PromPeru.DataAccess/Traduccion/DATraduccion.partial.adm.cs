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
	public partial class DATraduccion
	{
        #region [ Consultas ]
        public ObservableCollection<Traduccion> GetListTraduccion_Adm(ref Traduccion item)
        {
            try
            {
                var items = new ObservableCollection<Traduccion>();
                Instance.DAAsignarProcedure("PROMPERU_TRADUCCION_SELECT_LISTA_TRADUCCION_ADM");
                Instance.DAAgregarParametro("@START", item.START, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@LENGTH", item.LENGTH, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@COLUMN", item.COLUMN, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DIRECTION", item.DIRECTION, SqlDbType.NVarChar, 4, ParameterDirection.Input);

                Instance.DAAgregarParametro("@ID_IDIOMAS", item.COL1, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@TITULO", item.COL2, SqlDbType.NVarChar, 50, ParameterDirection.Input);
                Instance.DAAgregarParametro("@SUBTITULO", item.COL3, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@CAMPO_BUSQUEDA", item.COL4, SqlDbType.NVarChar, 50, ParameterDirection.Input);
                Instance.DAAgregarParametro("@BOTON_BUSQUEDA", item.COL5, SqlDbType.NVarChar, 200, ParameterDirection.Input);
                Instance.DAAgregarParametro("@RESULTADO_BUSQUEDA", item.COL6, SqlDbType.NVarChar, 50, ParameterDirection.Input);

                using (IDataReader reader = Instance.DAExecuteReader())
                {
                    while (reader.Read())
                    {
                        item = new Traduccion();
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

        public Traduccion GetOnePorIdioma(Int32 ID_IDIOMAS)
        {
            try
            {
                var item = new Traduccion();
                Instance.DAAsignarProcedure("PROMPERU_TRADUCCION_SELECT_ONE_POR_ID_IDIOMA");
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

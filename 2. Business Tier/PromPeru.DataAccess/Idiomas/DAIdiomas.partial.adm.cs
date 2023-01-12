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
	public partial class DAIdiomas
	{
        #region [ Consultas ]
        public ObservableCollection<Idiomas> GetListIdiomas_Adm(ref Idiomas item)
        {
            try
            {
                var items = new ObservableCollection<Idiomas>();
                Instance.DAAsignarProcedure("PROMPERU_IDIOMAS_SELECT_LISTAIDIOMAS_ADM");
                Instance.DAAgregarParametro("@START", item.START, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@LENGTH", item.LENGTH, SqlDbType.Int, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@COLUMN", item.COLUMN, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DIRECTION", item.DIRECTION, SqlDbType.NVarChar, 4, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DESCRIPCION_CORTO", item.COL1, SqlDbType.NVarChar, 50, ParameterDirection.Input);
                Instance.DAAgregarParametro("@DESCRIPCION_LARGO", item.COL2, SqlDbType.NVarChar, 200, ParameterDirection.Input);
  

                using (IDataReader reader = Instance.DAExecuteReader())
                {
                    while (reader.Read())
                    {
                        item = new Idiomas();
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

        public Idiomas GetOneIdiomaPorDescripcionCorta(string DESCRIPCION_CORTO)
        {
            try
            {
                var item = new Idiomas();
                Instance.DAAsignarProcedure("PROMPERU_IDIOMAS_SELECT_ONE_POR_DESC_CORTO");
                Instance.DAAgregarParametro("@DESCRIPCION_CORTO", DESCRIPCION_CORTO, SqlDbType.NVarChar, 20, ParameterDirection.Input);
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
        public Idiomas GetOneIdiomaPorDescripcionLarga(string DESCRIPCION_LARGO)
        {
            try
            {
                var item = new Idiomas();
                Instance.DAAsignarProcedure("PROMPERU_IDIOMAS_SELECT_ONE_POR_DESC_LARGO");
                Instance.DAAgregarParametro("@DESCRIPCION_LARGO", DESCRIPCION_LARGO, SqlDbType.NVarChar, 50, ParameterDirection.Input);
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

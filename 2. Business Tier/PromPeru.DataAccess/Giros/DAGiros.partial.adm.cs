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
	public partial class DAGiros
	{
        #region [ Consultas ]

        #endregion

        #region [ Metodos ]
        public Giros GetOneGirosPorDescripcionLarga(string DESCRIPCION_LARGO)
        {
            try
            {
                var item = new Giros();
                Instance.DAAsignarProcedure("PROMPERU_GIROS_SELECT_ONE_POR_DESC");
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
    }
}

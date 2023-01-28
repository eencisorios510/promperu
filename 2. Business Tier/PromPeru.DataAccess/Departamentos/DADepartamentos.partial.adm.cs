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
	public partial class DADepartamentos
	{
        #region [ Consultas ]

        #endregion

        #region [ Metodos ]
        public Departamentos GetOneDepartamentosPorDescripcionLarga(string DESCRIPCION_LARGO)
        {
            try
            {
                var item = new Departamentos();
                Instance.DAAsignarProcedure("PROMPERU_DEPARTAMENTOS_SELECT_ONE_POR_DESC");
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

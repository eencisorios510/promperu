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
	public partial class DALicenciatariosIdiomas
	{
        #region [ Consultas ]
        public ObservableCollection<LicenciatariosIdiomas> GetLicenciatarioIdiomaByIdLicenciatario(int ID_LICENCIATARIOS)
        {
            try
            {
                var items = new ObservableCollection<LicenciatariosIdiomas>();
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_IDIOMAS_SELECT_BY_ID_LICENCIATARIOS");
                Instance.DAAgregarParametro("@ID_LICENCIATARIOS", ID_LICENCIATARIOS, SqlDbType.Int, 4, ParameterDirection.Input);
                using (IDataReader reader = Instance.DAExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new LicenciatariosIdiomas();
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

        public LicenciatariosIdiomas GetOnePorIdiomaIdLicenciatario(int ID_LICENCIATARIOS, int ID_IDIOMAS)
        {
            try
            {
                var item = new LicenciatariosIdiomas();
                Instance.DAAsignarProcedure("PROMPERU_LICENCIATARIOS_IDIOMAS_SELECT_POR_IDIOMA");
                Instance.DAAgregarParametro("@ID_LICENCIATARIOS", ID_LICENCIATARIOS, SqlDbType.Int, 4, ParameterDirection.Input);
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

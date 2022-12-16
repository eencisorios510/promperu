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
	public partial class DASubmenu
	{
        #region [ Consultas ]
        public bool ValidateAuthorizUser(Submenu submenu)
        {
            try
            {
                Instance.DAAsignarProcedure("PROMPERU_SUBMENU_SELECT_AUTHORIZE_USER]");
                Instance.DAAgregarParametro("@TIPO", submenu.TIPO, SqlDbType.NVarChar, 20, ParameterDirection.Input);
                Instance.DAAgregarParametro("@URL", submenu.URL, SqlDbType.NVarChar, 500, ParameterDirection.Input);
                return (bool)Instance.DAExecuteScalar();

            }
            catch (Exception ex)
            { throw ex; }
        }

        public ObservableCollection<Submenu> GetAllSubMenu(String TIPO)
        {
            try
            {
                ObservableCollection<Submenu> items = new ObservableCollection<Submenu>();
                Submenu item = new Submenu();
                Instance.DAAsignarProcedure("PROMPERU_SUBMENU_SELECT_MENU");
                Instance.DAAgregarParametro("@TIPO", TIPO, SqlDbType.NVarChar, 8, ParameterDirection.Input);
                using (IDataReader reader = Instance.DAExecuteReader())
                {
                    while (reader.Read())
                    {
                        item = new Submenu();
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

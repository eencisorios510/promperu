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
using System.Security.Claims;

namespace PromPeru.DataAccess
{
	public partial class DAUsuarios
	{
        #region [ Consultas ]
        public Usuarios ValidarLogin(String EMAIL, String CLAVE)
        {
            try
            {
                Usuarios item = new Usuarios();
                Instance.DAAsignarProcedure("PROMPERU_USUARIO_VALIDAR_LOGIN");
                Instance.DAAgregarParametro("@EMAIL", EMAIL, SqlDbType.NVarChar, 50, ParameterDirection.Input);
                Instance.DAAgregarParametro("@CLAVE", CLAVE, SqlDbType.NVarChar, 50, ParameterDirection.Input, true);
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

        public Usuarios ValidarIntentosUsuario(string EMAIL)
        {
            try
            {
                Usuarios item = new Usuarios();
                Instance.DAAsignarProcedure("PROMPERU_USUARIO_VALIDAR_INTENTOS");
                Instance.DAAgregarParametro("@EMAIL", EMAIL, SqlDbType.NVarChar, 50, ParameterDirection.Input);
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

        public Usuarios GetOnePorEmail(string EMAIL)
        {
            try
            {
                var item = new Usuarios();
                Instance.DAAsignarProcedure("PROMPERU_USUARIOS_SELECT_ONE_POR_EMAIL");
                Instance.DAAgregarParametro("@EMAIL", EMAIL, SqlDbType.NVarChar, 100, ParameterDirection.Input);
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

        public bool UpdateClaveUsuario(string EMAIL, string NEWPASSWORD)
        {
            try
            {
                Instance.DAAsignarProcedure("PROMPERU_UPDATE_USUARIO_CAMBIOCLAVE");
                Instance.DAAgregarParametro("@EMAIL", EMAIL, SqlDbType.NVarChar, 50, ParameterDirection.Input);
                Instance.DAAgregarParametro("@NEWPASSWORD", NEWPASSWORD, SqlDbType.NVarChar, 20, ParameterDirection.Input, true);
                if (Instance.DAExecuteNonQuery() > 0)
                { return true; }
                else
                { return false; }
            }
            catch (Exception ex)
            { throw ex; }
        }

        #endregion

        #region [ Metodos ]

        #endregion
    }
        }

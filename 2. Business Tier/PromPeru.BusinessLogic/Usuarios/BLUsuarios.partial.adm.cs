using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Transactions;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial class BLUsuarios
	{
        #region [ Consultas ]
        public Usuarios ValidarLogin(String EMAIL, String CLAVE)
        {
            try
            {
                return this.Repository.ValidarLogin(EMAIL, CLAVE);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Usuarios ValidarIntentosUsuario(string EMAIL)
        {
            try
            {
                return this.Repository.ValidarIntentosUsuario(EMAIL);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Usuarios GetOnePorEmail(string EMAIL)
        {
            try
            {
                return this.Repository.GetOnePorEmail(EMAIL);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public bool UpdateClaveUsuario(string EMAIL, string NEWPASSWORD)
        {
            try
            {
                return this.Repository.UpdateClaveUsuario(EMAIL, NEWPASSWORD);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Usuarios> GetListUsuarios_Adm(ref Usuarios item)
        {
            try
            {
                return this.Repository.GetListUsuarios_Adm(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

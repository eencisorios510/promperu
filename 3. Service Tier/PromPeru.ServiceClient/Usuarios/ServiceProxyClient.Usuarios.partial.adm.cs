using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Unity;
using PromPeru.BusinessLogic;
using PromPeru.Entities;

namespace PromPeru
{
	public partial class ServiceProxyClient
	{

        #region [ Consultas ]
        public Usuarios ValidarLogin(String EMAIL, String CLAVE)
        {
            try
            {
                return this.BL_Usuarios.ValidarLogin(EMAIL, CLAVE);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Usuarios ValidarIntentosUsuario(string EMAIL)
        {
            try
            {
                return this.BL_Usuarios.ValidarIntentosUsuario(EMAIL);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Usuarios GetOnePorEmail(string EMAIL)
        {
            try
            {
                return this.BL_Usuarios.GetOnePorEmail(EMAIL);
            }
            catch (Exception ex)
            { throw ex; }
        }

        public bool UpdateClaveUsuario(string EMAIL, string NEWPASSWORD)
        {
            try
            {
                return this.BL_Usuarios.UpdateClaveUsuario(EMAIL, NEWPASSWORD);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Usuarios> GetListUsuarios_Adm(ref Usuarios item)
        {
            try
            {
                return this.BL_Usuarios.GetListUsuarios_Adm(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

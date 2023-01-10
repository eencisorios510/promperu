using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAUsuarios
	{
        #region [ Consultas ]
        Usuarios ValidarLogin(String EMAIL, String CLAVE);
        Usuarios ValidarIntentosUsuario(string EMAIL);
        Usuarios GetOnePorEmail(string EMAIL);
        bool UpdateClaveUsuario(string EMAIL, string NEWPASSWORD);

        #endregion

        #region [ Metodos ]
        ObservableCollection<Usuarios> GetListUsuarios_Adm(ref Usuarios item);
        #endregion
    }
}

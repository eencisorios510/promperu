using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLUsuarios
	{
        #region [ Consultas ]
        Usuarios ValidarLogin(String EMAIL, String CLAVE);
        Usuarios ValidarIntentosUsuario(string EMAIL);
        Usuarios GetOnePorEmail(string EMAIL);
        bool UpdateClaveUsuario(string EMAIL, string NEWPASSWORD);
        ObservableCollection<Usuarios> GetListUsuarios_Adm(ref Usuarios item);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

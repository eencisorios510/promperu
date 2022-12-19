using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLLicenciatarios
	{
        #region [ Consultas ]
        ObservableCollection<Licenciatarios> GetListLicenciatarios_Adm(ref Licenciatarios item);
        ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm( Licenciatarios item);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

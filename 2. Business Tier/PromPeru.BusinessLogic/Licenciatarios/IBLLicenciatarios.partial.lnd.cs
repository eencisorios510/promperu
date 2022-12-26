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
        ObservableCollection<Licenciatarios> GetListLicenciatarios_Lnd(Licenciatarios item);
        ObservableCollection<Licenciatarios> GetListLicenciatarios_TePuedeInteresar_Lnd(Licenciatarios item);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDALicenciatarios
	{
        #region [ Consultas ]
        ObservableCollection<Licenciatarios> GetListLicenciatarios_Lnd(ref Licenciatarios item);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

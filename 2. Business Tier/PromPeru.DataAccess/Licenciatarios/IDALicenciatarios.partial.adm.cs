using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;
using System.Data;

namespace PromPeru.DataAccess
{
	public partial interface IDALicenciatarios
	{
        #region [ Consultas ]
        ObservableCollection<Licenciatarios> GetListLicenciatarios_Adm(ref Licenciatarios item);
        Licenciatarios GetDashBoard_With_Filters(Licenciatarios item);
        ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm( Licenciatarios item);
        DataSet GetListLicenciatariosAll_Adm_ds(Licenciatarios request);
        bool SaveLicenciatarioCargaArchivo(ref Licenciatarios item);
        Licenciatarios GetDashBoard();
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

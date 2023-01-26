using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;
using System.Data;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLLicenciatarios
	{
        #region [ Consultas ]
        ObservableCollection<Licenciatarios> GetListLicenciatarios_Adm(ref Licenciatarios item);
        Licenciatarios GetDashBoard_With_Filters(Licenciatarios item);
        ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm( Licenciatarios item);
        DataSet GetListLicenciatariosAll_Adm_ds(Licenciatarios request);
        bool SaveLicenciatarioCargaArchivo(ref Licenciatarios item);
        Licenciatarios GetDashBoard();
        ObservableCollection<Licenciatarios> GetAllLicenciatarios_Carga(byte[] archivo, string USUARIO, ref int Invalidos);
        bool SaveLicenciatarioCargaArchivoAll(ref ObservableCollection<Licenciatarios> licenciatarios, ref Licenciatarios resumen);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

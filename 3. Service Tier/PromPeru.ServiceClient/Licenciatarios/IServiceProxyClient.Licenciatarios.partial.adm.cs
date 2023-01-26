using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Unity;
using PromPeru.BusinessLogic;
using PromPeru.Entities;
using System.Data;

namespace PromPeru
{
	public partial interface IServiceProxyClient
	{

        #region [ Consultas ]
        ObservableCollection<Licenciatarios> GetListLicenciatarios_Adm(ref Licenciatarios item);
        Licenciatarios GetDashBoard_With_Filters(Licenciatarios item);
        ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm(Licenciatarios item);
        DataSet GetListLicenciatariosAll_Adm_ds(Licenciatarios request);
        Licenciatarios GetDashBoard();
        bool SaveLicenciatarioCargaArchivoAll(ref ObservableCollection<Licenciatarios> licenciatarios, ref Licenciatarios resumen);
        ObservableCollection<Licenciatarios> GetAllLicenciatarios_Carga(byte[] archivo, string USUARIO, ref int Invalidos);
        #endregion

        #region [ Metodos ]

        #endregion

    }
}

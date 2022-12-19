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
        ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm(Licenciatarios item);
        DataSet GetListLicenciatariosAll_Adm_ds(Licenciatarios request);
        #endregion

        #region [ Metodos ]

        #endregion

    }
}

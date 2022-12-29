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
	public partial interface IServiceProxyClient
	{

        #region [ Consultas ]
        ObservableCollection<LicenciatariosIdiomas> GetLicenciatarioIdiomaByIdLicenciatario(int ID_LICENCIATARIOS);
        LicenciatariosIdiomas GetOnePorIdiomaIdLicenciatario(int ID_LICENCIATARIOS, int ID_IDIOMAS);
        #endregion

        #region [ Metodos ]

        #endregion

    }
}

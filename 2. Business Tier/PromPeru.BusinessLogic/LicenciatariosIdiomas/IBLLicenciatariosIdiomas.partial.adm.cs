using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLLicenciatariosIdiomas
	{
        #region [ Consultas ]
        ObservableCollection<LicenciatariosIdiomas> GetLicenciatarioIdiomaByIdLicenciatario(int ID_LICENCIATARIOS);
        LicenciatariosIdiomas GetOnePorIdiomaIdLicenciatario(int ID_LICENCIATARIOS, int ID_IDIOMAS);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

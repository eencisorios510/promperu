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
	public partial class ServiceProxyClient
	{

        #region [ Consultas ]
        public ObservableCollection<LicenciatariosIdiomas> GetLicenciatarioIdiomaByIdLicenciatario(int ID_LICENCIATARIOS)
        {
            try
            {
                return this.BL_LicenciatariosIdiomas.GetLicenciatarioIdiomaByIdLicenciatario(ID_LICENCIATARIOS);
            }
            catch (Exception ex)
            { throw ex; }
        }

        public LicenciatariosIdiomas GetOnePorIdiomaIdLicenciatario(int ID_LICENCIATARIOS, int ID_IDIOMAS)
        {
            try
            {
                return this.BL_LicenciatariosIdiomas.GetOnePorIdiomaIdLicenciatario(ID_LICENCIATARIOS, ID_IDIOMAS);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

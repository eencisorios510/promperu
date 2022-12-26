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
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_Lnd(Licenciatarios item)
        {
            try
            {
                return this.BL_Licenciatarios.GetListLicenciatarios_Lnd(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_TePuedeInteresar_Lnd(Licenciatarios item)
        {
            try
            {
                return this.BL_Licenciatarios.GetListLicenciatarios_TePuedeInteresar_Lnd(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

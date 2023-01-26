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
	public partial class ServiceProxyClient
	{

        #region [ Consultas ]
        public ObservableCollection<Licenciatarios> GetListLicenciatarios_Adm(ref Licenciatarios item)
        {
            try
            {
                return this.BL_Licenciatarios.GetListLicenciatarios_Adm(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Licenciatarios GetDashBoard_With_Filters(Licenciatarios item)
        {
            try
            {
                return this.BL_Licenciatarios.GetDashBoard_With_Filters(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public ObservableCollection<Licenciatarios> GetListLicenciatariosAll_Adm(Licenciatarios item)
        {
            try
            {
                return this.BL_Licenciatarios.GetListLicenciatariosAll_Adm(item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public bool SaveLicenciatarioCargaArchivoAll(ref ObservableCollection<Licenciatarios> licenciatarios, ref Licenciatarios resumen)
        {
            try
            {
                return this.BL_Licenciatarios.SaveLicenciatarioCargaArchivoAll(ref licenciatarios,ref resumen);
            }
            catch (Exception ex)
            { throw ex; }
        }


        
        public DataSet GetListLicenciatariosAll_Adm_ds(Licenciatarios request)
        {
            try
            {
                return this.BL_Licenciatarios.GetListLicenciatariosAll_Adm_ds(request);
            }
            catch (Exception ex)
            { throw ex; }
        }

        public ObservableCollection<Licenciatarios> GetAllLicenciatarios_Carga(byte[] archivo, string USUARIO, ref int Invalidos)
        {
            try
            {
                return this.BL_Licenciatarios.GetAllLicenciatarios_Carga(archivo, USUARIO,ref Invalidos);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public bool SaveLicenciatarioCargaArchivo(ref Licenciatarios item)
        {
            try
            {
                return this.BL_Licenciatarios.SaveLicenciatarioCargaArchivo(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Licenciatarios GetDashBoard()
        {
            try
            {
                return this.BL_Licenciatarios.GetDashBoard();
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

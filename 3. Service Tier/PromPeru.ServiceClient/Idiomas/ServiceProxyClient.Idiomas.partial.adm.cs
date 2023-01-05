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
        public ObservableCollection<Idiomas> GetListIdiomas_Adm(ref Idiomas item)
        {
            try
            {
                return this.BL_Idiomas.GetListIdiomas_Adm(ref item);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Idiomas GetOneIdiomaPorDescripcionCorta(string DESCRIPCION_CORTO)
        {
            try
            {
                return this.BL_Idiomas.GetOneIdiomaPorDescripcionCorta(DESCRIPCION_CORTO);
            }
            catch (Exception ex)
            { throw ex; }
        }
        public Idiomas GetOneIdiomaPorDescripcionLarga(string DESCRIPCION_LARGO)
        {
            try
            {
                return this.BL_Idiomas.GetOneIdiomaPorDescripcionLarga(DESCRIPCION_LARGO);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

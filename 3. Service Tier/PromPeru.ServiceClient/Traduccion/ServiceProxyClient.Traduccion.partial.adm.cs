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
		public ObservableCollection<Traduccion> GetListTraduccion_Adm(ref Traduccion item)
		{
			try
			{
				return this.BL_Traduccion.GetListTraduccion_Adm(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

        public Traduccion GetOnePorIdioma(Int32 ID_IDIOMAS)
        {
            try
            {
                return this.BL_Traduccion.GetOnePorIdioma(ID_IDIOMAS);
            }
            catch (Exception ex)
            { throw ex; }
        }
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

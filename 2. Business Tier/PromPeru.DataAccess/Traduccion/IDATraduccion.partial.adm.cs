using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDATraduccion
	{
		#region [ Consultas ]
		ObservableCollection<Traduccion> GetListTraduccion_Adm(ref Traduccion item);
        Traduccion GetOnePorIdioma(Int32 ID_IDIOMAS);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

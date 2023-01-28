using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDATipousos
	{
        #region [ Consultas ]

        #endregion

        #region [ Metodos ]
        Tipousos GetOneTipousosPorDescripcionLarga(string DESCRIPCION_LARGO);
        #endregion
    }
}

using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAGiros
	{
        #region [ Consultas ]

        #endregion

        #region [ Metodos ]
        Giros GetOneGirosPorDescripcionLarga(string DESCRIPCION_LARGO);
        #endregion
    }
}

using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDADepartamentos
	{
        #region [ Consultas ]

        #endregion

        #region [ Metodos ]
        Departamentos GetOneDepartamentosPorDescripcionLarga(string DESCRIPCION_LARGO);
        #endregion
    }
}

using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAIdiomas
	{
        #region [ Consultas ]
        ObservableCollection<Idiomas> GetListIdiomas_Adm(ref Idiomas item);
        Idiomas GetOneIdiomaPorDescripcionCorta(string DESCRIPCION_CORTO);
        Idiomas GetOneIdiomaPorDescripcionLarga(string DESCRIPCION_LARGO);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

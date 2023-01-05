using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLIdiomas
	{
        #region [ Consultas ]
        ObservableCollection<Idiomas> GetListIdiomas_Adm(ref Idiomas item);
        Idiomas GetOneIdiomaPorDescripcionCorta(string DESCRIPCION_CORTO);
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

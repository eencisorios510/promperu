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
        #endregion

        #region [ Metodos ]

        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLTraduccion
	{
		#region [ Consultas ]
		ObservableCollection<Traduccion> GetListTraduccion_Adm(ref Traduccion item);
		#endregion

		#region [ Metodos ]

		#endregion
	}
}

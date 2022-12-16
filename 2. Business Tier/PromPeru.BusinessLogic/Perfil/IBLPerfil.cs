using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLPerfil
	{
		#region [ Consultas ]

		ObservableCollection<Perfil> GetAll();

		Perfil GetOne(string TIPO);

		#endregion

		#region [ Metodos ]

		bool Save(ref Perfil item);

		bool Delete(ref Perfil item);

		bool Save(ref ObservableCollection<Perfil> items);

		#endregion
	}
}

using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAPerfil
	{
		#region [ Consultas ]

		ObservableCollection<Perfil> GetAll();

		Perfil GetOne(string TIPO);

		#endregion

		#region [ Metodos ]

		bool Save(ref Perfil item);

		bool Delete(ref Perfil item);

		#endregion
	}
}

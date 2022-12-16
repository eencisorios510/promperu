using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLUsuarios
	{
		#region [ Consultas ]

		ObservableCollection<Usuarios> GetAll();

		Usuarios GetOne(int ID_USUARIOS);

        #endregion

        #region [ Metodos ]

        bool Save(ref Usuarios item);

		bool Delete(ref Usuarios item);

		bool Save(ref ObservableCollection<Usuarios> items);

		#endregion
	}
}

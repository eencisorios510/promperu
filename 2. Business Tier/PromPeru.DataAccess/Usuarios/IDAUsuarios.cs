using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.DataAccess
{
	public partial interface IDAUsuarios
	{
		#region [ Consultas ]

		ObservableCollection<Usuarios> GetAll();

		Usuarios GetOne(Int32 ID_USUARIOS);
        #endregion

        #region [ Metodos ]

        bool Save(ref Usuarios item);

		bool Delete(ref Usuarios item);

		#endregion
	}
}

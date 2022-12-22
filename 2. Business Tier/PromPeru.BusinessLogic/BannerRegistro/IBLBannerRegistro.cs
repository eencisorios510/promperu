using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLBannerRegistro
	{
		#region [ Consultas ]

		ObservableCollection<BannerRegistro> GetAll();

		BannerRegistro GetOne(Int32 ID_BANNER_REGISTRO);

		#endregion

		#region [ Metodos ]

		bool Save(ref BannerRegistro item);

		bool Delete(ref BannerRegistro item);

		bool Save(ref ObservableCollection<BannerRegistro> items);

		#endregion
	}
}

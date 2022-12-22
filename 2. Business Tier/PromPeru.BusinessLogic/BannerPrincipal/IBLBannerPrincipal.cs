using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLBannerPrincipal
	{
		#region [ Consultas ]

		ObservableCollection<BannerPrincipal> GetAll();

		BannerPrincipal GetOne(Int32 ID_BANNER_PRINCIPAL);

		#endregion

		#region [ Metodos ]

		bool Save(ref BannerPrincipal item);

		bool Delete(ref BannerPrincipal item);

		bool Save(ref ObservableCollection<BannerPrincipal> items);

		#endregion
	}
}

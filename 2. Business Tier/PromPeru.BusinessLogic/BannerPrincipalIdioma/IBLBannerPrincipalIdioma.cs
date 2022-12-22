using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using PromPeru.Entities;

namespace PromPeru.BusinessLogic
{
	public partial interface IBLBannerPrincipalIdioma
	{
		#region [ Consultas ]

		ObservableCollection<BannerPrincipalIdioma> GetAll();

		BannerPrincipalIdioma GetOne(Int32 BANNER_PRINCIPAL_IDIOMA);

		#endregion

		#region [ Metodos ]

		bool Save(ref BannerPrincipalIdioma item);

		bool Delete(ref BannerPrincipalIdioma item);

		bool Save(ref ObservableCollection<BannerPrincipalIdioma> items);

		#endregion
	}
}

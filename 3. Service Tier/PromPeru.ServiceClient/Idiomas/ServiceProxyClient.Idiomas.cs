using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Unity;

using PromPeru.BusinessLogic;
using PromPeru.Entities;

namespace PromPeru
{
	public partial class ServiceProxyClient : IServiceProxyClient
	{

		#region [ Propiedades ]

		[Dependency]
		public IBLIdiomas BL_Idiomas { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLIdiomas BL_Idiomas)
		{
			this.BL_Idiomas = BL_Idiomas;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Idiomas> GetAllIdiomas()
		{
			try
			{
				return this.BL_Idiomas.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Idiomas GetOneIdioma(Int32 ID_IDIOMAS)
		{
			try
			{
				return this.BL_Idiomas.GetOne(ID_IDIOMAS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveIdioma(ref Idiomas item)
		{
			try
			{
				return this.BL_Idiomas.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteIdioma(ref Idiomas item)
		{
			try
			{
				return this.BL_Idiomas.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveIdiomas(ref ObservableCollection<Idiomas> items)
		{
			try
			{
				return this.BL_Idiomas.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

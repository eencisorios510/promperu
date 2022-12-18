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
		public IBLPaises BL_Paises { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLPaises BL_Paises)
		{
			this.BL_Paises = BL_Paises;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Paises> GetAllPaiss()
		{
			try
			{
				return this.BL_Paises.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Paises GetOnePais(Int32 ID_PAISES)
		{
			try
			{
				return this.BL_Paises.GetOne(ID_PAISES);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SavePais(ref Paises item)
		{
			try
			{
				return this.BL_Paises.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeletePais(ref Paises item)
		{
			try
			{
				return this.BL_Paises.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SavePaiss(ref ObservableCollection<Paises> items)
		{
			try
			{
				return this.BL_Paises.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

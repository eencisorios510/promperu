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
		public IBLProvincias BL_Provincias { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLProvincias BL_Provincias)
		{
			this.BL_Provincias = BL_Provincias;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Provincias> GetAllProvincias()
		{
			try
			{
				return this.BL_Provincias.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Provincias GetOneProvincia(Int32 ID_PROVINCIAS)
		{
			try
			{
				return this.BL_Provincias.GetOne(ID_PROVINCIAS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveProvincia(ref Provincias item)
		{
			try
			{
				return this.BL_Provincias.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteProvincia(ref Provincias item)
		{
			try
			{
				return this.BL_Provincias.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveProvincias(ref ObservableCollection<Provincias> items)
		{
			try
			{
				return this.BL_Provincias.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

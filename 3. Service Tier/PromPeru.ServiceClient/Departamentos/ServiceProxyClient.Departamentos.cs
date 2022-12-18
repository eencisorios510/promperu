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
		public IBLDepartamentos BL_Departamentos { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLDepartamentos BL_Departamentos)
		{
			this.BL_Departamentos = BL_Departamentos;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Departamentos> GetAllDepartamentos()
		{
			try
			{
				return this.BL_Departamentos.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Departamentos GetOneDepartamento(Int32 ID_DEPARTAMENTOS)
		{
			try
			{
				return this.BL_Departamentos.GetOne(ID_DEPARTAMENTOS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveDepartamento(ref Departamentos item)
		{
			try
			{
				return this.BL_Departamentos.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteDepartamento(ref Departamentos item)
		{
			try
			{
				return this.BL_Departamentos.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveDepartamentos(ref ObservableCollection<Departamentos> items)
		{
			try
			{
				return this.BL_Departamentos.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

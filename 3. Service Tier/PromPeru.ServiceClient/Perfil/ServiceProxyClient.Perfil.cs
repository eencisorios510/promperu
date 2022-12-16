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
		public IBLPerfil BL_Perfil { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLPerfil BL_Perfil)
		{
			this.BL_Perfil = BL_Perfil;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Perfil> GetAllPerfils()
		{
			try
			{
				return this.BL_Perfil.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Perfil GetOnePerfil(string TIPO)
		{
			try
			{
				return this.BL_Perfil.GetOne(TIPO);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SavePerfil(ref Perfil item)
		{
			try
			{
				return this.BL_Perfil.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeletePerfil(ref Perfil item)
		{
			try
			{
				return this.BL_Perfil.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SavePerfils(ref ObservableCollection<Perfil> items)
		{
			try
			{
				return this.BL_Perfil.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

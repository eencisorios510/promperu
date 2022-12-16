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
		public IBLUsuarios BL_Usuarios { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLUsuarios BL_Usuarios)
		{
			this.BL_Usuarios = BL_Usuarios;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Usuarios> GetAllUsuarios()
		{
			try
			{
				return this.BL_Usuarios.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Usuarios GetOneUsuario(int ID_USUARIOS)
		{
			try
			{
				return this.BL_Usuarios.GetOne(ID_USUARIOS);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveUsuario(ref Usuarios item)
		{
			try
			{
				return this.BL_Usuarios.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteUsuario(ref Usuarios item)
		{
			try
			{
				return this.BL_Usuarios.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveUsuarios(ref ObservableCollection<Usuarios> items)
		{
			try
			{
				return this.BL_Usuarios.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

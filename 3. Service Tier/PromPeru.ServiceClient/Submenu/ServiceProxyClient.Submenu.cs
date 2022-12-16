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
		public IBLSubmenu BL_Submenu { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLSubmenu BL_Submenu)
		{
			this.BL_Submenu = BL_Submenu;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Submenu> GetAllSubmenus()
		{
			try
			{
				return this.BL_Submenu.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Submenu GetOneSubmenu(decimal CODMENU)
		{
			try
			{
				return this.BL_Submenu.GetOne(CODMENU);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveSubmenu(ref Submenu item)
		{
			try
			{
				return this.BL_Submenu.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteSubmenu(ref Submenu item)
		{
			try
			{
				return this.BL_Submenu.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveSubmenus(ref ObservableCollection<Submenu> items)
		{
			try
			{
				return this.BL_Submenu.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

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
		public IBLMenu BL_Menu { get; set; }

		#endregion

		#region [ Constructor]

		public ServiceProxyClient(IBLMenu BL_Menu)
		{
			this.BL_Menu = BL_Menu;
		}

		#endregion

		#region [ Consultas ]

		public ObservableCollection<Menu> GetAllMenus()
		{
			try
			{
				return this.BL_Menu.GetAll();
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public Menu GetOneMenu(decimal CODMENU)
		{
			try
			{
				return this.BL_Menu.GetOne(CODMENU);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
		
		#region [ Metodos ]

		public bool SaveMenu(ref Menu item)
		{
			try
			{
				return this.BL_Menu.Save(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool DeleteMenu(ref Menu item)
		{
			try
			{
				return this.BL_Menu.Delete(ref item);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		public bool SaveMenus(ref ObservableCollection<Menu> items)
		{
			try
			{
				return this.BL_Menu.Save(ref items);
			}
			catch (Exception ex)
			{ throw ex; }
		}

		#endregion
	}
}

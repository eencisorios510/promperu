using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class Menu
	{
		#region [ Variables ]

		private decimal m_codmenu;
		private string m_descmenu;
		private string m_icono;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase Menu.
		/// </summary>
		public Menu()
		{ }

		#endregion

		#region [ Propiedades ]

				/// <summary>
		/// Gets or sets el valor de: CODMENU.
		/// </summary>
		public decimal CODMENU
		{
			get { return m_codmenu; }
			set
			{
				if (m_codmenu != value)
				{
					m_codmenu = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: DESCMENU.
		/// </summary>
		public string DESCMENU
		{
			get { return m_descmenu; }
			set
			{
				if (m_descmenu != value)
				{
					m_descmenu = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ICONOV4.
		/// </summary>
		public string ICONO
		{
			get { return m_icono; }
			set
			{
				if (m_icono != value)
				{
					m_icono = value;
				}
			}
		}


		#endregion

		#region [ Instance Entity ]
		public InstanceEntity m_instance;

		/// <summary>
		/// Gets or sets el valor de: InstanceEntity.
		/// </summary>
		public InstanceEntity Instance
		{
			get { return m_instance; }
			set { m_instance = value; }
		}

		#endregion
	}
}

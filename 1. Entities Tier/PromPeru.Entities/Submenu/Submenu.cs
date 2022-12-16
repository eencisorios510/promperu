using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class Submenu
	{
		#region [ Variables ]

		private decimal m_codmenu;
		private decimal m_codsubmenu;
		private string m_link;
		private string m_icono;
		private string m_descripcion;
		private string m_activo;
		private string m_permiso;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase Submenu.
		/// </summary>
		public Submenu()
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
		/// Gets or sets el valor de: CODSUBMENU.
		/// </summary>
		public decimal CODSUBMENU
		{
			get { return m_codsubmenu; }
			set
			{
				if (m_codsubmenu != value)
				{
					m_codsubmenu = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: LINK.
		/// </summary>
		public string LINK
		{
			get { return m_link; }
			set
			{
				if (m_link != value)
				{
					m_link = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ICONO.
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
		/// <summary>
		/// Gets or sets el valor de: DESCRIPCION.
		/// </summary>
		public string DESCRIPCION
		{
			get { return m_descripcion; }
			set
			{
				if (m_descripcion != value)
				{
					m_descripcion = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ACTIVO.
		/// </summary>
		public string ACTIVO
		{
			get { return m_activo; }
			set
			{
				if (m_activo != value)
				{
					m_activo = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: PERMISO.
		/// </summary>
		public string PERMISO
		{
			get { return m_permiso; }
			set
			{
				if (m_permiso != value)
				{
					m_permiso = value;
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

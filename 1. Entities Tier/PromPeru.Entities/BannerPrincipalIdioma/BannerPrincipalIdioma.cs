using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class BannerPrincipalIdioma
	{
		#region [ Variables ]

		private Int32 m_banner_principal_idioma;
		private Int32 m_id_banner_principal;
		private Int32 m_id_idiomas;
		private string m_descripcion;
		private string m_usrmod;
		private string m_fechamod;
		private string m_horamod;
		private string m_fecregistro;
		private string m_horaregistro;
		private string m_usrregistro;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase BannerPrincipalIdioma.
		/// </summary>
		public BannerPrincipalIdioma()
		{ }

		#endregion

		#region [ Propiedades ]

				/// <summary>
		/// Gets or sets el valor de: BANNER_PRINCIPAL_IDIOMA.
		/// </summary>
		public Int32 BANNER_PRINCIPAL_IDIOMA
		{
			get { return m_banner_principal_idioma; }
			set
			{
				if (m_banner_principal_idioma != value)
				{
					m_banner_principal_idioma = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_BANNER_PRINCIPAL.
		/// </summary>
		public Int32 ID_BANNER_PRINCIPAL
		{
			get { return m_id_banner_principal; }
			set
			{
				if (m_id_banner_principal != value)
				{
					m_id_banner_principal = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_IDIOMAS.
		/// </summary>
		public Int32 ID_IDIOMAS
		{
			get { return m_id_idiomas; }
			set
			{
				if (m_id_idiomas != value)
				{
					m_id_idiomas = value;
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
		/// Gets or sets el valor de: USRMOD.
		/// </summary>
		public string USRMOD
		{
			get { return m_usrmod; }
			set
			{
				if (m_usrmod != value)
				{
					m_usrmod = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: FECHAMOD.
		/// </summary>
		public string FECHAMOD
		{
			get { return m_fechamod; }
			set
			{
				if (m_fechamod != value)
				{
					m_fechamod = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: HORAMOD.
		/// </summary>
		public string HORAMOD
		{
			get { return m_horamod; }
			set
			{
				if (m_horamod != value)
				{
					m_horamod = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: FECREGISTRO.
		/// </summary>
		public string FECREGISTRO
		{
			get { return m_fecregistro; }
			set
			{
				if (m_fecregistro != value)
				{
					m_fecregistro = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: HORAREGISTRO.
		/// </summary>
		public string HORAREGISTRO
		{
			get { return m_horaregistro; }
			set
			{
				if (m_horaregistro != value)
				{
					m_horaregistro = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: USRREGISTRO.
		/// </summary>
		public string USRREGISTRO
		{
			get { return m_usrregistro; }
			set
			{
				if (m_usrregistro != value)
				{
					m_usrregistro = value;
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class Traduccion
	{
		#region [ Variables ]

		private Int32 m_id_traduccion;
		private Int32 m_id_idiomas;
		private string m_titulo;
		private string m_subtitulo;
		private string m_campo_busqueda;
		private string m_boton_busqueda;
		private string m_resultado_busqueda;
		private string m_nohay_resultados;
		private string m_titulo_sugerencias;
		private string m_usrmod;
		private string m_fechamod;
		private string m_horamod;
		private string m_fecregistro;
		private string m_horaregistro;
		private string m_usrregistro;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase Traduccion.
		/// </summary>
		public Traduccion()
		{ }

		#endregion

		#region [ Propiedades ]

				/// <summary>
		/// Gets or sets el valor de: ID_TRADUCCION.
		/// </summary>
		public Int32 ID_TRADUCCION
		{
			get { return m_id_traduccion; }
			set
			{
				if (m_id_traduccion != value)
				{
					m_id_traduccion = value;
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
		/// Gets or sets el valor de: TITULO.
		/// </summary>
		public string TITULO
		{
			get { return m_titulo; }
			set
			{
				if (m_titulo != value)
				{
					m_titulo = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: SUBTITULO.
		/// </summary>
		public string SUBTITULO
		{
			get { return m_subtitulo; }
			set
			{
				if (m_subtitulo != value)
				{
					m_subtitulo = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: CAMPO_BUSQUEDA.
		/// </summary>
		public string CAMPO_BUSQUEDA
		{
			get { return m_campo_busqueda; }
			set
			{
				if (m_campo_busqueda != value)
				{
					m_campo_busqueda = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: BOTON_BUSQUEDA.
		/// </summary>
		public string BOTON_BUSQUEDA
		{
			get { return m_boton_busqueda; }
			set
			{
				if (m_boton_busqueda != value)
				{
					m_boton_busqueda = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: RESULTADO_BUSQUEDA.
		/// </summary>
		public string RESULTADO_BUSQUEDA
		{
			get { return m_resultado_busqueda; }
			set
			{
				if (m_resultado_busqueda != value)
				{
					m_resultado_busqueda = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: NOHAY_RESULTADOS.
		/// </summary>
		public string NOHAY_RESULTADOS
		{
			get { return m_nohay_resultados; }
			set
			{
				if (m_nohay_resultados != value)
				{
					m_nohay_resultados = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: TITULO_SUGERENCIAS.
		/// </summary>
		public string TITULO_SUGERENCIAS
		{
			get { return m_titulo_sugerencias; }
			set
			{
				if (m_titulo_sugerencias != value)
				{
					m_titulo_sugerencias = value;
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class Licenciatarios
	{
		#region [ Variables ]

		private Int32 m_id_licenciatarios;
		private Int32 m_id_giros;
		private Int32 m_id_tipousos;
		private Int32 m_id_ambitos;
		private Int32 m_id_caducadas;
		private Int32 m_id_paises;
		private Int32 m_id_departamentos;
		private Int32 m_id_provincias;
		private string m_nro_licencia;
		private string m_nombre_licenciatario;
		private string m_nro_documento;
		private string m_marca_solicitada;
		private string m_aplicar_en;
		private string m_vigencia;
		private string m_licencia;
		private string m_anio;
		private string m_nro_comite;
		private bool? m_renovacion;
		private string m_domicilio;
		private string m_codigo_postal1;
		private string m_nro_telefono1;
		private string m_codigo_postal2;
		private string m_nro_telefono2;
		private string m_email;
		private string m_pagina_web;
		private string m_rs_facebook;
		private string m_rs_twitter;
		private string m_rs_instagram;
		private string m_rs_youtube;
		private string m_rs_linkedin;
		private string m_usrmod;
		private string m_fechamod;
		private string m_horamod;
		private string m_fecregistro;
		private string m_horaregistro;
		private string m_usrregistro;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase Licenciatarios.
		/// </summary>
		public Licenciatarios()
		{ }

		#endregion

		#region [ Propiedades ]

				/// <summary>
		/// Gets or sets el valor de: ID_LICENCIATARIOS.
		/// </summary>
		public Int32 ID_LICENCIATARIOS
		{
			get { return m_id_licenciatarios; }
			set
			{
				if (m_id_licenciatarios != value)
				{
					m_id_licenciatarios = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_GIROS.
		/// </summary>
		public Int32 ID_GIROS
		{
			get { return m_id_giros; }
			set
			{
				if (m_id_giros != value)
				{
					m_id_giros = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_TIPOUSOS.
		/// </summary>
		public Int32 ID_TIPOUSOS
		{
			get { return m_id_tipousos; }
			set
			{
				if (m_id_tipousos != value)
				{
					m_id_tipousos = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_AMBITOS.
		/// </summary>
		public Int32 ID_AMBITOS
		{
			get { return m_id_ambitos; }
			set
			{
				if (m_id_ambitos != value)
				{
					m_id_ambitos = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_CADUCADAS.
		/// </summary>
		public Int32 ID_CADUCADAS
		{
			get { return m_id_caducadas; }
			set
			{
				if (m_id_caducadas != value)
				{
					m_id_caducadas = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_PAISES.
		/// </summary>
		public Int32 ID_PAISES
		{
			get { return m_id_paises; }
			set
			{
				if (m_id_paises != value)
				{
					m_id_paises = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_DEPARTAMENTOS.
		/// </summary>
		public Int32 ID_DEPARTAMENTOS
		{
			get { return m_id_departamentos; }
			set
			{
				if (m_id_departamentos != value)
				{
					m_id_departamentos = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ID_PROVINCIAS.
		/// </summary>
		public Int32 ID_PROVINCIAS
		{
			get { return m_id_provincias; }
			set
			{
				if (m_id_provincias != value)
				{
					m_id_provincias = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: NRO_LICENCIA.
		/// </summary>
		public string NRO_LICENCIA
		{
			get { return m_nro_licencia; }
			set
			{
				if (m_nro_licencia != value)
				{
					m_nro_licencia = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: NOMBRE_LICENCIATARIO.
		/// </summary>
		public string NOMBRE_LICENCIATARIO
		{
			get { return m_nombre_licenciatario; }
			set
			{
				if (m_nombre_licenciatario != value)
				{
					m_nombre_licenciatario = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: NRO_DOCUMENTO.
		/// </summary>
		public string NRO_DOCUMENTO
		{
			get { return m_nro_documento; }
			set
			{
				if (m_nro_documento != value)
				{
					m_nro_documento = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: MARCA_SOLICITADA.
		/// </summary>
		public string MARCA_SOLICITADA
		{
			get { return m_marca_solicitada; }
			set
			{
				if (m_marca_solicitada != value)
				{
					m_marca_solicitada = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: APLICAR_EN.
		/// </summary>
		public string APLICAR_EN
		{
			get { return m_aplicar_en; }
			set
			{
				if (m_aplicar_en != value)
				{
					m_aplicar_en = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: VIGENCIA.
		/// </summary>
		public string VIGENCIA
		{
			get { return m_vigencia; }
			set
			{
				if (m_vigencia != value)
				{
					m_vigencia = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: LICENCIA.
		/// </summary>
		public string LICENCIA
		{
			get { return m_licencia; }
			set
			{
				if (m_licencia != value)
				{
					m_licencia = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ANIO.
		/// </summary>
		public string ANIO
		{
			get { return m_anio; }
			set
			{
				if (m_anio != value)
				{
					m_anio = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: NRO_COMITE.
		/// </summary>
		public string NRO_COMITE
		{
			get { return m_nro_comite; }
			set
			{
				if (m_nro_comite != value)
				{
					m_nro_comite = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: RENOVACION.
		/// </summary>
		public bool? RENOVACION
		{
			get { return m_renovacion; }
			set
			{
				if (m_renovacion != value)
				{
					m_renovacion = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: DOMICILIO.
		/// </summary>
		public string DOMICILIO
		{
			get { return m_domicilio; }
			set
			{
				if (m_domicilio != value)
				{
					m_domicilio = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: CODIGO_POSTAL1.
		/// </summary>
		public string CODIGO_POSTAL1
		{
			get { return m_codigo_postal1; }
			set
			{
				if (m_codigo_postal1 != value)
				{
					m_codigo_postal1 = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: NRO_TELEFONO1.
		/// </summary>
		public string NRO_TELEFONO1
		{
			get { return m_nro_telefono1; }
			set
			{
				if (m_nro_telefono1 != value)
				{
					m_nro_telefono1 = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: CODIGO_POSTAL2.
		/// </summary>
		public string CODIGO_POSTAL2
		{
			get { return m_codigo_postal2; }
			set
			{
				if (m_codigo_postal2 != value)
				{
					m_codigo_postal2 = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: NRO_TELEFONO2.
		/// </summary>
		public string NRO_TELEFONO2
		{
			get { return m_nro_telefono2; }
			set
			{
				if (m_nro_telefono2 != value)
				{
					m_nro_telefono2 = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: EMAIL.
		/// </summary>
		public string EMAIL
		{
			get { return m_email; }
			set
			{
				if (m_email != value)
				{
					m_email = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: PAGINA_WEB.
		/// </summary>
		public string PAGINA_WEB
		{
			get { return m_pagina_web; }
			set
			{
				if (m_pagina_web != value)
				{
					m_pagina_web = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: RS_FACEBOOK.
		/// </summary>
		public string RS_FACEBOOK
		{
			get { return m_rs_facebook; }
			set
			{
				if (m_rs_facebook != value)
				{
					m_rs_facebook = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: RS_TWITTER.
		/// </summary>
		public string RS_TWITTER
		{
			get { return m_rs_twitter; }
			set
			{
				if (m_rs_twitter != value)
				{
					m_rs_twitter = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: RS_INSTAGRAM.
		/// </summary>
		public string RS_INSTAGRAM
		{
			get { return m_rs_instagram; }
			set
			{
				if (m_rs_instagram != value)
				{
					m_rs_instagram = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: RS_YOUTUBE.
		/// </summary>
		public string RS_YOUTUBE
		{
			get { return m_rs_youtube; }
			set
			{
				if (m_rs_youtube != value)
				{
					m_rs_youtube = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: RS_LINKEDIN.
		/// </summary>
		public string RS_LINKEDIN
		{
			get { return m_rs_linkedin; }
			set
			{
				if (m_rs_linkedin != value)
				{
					m_rs_linkedin = value;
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

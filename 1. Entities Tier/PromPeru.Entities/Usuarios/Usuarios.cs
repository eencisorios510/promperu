using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class Usuarios
	{
		#region [ Variables ]

		private Int32 m_id_usuarios;
		private string m_email;
		private string m_clave;
		private string m_tipo;
		private string m_nombres;
		private string m_apellidos;
		private string m_activo;
		private string m_fechavence;
		private DateTime? m_ultimo_acceso;
		private Int32? m_intentos;
		private string m_usrmod;
		private string m_fechamod;
		private string m_horamod;
		private string m_fecregistro;
		private string m_horaregistro;
		private string m_usrregistro;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase Usuarios.
		/// </summary>
		public Usuarios()
		{ }

		#endregion

		#region [ Propiedades ]

				/// <summary>
		/// Gets or sets el valor de: ID_USUARIOS.
		/// </summary>
		public Int32 ID_USUARIOS
		{
			get { return m_id_usuarios; }
			set
			{
				if (m_id_usuarios != value)
				{
					m_id_usuarios = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: EMAIL.
		/// </summary>
		[Display(Name = "Correo electrónico")]
		[Required(ErrorMessage = "El Email es requerido.")]
		[RegularExpression(@"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*",
			ErrorMessage = "Dirección de Correo electrónico incorrecta.")]
		[StringLength(50, ErrorMessage = "Longitud máxima 50")]
		[DataType(System.ComponentModel.DataAnnotations.DataType.EmailAddress)]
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
		/// Gets or sets el valor de: CLAVE.
		/// </summary>
		[Display(Name = "Contraseña")]
		[Required(ErrorMessage = "La Contraseña es requerida.")]
		[StringLength(50, ErrorMessage = "Longitud entre 2 y 50 caracteres.", MinimumLength = 2)]
		[DataType(System.ComponentModel.DataAnnotations.DataType.Password)]
		public string CLAVE
		{
			get { return m_clave; }
			set
			{
				if (m_clave != value)
				{
					m_clave = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: TIPO.
		/// </summary>
		public string TIPO
		{
			get { return m_tipo; }
			set
			{
				if (m_tipo != value)
				{
					m_tipo = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: NOMBRES.
		/// </summary>
		public string NOMBRES
		{
			get { return m_nombres; }
			set
			{
				if (m_nombres != value)
				{
					m_nombres = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: APELLIDOS.
		/// </summary>
		public string APELLIDOS
		{
			get { return m_apellidos; }
			set
			{
				if (m_apellidos != value)
				{
					m_apellidos = value;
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
		/// Gets or sets el valor de: FECHAVENCE.
		/// </summary>
		public string FECHAVENCE
		{
			get { return m_fechavence; }
			set
			{
				if (m_fechavence != value)
				{
					m_fechavence = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: ULTIMO_ACCESO.
		/// </summary>
		public DateTime? ULTIMO_ACCESO
		{
			get { return m_ultimo_acceso; }
			set
			{
				if (m_ultimo_acceso != value)
				{
					m_ultimo_acceso = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: INTENTOS.
		/// </summary>
		public Int32? INTENTOS
		{
			get { return m_intentos; }
			set
			{
				if (m_intentos != value)
				{
					m_intentos = value;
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

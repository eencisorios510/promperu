using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class Configuracion
	{
		#region [ Variables ]

		private Int32 m_id_configuracion;
		private string m_cod_configuracion;
		private string m_dsc_configuracion;
		private Int32? m_valor_configuracion;
		private string m_valor2_configuracion;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase Configuracion.
		/// </summary>
		public Configuracion()
		{ }

		#endregion

		#region [ Propiedades ]

				/// <summary>
		/// Gets or sets el valor de: ID_CONFIGURACION.
		/// </summary>
		public Int32 ID_CONFIGURACION
		{
			get { return m_id_configuracion; }
			set
			{
				if (m_id_configuracion != value)
				{
					m_id_configuracion = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: COD_CONFIGURACION.
		/// </summary>
		public string COD_CONFIGURACION
		{
			get { return m_cod_configuracion; }
			set
			{
				if (m_cod_configuracion != value)
				{
					m_cod_configuracion = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: DSC_CONFIGURACION.
		/// </summary>
		public string DSC_CONFIGURACION
		{
			get { return m_dsc_configuracion; }
			set
			{
				if (m_dsc_configuracion != value)
				{
					m_dsc_configuracion = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: VALOR_CONFIGURACION.
		/// </summary>
		public Int32? VALOR_CONFIGURACION
		{
			get { return m_valor_configuracion; }
			set
			{
				if (m_valor_configuracion != value)
				{
					m_valor_configuracion = value;
				}
			}
		}
		/// <summary>
		/// Gets or sets el valor de: VALOR2_CONFIGURACION.
		/// </summary>
		public string VALOR2_CONFIGURACION
		{
			get { return m_valor2_configuracion; }
			set
			{
				if (m_valor2_configuracion != value)
				{
					m_valor2_configuracion = value;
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

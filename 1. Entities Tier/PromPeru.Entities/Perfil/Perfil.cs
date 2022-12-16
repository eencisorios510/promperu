using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class Perfil
	{
		#region [ Variables ]

		private string m_tipo;
		private decimal m_codmenu;
		private decimal m_codsubmenu;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase Perfil.
		/// </summary>
		public Perfil()
		{ }

		#endregion

		#region [ Propiedades ]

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

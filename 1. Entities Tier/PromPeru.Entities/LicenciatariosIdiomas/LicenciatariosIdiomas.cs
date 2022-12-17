using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{
	[Serializable()]
	public partial class LicenciatariosIdiomas
	{
		#region [ Variables ]

		private Int32 m_id_licenciatarios_idiomas;
		private Int32 m_id_licenciatarios;
		private Int32 m_id_idiomas;
		private string m_descripcion;
		

		#endregion

		#region [ Constructores ]
		/// <summary>
		/// Inicializar una nueva instancia de la clase LicenciatariosIdiomas.
		/// </summary>
		public LicenciatariosIdiomas()
		{ }

		#endregion

		#region [ Propiedades ]

				/// <summary>
		/// Gets or sets el valor de: ID_LICENCIATARIOS_IDIOMAS.
		/// </summary>
		public Int32 ID_LICENCIATARIOS_IDIOMAS
		{
			get { return m_id_licenciatarios_idiomas; }
			set
			{
				if (m_id_licenciatarios_idiomas != value)
				{
					m_id_licenciatarios_idiomas = value;
				}
			}
		}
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

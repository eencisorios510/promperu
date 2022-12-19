using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{

	public partial class LicenciatariosIdiomas
	{
		#region [ Variables ]

		#endregion

		#region [ Propiedades ]
		public string DESC_IDIOMA { get; set; }
		public ObservableCollection<LicenciatariosIdiomas> ListDescricionIdioma { get; set; }
        public ObservableCollection<Idiomas> ListIdiomas { get; set; }
        
        #endregion
    }
}
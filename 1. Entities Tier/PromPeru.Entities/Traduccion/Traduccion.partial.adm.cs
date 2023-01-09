using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{

	public partial class Traduccion
	{
        #region [ Variables ]

        #endregion

        #region [ Propiedades ]
        public int START { get; set; }
        public int LENGTH { get; set; }
        public string COLUMN { get; set; }
        public string DIRECTION { get; set; }
        public int COUNT { get; set; }
        public string COL1 { get; set; }
        public string COL2 { get; set; }
        public string COL3 { get; set; }
        public string COL4 { get; set; }
        public string COL5 { get; set; }
        public string COL6 { get; set; }
        //public string ID_TRADUCCION_E
        //{
        //    get { return Utils.Encrypt(ID_TRADUCCION); }
        //}
        public string USUARIO { get; set; }
        public string FULLLICENCIATARIO { get; set; }
        public string DESC_IDIOMA { get; set; }
        public ObservableCollection<Idiomas> ListIdiomas { get; set; }
        #endregion
    }
}
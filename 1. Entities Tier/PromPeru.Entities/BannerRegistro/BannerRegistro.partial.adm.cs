using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{

	public partial class BannerRegistro
	{
        #region [ Variables ]
        public int START { get; set; }
        public int LENGTH { get; set; }
        public string COLUMN { get; set; }
        public string DIRECTION { get; set; }
        public int COUNT { get; set; }
        public int COL1 { get; set; }
        public string COL2 { get; set; }
        public string COL3 { get; set; }
        public string COL4 { get; set; }
        //public string ID_BANNER_REGISTRO_E
        //{
        //    get { return Utils.Encrypt(ID_BANNER_REGISTRO); }
        //}
        public string USUARIO { get; set; }
        public string DESC_IDIOMA { get; set; }
        public string HABILITADO { get; set; }
        #endregion

        #region [ Propiedades ]
        public ObservableCollection<Idiomas> ListIdiomas { get; set; }
        #endregion
    }
}
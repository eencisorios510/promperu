using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{

	public partial class Licenciatarios
	{
        #region [ Variables ]
        public int START { get; set; }
        public int LENGTH { get; set; }
        public string COLUMN { get; set; }
        public string DIRECTION { get; set; }
        public int COUNT { get; set; }
        public string COL1 { get; set; }
        public string COL2 { get; set; }
        public int COL3 { get; set; }
        public int COL4 { get; set; }
        public int COL5 { get; set; }
        public bool COL6 { get; set; }
        public bool COL7 { get; set; }
        public string ID_LICENCIATARIOS_E
        {
            get { return Utils.Encrypt(ID_LICENCIATARIOS); }
        }

        public string USUARIO { get; set; }
        public string DESC_GIRO { get; set; }
        public string DESC_TIPOUSO { get; set; }
        public string DESC_CADUCAD { get; set; }
        public string FULLLICENCIATARIO { get; set; }
        #endregion

        #region [ Propiedades ]

        #endregion
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{

	public partial class Usuarios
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
        public string ID_USUARIOS_E
        {
            get { return Utils.Encriptar(Convert.ToString(ID_USUARIOS)); }
        }
        public string CAPTCHA { get; set; }
		public string USUARIO { get; set; }
        public string CONFIRCLAVE { get; set; }
        #endregion
    }
}
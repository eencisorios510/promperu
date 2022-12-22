using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromPeru.Entities
{

	public partial class BannerPrincipal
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
        public string ID_BANNER_PRINCIPAL_E
        {
            get { return Utils.Encrypt(ID_BANNER_PRINCIPAL); }
        }
        public string USUARIO { get; set; }
        #endregion
    }
}
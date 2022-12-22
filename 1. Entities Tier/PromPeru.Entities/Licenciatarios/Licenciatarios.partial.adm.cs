using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        public string COL3 { get; set; }
        public int COL4 { get; set; }
        public string COL5 { get; set; }
        public string COL6 { get; set; }
        public int COL7 { get; set; }
        public int COL8 { get; set; }
        public string ID_LICENCIATARIOS_E
        {
            get { return Utils.Encrypt(ID_LICENCIATARIOS); }
        }

        public string USUARIO { get; set; }
        public string DESC_GIRO { get; set; }
        public string DESC_TIPOUSO { get; set; }
        public string DESC_CADUCAD { get; set; }
        public string DESC_RENOVACION { get; set; }
        public string DESC_PAIS { get; set; }
        public string VIGENCIA_EDIT { get; set; }
        public ObservableCollection<Departamentos> ListDepartamentos { get; set; }
        public ObservableCollection<Provincias> ListProvincias { get; set; }
        public ObservableCollection<Paises> ListPaises{ get; set; }
        public ObservableCollection<Giros> ListGiros { get; set; }

        public string COL5_BD
        {
            get
            {
                return Utils.Fec_User(COL5, Utils.Formato_Fecha.BaseDatos);
            }
        }

        public string VIGENCIA_G
        {
            get
            {
                return Utils.Fec_User(VIGENCIA, Utils.Formato_Fecha.Guion);
            }
        }
        public string VIGENCIA_EDIT_BD
        {
            get
            {
                return Utils.Fec_User(VIGENCIA_EDIT, Utils.Formato_Fecha.BaseDatos);
            }
        }
        public string ARCHIVO_LOGO { get; set; }
        public ObservableCollection<Licenciatarios> ListLicenciatarioInicio { get; set; }
        #endregion

        #region [ Propiedades ]

        #endregion
    }
}
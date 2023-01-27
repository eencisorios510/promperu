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
        public string COL7 { get; set; }
        public int COL8 { get; set; }
        public int COL9 { get; set; }
        public int COL10 { get; set; }
        public string COL11 { get; set; }
        public string COL12 { get; set; }
        public string COL13 { get; set; }
        public string COL14 { get; set; }
        public string COL15 { get; set; }
        public string COL16 { get; set; }
        public string COL17 { get; set; }
        public string COL18 { get; set; }
        public string COL19 { get; set; }
        public int COL20 { get; set; }
        public int COL21 { get; set; }
        public string COL22 { get; set; }
        //public string ID_LICENCIATARIOS_E
        //{
        //    get { return Utils.Encrypt(ID_LICENCIATARIOS); }
        //}
        public int LIC_CADUCADAS { get; set; }
        public int LIC_VIGENTES { get; set; }
        public string USUARIO { get; set; }
        public string DESC_GIRO { get; set; }
        public string DESC_TIPOUSO { get; set; }
        public string DESC_CADUCAD { get; set; }
        public string DESC_RENOVACION { get; set; }
        public string DESC_PAIS { get; set; }
        public string DESC_DEPA { get; set; }
        public string VIGENCIA_EDIT { get; set; }
        public string DESCRIPCION { get; set; }
        public ObservableCollection<Departamentos> ListDepartamentos { get; set; }
        public ObservableCollection<Provincias> ListProvincias { get; set; }
        public ObservableCollection<Paises> ListPaises{ get; set; }
        public ObservableCollection<Giros> ListGiros { get; set; }
        public ObservableCollection<Idiomas> ListIdiomas { get; set; }
        public List<Licenciatarios> ListLicenciatariosTePuedeInteresar { get; set; }
        public string COL16_BD
        {
            get
            {
                return Utils.Fec_User(COL16, Utils.Formato_Fecha.BaseDatos);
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
        public bool EXIST_ARCHIVO { get; set; }
        public string Titulo { get; set; }

        public int RANGO_FECHA_INVALIDO { get; set; }
        public int NRO_DOCUMENTO_INVALIDO { get; set; }
        public int VIGENCIA_INVALIDO { get; set; }
        public string VIGENCIA_ERR { get; set; }
        public string DOC_PROCESADO_ERR { get; set; }
        public string NRO_DOCUMENTOL_ERR { get; set; }
        public int NRO_DOCUMENTO_VACIO { get; set; }
        public int REPETIDO { get; set; }
        public int INSERCION_OK { get; set; }
        public int REGISTROS_INGRESADOS { get; set; }
        public int REGISTROS_INVALIDOS { get; set; }
        public int REGISTROS_REPETIDOS { get; set; }
        public int REGISTROS_LEIDOS { get; set; }
        public string ACCION { get; set; }
        public bool FLG_ART11 { get; set; }
        public ObservableCollection<Licenciatarios> ListLicenciatarioInicio { get; set; }
        public ObservableCollection<LicenciatariosIdiomas> ListLicenciatarioIdioma { get; set; }

        #endregion

        #region [ Propiedades ]

        #endregion
    }
}
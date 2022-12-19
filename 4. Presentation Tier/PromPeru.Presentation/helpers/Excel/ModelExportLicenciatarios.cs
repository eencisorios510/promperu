using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using static PromPeru.Presentation.helpers.Excel.AtributosExportacionExcel;

namespace PromPeru.Presentation.helpers.Excel
{
    public class ModelExportLicenciatarios
    {
        [Export(Cabecera = "Numero Licencia", Orden = 1, Tamanio = 20)]
        public string NRO_LICENCIA { get; set; }
    }
}
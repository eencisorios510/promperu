using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace PromPeru.Presentation.helpers.Excel.CellStyleFactory
{
    public class CellStyleCentro : IEstilo 
    {
        XSSFCellStyle estilo;

        public CellStyleCentro() { }

        public void Set(XSSFWorkbook wb)
        {
            if (wb == null) throw new ArgumentNullException("El libro al que pertenece el estilo no puede estar vacío.","wb");

            estilo = (XSSFCellStyle)wb.CreateCellStyle();
            estilo.Alignment = HorizontalAlignment.Center;
        }

        public void Set(XSSFWorkbook wb, string alineamiento, string formato) { throw new Exception("Este estilo no implementa esta propiedad"); }

        public XSSFCellStyle Get()
        {
            return estilo;
        }

        public short GetIndex()
        {
            return estilo.Index;
        }
    }
}

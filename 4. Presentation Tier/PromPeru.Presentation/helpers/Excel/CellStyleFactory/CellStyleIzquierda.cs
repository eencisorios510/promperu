using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

namespace PromPeru.Presentation.helpers.Excel.CellStyleFactory
{
    public class CellStyleIzquierda : IEstilo
    {
        XSSFCellStyle estilo;

        public CellStyleIzquierda() { }

        public void Set(XSSFWorkbook wb)
        {
            if (wb == null) throw new ArgumentNullException("El libro al que pertenece el estilo no puede estar vacío.", "wb");

            estilo = (XSSFCellStyle)wb.CreateCellStyle();
            estilo.Alignment = HorizontalAlignment.Left;
        }

        public void Set(XSSFWorkbook wb, string alineamiento, string formato) { throw new Exception("Este estilo no implementa esta propiedad"); }

        public XSSFCellStyle Get()
        {
            if (estilo == null) throw new Exception("Aún no se ha invocado el método Set(wb).");

            return estilo;
        }

        public short GetIndex()
        {
            return estilo.Index;
        }
    }
}

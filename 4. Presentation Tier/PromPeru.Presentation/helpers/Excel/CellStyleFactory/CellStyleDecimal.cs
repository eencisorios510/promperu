using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace PromPeru.Presentation.helpers.Excel.CellStyleFactory
{
    public class CellStyleDecimal : IEstilo
    {
        XSSFCellStyle estilo;

        public CellStyleDecimal() { }

        public void Set(XSSFWorkbook wb)
        {
            if (wb == null) throw new ArgumentNullException("El libro al que pertenece el estilo no puede estar vacío.", "wb");

            XSSFDataFormat format = (XSSFDataFormat)wb.CreateDataFormat();
            estilo = (XSSFCellStyle)wb.CreateCellStyle();
            estilo.Alignment = HorizontalAlignment.Right;
            estilo.DataFormat = format.GetFormat("###,###,##0.00");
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

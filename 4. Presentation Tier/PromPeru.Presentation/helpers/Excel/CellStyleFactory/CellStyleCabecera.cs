using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace PromPeru.Presentation.helpers.Excel.CellStyleFactory
{
    public class CellStyleCabecera : IEstilo 
    {
        XSSFCellStyle estilo;

        public CellStyleCabecera() {}

        public void Set(XSSFWorkbook wb)
        {
            if (wb == null) throw new ArgumentNullException("wb", "El libro al que pertenece el estilo no puede estar vacío.");

            XSSFFont fuenteCabecera = (XSSFFont)wb.CreateFont();
            fuenteCabecera.Boldweight = (short)FontBoldWeight.Bold;

            estilo = (XSSFCellStyle)wb.CreateCellStyle();
            estilo.FillForegroundColor = IndexedColors.LightYellow.Index;
            estilo.FillPattern = FillPattern.SolidForeground;
            estilo.SetFont(fuenteCabecera);
            estilo.Alignment = HorizontalAlignment.Center;
            estilo.VerticalAlignment = VerticalAlignment.Center;
            estilo.WrapText = true;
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

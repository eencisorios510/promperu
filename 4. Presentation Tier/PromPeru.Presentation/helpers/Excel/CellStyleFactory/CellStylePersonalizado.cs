using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace PromPeru.Presentation.helpers.Excel.CellStyleFactory
{
    public class CellStylePersonalizado : IEstilo
    {
        XSSFCellStyle estilo;

        public CellStylePersonalizado() { }

        public void Set(XSSFWorkbook wb)
        {
            if (wb == null) throw new ArgumentNullException("El libro al que pertenece el estilo no puede estar vacío.", "wb");
        }

        public void Set(XSSFWorkbook wb, string alineamiento, string formato)
        {
            if (wb == null) throw new ArgumentNullException("El libro al que pertenece el estilo no puede estar vacío.", "wb");

            estilo = (XSSFCellStyle)wb.CreateCellStyle();
            switch (alineamiento)
            {
                case "Izquierda":
                    estilo.Alignment = HorizontalAlignment.Left;
                    break;
                case "Centro":
                    estilo.Alignment = HorizontalAlignment.Center;
                    break;
                case "Derecha":
                    estilo.Alignment = HorizontalAlignment.Right;
                    break;
                default:
                    estilo.Alignment = HorizontalAlignment.General;
                    break;
            }
            if (!string.IsNullOrEmpty(formato))
            {
                XSSFDataFormat format = (XSSFDataFormat)wb.CreateDataFormat();
                estilo.DataFormat = format.GetFormat(formato);
            }
        }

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

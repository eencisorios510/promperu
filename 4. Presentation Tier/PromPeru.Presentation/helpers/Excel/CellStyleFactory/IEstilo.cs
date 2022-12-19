using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace PromPeru.Presentation.helpers.Excel.CellStyleFactory
{
    interface IEstilo
    {
        void Set(XSSFWorkbook wb);
        void Set(XSSFWorkbook wb, string alineamiento, string formato);
        XSSFCellStyle Get();
        short GetIndex();
    }
}

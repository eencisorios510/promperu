namespace PromPeru.Presentation.helpers.Excel
{
    using System;
    using System.Linq;
    using System.Reflection;
    using System.IO;
    using System.Collections.Generic;
    using System.Diagnostics;
    using NPOI.XSSF.UserModel;
    using CellStyleFactory;
    using static AtributosExportacionExcel;

    public static class ExportacionExcel
    {
        #region Utilidades de Exportación

        private static List<Estilos> estilosHistoricos;

        private static XSSFCell celda;

        private static FabricaEstilos fabricaEstilos;

        public static MemoryStream Exportar<T>(IEnumerable<T> datos)
        {
            return Exportar<T>(datos, TipoExportacion.ExcelCabeceras);
        }

        public static MemoryStream Exportar<T>(IEnumerable<T> datos, TipoExportacion tipoExportacion)
        {
            return Exportar<T>(datos, tipoExportacion, null);
        }

        public static MemoryStream Exportar<T>(IEnumerable<T> datos, TipoExportacion tipoExportacion, string grupo)
        {
           
            Stopwatch sw = Stopwatch.StartNew();
            long totalMemoriaInicial = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1024;

           
            if (datos == null) throw new ArgumentException("No hay datos para exportar.", "datos");

            
            estilosHistoricos = new List<Estilos>();    

           
            string valorgrupo = string.IsNullOrWhiteSpace(grupo) ? ExportAttribute.GRUPO_DEFAULT : grupo;

            var workbook = CrearLibro<T>(datos, tipoExportacion, valorgrupo);

            var output = new MemoryStream();
            workbook.Write(output);

            
            long totalMemoriaFinal = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1024;
            GC.Collect();
            long totalMemoriaReducida = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1024;
            
            return output;
        }

        public static MemoryStream Exportar<T, U>(IEnumerable<T> datos, IEnumerable<U> totales)
        {
           
            if (datos == null) throw new ArgumentException("No hay datos para exportar.", "datos");
            return Exportar<T, U>(datos, totales, TipoExportacion.ExcelSimple, null);
        }

        public static MemoryStream Exportar<T, U>(IEnumerable<T> datos, IEnumerable<U> totales, TipoExportacion tipoExportacion, string grupo)
        {
           
            Stopwatch sw = Stopwatch.StartNew();
            long totalMemoriaInicial = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1024;

            
            estilosHistoricos = new List<Estilos>();

            
            if (datos == null) throw new ArgumentException("No hay datos para exportar.", "datos");

            
            string valorgrupo = string.IsNullOrWhiteSpace(grupo) ? ExportAttribute.GRUPO_DEFAULT : grupo;

            var workbook = CrearLibro<T>(datos, tipoExportacion, valorgrupo);
            workbook = AgregarDatos<U>(workbook, totales, tipoExportacion, valorgrupo);
            
            var output = new MemoryStream();
            workbook.Write(output);
            

            long totalMemoriaFinal = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1024;
            GC.Collect();
            long totalMemoriaReducida = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1024;
           
            return output;
        }

        private class ExportarColumnasInfo
        {
            public string Campo { get; set; }
            public PropertyInfo Propiedad { get; set; }
            public int Orden { get; set; }
            public int Tamanio { get; set; }
            public string Cabecera { get; set; }
            public string Formato { get; set; }
            public string Alineamiento { get; set; } 
            public string[] Grupo { get; set; }
        }

        private static List<ExportarColumnasInfo> LeerAtributos(Type tipoDTO)
        {
            
            var columnasExportar = new List<ExportarColumnasInfo>();

           
            foreach (var infoMiembro in tipoDTO.GetMembers())
            {
                
                if (infoMiembro.MemberType == MemberTypes.Property)
                {
                    var Campo = (PropertyInfo)infoMiembro;
                    var NombreClase = (infoMiembro).Name;

                    if (tipoDTO.GetProperty(NombreClase) != null)
                    {
                        
                        ExportAttribute Atributos = (ExportAttribute)tipoDTO.GetProperty(NombreClase).GetCustomAttributes(typeof(ExportAttribute), true).SingleOrDefault();

                        
                        if (Atributos != null)
                        {
                            if (Atributos.Cabecera != null)
                            {
                                columnasExportar.Add(
                                    new ExportarColumnasInfo()
                                    {
                                        Campo = NombreClase,
                                        Propiedad = Campo,
                                        Orden = Atributos.Orden,
                                        Tamanio = Atributos.Tamanio,
                                        Cabecera = Atributos.Cabecera,
                                        Formato = Atributos.Formato,
                                        Grupo = Atributos.Grupo,
                                        Alineamiento = Atributos.Alineamiento
                                    });
                            }
                        }

                    }
                }
            }
            return columnasExportar;
        }

        private static XSSFWorkbook CrearLibro<T>(IEnumerable<T> datos, TipoExportacion tipoExportacion, string grupo)
        {
            
            XSSFWorkbook workbook = new XSSFWorkbook();
            XSSFSheet sheet = (XSSFSheet)workbook.CreateSheet("Hoja 1");

            
            sheet.CreateFreezePane(0, 1, 0, 1);

            workbook = AgregarDatos<T>(workbook, datos, tipoExportacion, grupo);

            return workbook;
        }

        private static XSSFWorkbook AgregarDatos<T>(XSSFWorkbook wb, IEnumerable<T> datos, TipoExportacion tipoexportacion, string grupo)
        {
            
            XSSFSheet sheet = (XSSFSheet)wb.GetSheetAt(0);
            XSSFRow fila;
            XSSFCell celda;
            FabricaEstilos fabricaEstilos = new FabricaEstilos(estilosHistoricos);

            
            var ultimaFila = sheet.LastRowNum;
            ultimaFila = ultimaFila != 0 ? ultimaFila + 2 : 0;

            
            var columnasExportar = LeerAtributos(typeof(T));

           
            if (columnasExportar.Any())
            {
                
                if (ultimaFila == 0)
                {
                    foreach (var item in columnasExportar)
                    {
                        if (item.Grupo.Contains(grupo))
                        {
                            sheet.SetColumnWidth(item.Orden, item.Tamanio * 256);
                        }
                    }
                }

                
                fila = (XSSFRow)sheet.CreateRow(ultimaFila);
                foreach (var columna in columnasExportar.OrderBy(x => x.Orden))
                {
                    if (columna.Grupo.Contains(grupo))
                    {
                        celda = (XSSFCell)fila.CreateCell(columna.Orden);
                        celda.SetCellValue(columna.Cabecera);
                        if (tipoexportacion == TipoExportacion.ExcelCabeceras)
                        {
                            celda.CellStyle = (XSSFCellStyle)fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Cabecera);

                            estilosHistoricos = fabricaEstilos.Estilos;
                        }
                    }
                }

                var secuencia = ultimaFila + 1;
                foreach (var registro in datos)
                {
                    fila = (XSSFRow)sheet.CreateRow(secuencia++);
                    foreach (var columna in columnasExportar.OrderBy(x => x.Orden))
                    {
                        if (columna.Grupo.Contains(grupo))
                        {
                            EscribirCelda(wb, fila, columna, registro);
                        }
                    }
                }
            }

            return wb;
        }

        private static void EscribirCelda(XSSFWorkbook wb, XSSFRow fila, ExportarColumnasInfo columna, object dato)
        {
            fabricaEstilos = new FabricaEstilos(estilosHistoricos);
            celda = (XSSFCell)fila.CreateCell(columna.Orden);
            bool esPersonalizado = !string.IsNullOrEmpty(columna.Formato);
            string TipoPrincipal = string.Empty;
            if (columna.Propiedad.PropertyType.IsGenericType)
            {
                if (columna.Propiedad.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    string[] tipos = columna.Propiedad.PropertyType.GetGenericArguments()[0].ToString().Split(new string[] { "." }, StringSplitOptions.None); ;
                    TipoPrincipal = tipos[tipos.Count()-1];
                }
            }
            else
            {
                TipoPrincipal = columna.Propiedad.PropertyType.Name;
            }

            switch (TipoPrincipal)
            {
                case "Decimal":
                    celda.SetCellValue(Convert.ToDouble(columna.Propiedad.GetValue(dato, null)));
                    celda.CellStyle = esPersonalizado ? 
                        fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Personalizado, columna.Formato, columna.Alineamiento)
                        :celda.CellStyle = fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Decimal);
                    break;
                case "Double":
                    celda.SetCellValue(Convert.ToDouble(columna.Propiedad.GetValue(dato, null)));
                    celda.CellStyle = esPersonalizado ? 
                        fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Personalizado, columna.Formato, columna.Alineamiento)
                        :celda.CellStyle = fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Decimal);
                    break;
                case "DateTime":
                    celda.SetCellValue(Convert.ToDateTime(columna.Propiedad.GetValue(dato, null)));
                    if (celda.ToString().CompareTo("-1") == 0) celda.SetCellValue("");
                    celda.CellStyle = esPersonalizado ? 
                        fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Personalizado, columna.Formato, columna.Alineamiento)
                        :celda.CellStyle = fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Fecha);
                    break;
                case "Int32":
                    celda.SetCellValue(Convert.ToInt32(columna.Propiedad.GetValue(dato, null)));
                    celda.CellStyle = esPersonalizado ? 
                        fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Personalizado, columna.Formato, columna.Alineamiento)
                        :celda.CellStyle = fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Centro);
                    break;
                case "int":
                    celda.SetCellValue(Convert.ToInt32(columna.Propiedad.GetValue(dato, null)));
                    celda.CellStyle = esPersonalizado ? 
                        fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Personalizado, columna.Formato, columna.Alineamiento)
                        :celda.CellStyle = fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Centro);
                    break;
                default:
                    celda.SetCellValue(Convert.ToString(columna.Propiedad.GetValue(dato, null)));
                    celda.CellStyle = esPersonalizado ? 
                        fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Personalizado, columna.Formato, columna.Alineamiento)
                        : fabricaEstilos.obtenerCellStyle(wb, TipoCellStyle.Izquierda);
                    break;
            }

            estilosHistoricos = fabricaEstilos.Estilos;
        }
        #endregion

    }
}

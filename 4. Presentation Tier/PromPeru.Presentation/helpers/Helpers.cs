using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace PromPeru.Presentation
{
    public static class Helpers
    {
        public static MvcHtmlString NoEncodeActionLink(this HtmlHelper htmlHelper,
                                            string text, string title, string action = null,
                                            string controller = null,
                                            object routeValues = null,
                                            object htmlAttributes = null)
        {
            UrlHelper urlHelper = new UrlHelper(htmlHelper.ViewContext.RequestContext);

            TagBuilder builder = new TagBuilder("a");
            builder.InnerHtml = text;
            builder.Attributes["title"] = title;
            builder.Attributes["href"] = urlHelper.Action(action, controller, routeValues);
            builder.MergeAttributes(new RouteValueDictionary(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes)));
            return MvcHtmlString.Create(builder.ToString());
        }

        public static MvcHtmlString NoEncodeActionLink(this HtmlHelper htmlHelper,
                                             string text, string title,
                                             object htmlAttributes = null)
        {
            UrlHelper urlHelper = new UrlHelper(htmlHelper.ViewContext.RequestContext);

            TagBuilder builder = new TagBuilder("a");
            builder.InnerHtml = text;
            builder.Attributes["title"] = title;
            builder.MergeAttributes(new RouteValueDictionary(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes)));

            return MvcHtmlString.Create(builder.ToString());
        }

        public static HtmlString HtmlConvertToJson(this HtmlHelper htmlHelper, object model)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                Formatting = Formatting.Indented
            };

            return new HtmlString(JsonConvert.SerializeObject(model, settings));
        }

        static DataTable ConvertToDataTable<T>(List<T> models)
        {
            // creating a data table instance and typed it as our incoming model   
            // as I make it generic, if you want, you can make it the model typed you want.  
            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties of that model  
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Loop through all the properties              
            // Adding Column name to our datatable  
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names    
                dataTable.Columns.Add(prop.Name);
            }
            // Adding Row and its value to our dataTable  
            foreach (T item in models)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows    
                    values[i] = Props[i].GetValue(item, null);
                }
                // Finally add value to datatable    
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }
        public static string ResolveServerUrl(string serverUrl, bool forceHttps)
        {
            if (serverUrl.IndexOf("://") > -1)
                return serverUrl;

            string newUrl = serverUrl;
            Uri originalUri = System.Web.HttpContext.Current.Request.Url;
            newUrl = (forceHttps ? "https" : originalUri.Scheme) +
                "://" + originalUri.Authority + newUrl;
            return newUrl;
        }

        public static void custom_debug(object obj)
        {
            System.Diagnostics.Debug.WriteLine("===============>>>>" + Newtonsoft.Json.JsonConvert.SerializeObject(obj));
        }

        public static HtmlString HtmlConvertEnumToInt32(this HtmlHelper htmlHelper, object obj)
        {
            return new HtmlString(Convert.ToInt32(obj).ToString());
        }

        public static int diferenciaDias(string FECHA_INI, string FECHA_FIN)
        {
            DateTime dtFECHA_INI = DateTime.ParseExact(FECHA_INI, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            DateTime dtFECHA_FIN = DateTime.ParseExact(FECHA_FIN, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            return (dtFECHA_FIN - dtFECHA_INI).Days;
        }
        public static string IsSelected(this HtmlHelper html, string url = null, string submenu = null, string cssClass = null)
        {
            var area = "";
            var controller = "";
            var action = "";
            if (url != null)
            {
                var array = url.Split('/');
                area = array[1];
                controller = array[2];
                action = array[3];
            }

            if (String.IsNullOrEmpty(cssClass))
                cssClass = "active";

            string currentAction = HttpContext.Current.Session["ActionName"] == null ? "" : HttpContext.Current.Session["ActionName"].ToString();
            string currentController = HttpContext.Current.Session["ControllerName"] == null ? "" : HttpContext.Current.Session["ControllerName"].ToString();
            string currentSubMenu = HttpContext.Current.Session["SubMenu"] == null ? "" : HttpContext.Current.Session["SubMenu"].ToString();

            if (String.IsNullOrEmpty(controller))
                controller = currentController;

            if (String.IsNullOrEmpty(action))
                action = currentAction;

            if (!String.IsNullOrEmpty(submenu))
                return submenu == currentSubMenu ? cssClass : String.Empty;

            return controller == currentController && action == currentAction ? cssClass : String.Empty;
        }

        public static string PageClass(this HtmlHelper html)
        {
            string currentAction = (string)html.ViewContext.RouteData.Values["action"];
            return currentAction;
        }
        public static byte[] HtmlToPdf(string html) {
            PdfSharp.Pdf.PdfDocument pdf = TheArtOfDev.HtmlRenderer.PdfSharp.PdfGenerator.GeneratePdf(html, PdfSharp.PageSize.A4, margin: 0);
            using (var ms = new System.IO.MemoryStream())
            {
                pdf.Save(ms);
                return ms.ToArray();
            }
        }
        #region aaq
        public static byte[] getExcelFromDataTable(System.Data.DataTable table, string nameSheet = "")
        {
            var nameWorkSheet = table.TableName == "" ? "Sheet1" : table.TableName;
            if (nameSheet != "") {
                nameWorkSheet = nameSheet;
            }
            var excel = new ClosedXML.Excel.XLWorkbook();
            var workSheet = excel.Worksheets.Add(nameWorkSheet);

            for (int i = 0; i < table.Columns.Count; i++)
            {
                System.Data.DataColumn col = table.Columns[i];
                workSheet.Cell(1, i + 1).Value = col.ColumnName;
            }
            for (int i = 0; i < table.Rows.Count; i++)
            {
                for (int j = 0; j < table.Columns.Count; j++)
                {
                    workSheet.Cell(i + 2, j + 1).Style.NumberFormat.Format = "@";
                    workSheet.Cell(i + 2, j + 1).Value = table.Rows[i][j].ToString();
                }
            }
            workSheet.Columns().AdjustToContents();
            using (var ms = new System.IO.MemoryStream())
            {
                excel.SaveAs(ms);
                return ms.ToArray();
            }
        }
        public static DateTime ToDate(this string obj)
        {
            CultureInfo provider = CultureInfo.InvariantCulture;

            string año = obj.Substring(0, 4);
            string mes = obj.Substring(4, 2);
            string dia = obj.Substring(6, 2);

            string[] formats = { "yyyyMMdd", "dd-MMM-yyyy", "dd/MM/yyyy", "dd/MMM/yyyy", "dd-MM-yyyy", "dd-MM-yy", "d/M/yy" };
            string dateString = dia + "/" + mes + "/" + año;

            var fecha = DateTime.ParseExact(dateString, formats, CultureInfo.InvariantCulture, DateTimeStyles.None);

            return fecha;
        }
        public static string PickerDateToDBDate(this string obj)
        {
            string dia = obj.Substring(0, 2);
            string mes = obj.Substring(3, 2);
            string año = obj.Substring(6, 4);


            return año + mes + dia;
        }
        public static string ToUserDate(this DateTime obj)
        {
            return obj.ToString("dd-MM-yyyy");
        }
        public static string ToUserDate(this string obj)
        {
            try
            {
                return ToDate(obj).ToString("dd-MM-yyyy");
            }
            catch (Exception)
            {
                return obj;
            }
        }
        #endregion
    }

    public class HtmlCuerpoCorreoArgs
    {
        public string HTML_RECEPTOR { get; set; }
        public string HTML_RECEPTOR_SALUDO { get; set; }
        public string HTML_CUERPO { get; set; }
        public string HTML_DESPEDIDA { get; set; }
        public string HTML_TABLA_TITULO { get; set; }
        public string HTML_PIEPAGINA { get; set; }
        public string HTML_URL_WEBCONTROL { get; set; }
        public string HTML_ATENTAMENTE { get; set; }
        public string HTML_MENSAJEDISPUTA { get; set; }
        public string HTML_PRINT_TICKET { get; set; }

        public List<KeyValuePair<string, string>> HTML_TABLA_PARAMETROS { get; set; }

        public string HTML_TABLA_TITULO2 { get; set; }
        public List<KeyValuePair<string, string>> HTML_TABLA_PARAMETROS2 { get; set; }
        public string HTML_TABLA_TITULO3 { get; set; }
        public List<KeyValuePair<string, string>> HTML_TABLA_PARAMETROS3 { get; set; }
    }

    public static class RazorViewToString
    {
        public static string RenderRazorViewToString(this Controller controller, string viewName, object model)
        {
            controller.ViewData.Model = model;
            using (var sw = new System.IO.StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(controller.ControllerContext, viewName);
                var viewContext = new ViewContext(controller.ControllerContext, viewResult.View, controller.ViewData, controller.TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(controller.ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }
         public static System.Data.DataTable ReOrderDataTable(this System.Data.DataTable dt, string[] orderedColumns)
        {
            System.Data.DataTable dtOrder = new System.Data.DataTable();

            foreach (var col in orderedColumns)
            {
                dtOrder.Columns.Add(col);
            }

            string rowToAdd = "";

            foreach (System.Data.DataRow row in dt.Rows)
            {
                rowToAdd = "";
                foreach (var col in orderedColumns)
                {
                    if (rowToAdd == "")
                        rowToAdd += row[col].ToString().Replace(";", ",");
                    else
                    {
                        if (dt.Columns[col] != null)
                        {
                            rowToAdd += ";" + row[col].ToString().Replace(";", ",");
                        }
                    }
                }
                dtOrder.Rows.Add(rowToAdd.Split(';'));
            }

            return dtOrder;
        }

        public static string Encriptar(string par_password)
        {
            string cifrado, prueba;
            long longitud, counter, caracter, semilla;
            cifrado = "";
            longitud = (par_password).Trim().Length;
            for (counter = 1; counter <= longitud; counter++)
            {
                caracter = Convert.ToChar(Mid(par_password, Convert.ToInt32(counter), 1));
                semilla = counter;
                caracter = caracter + semilla;
                prueba = Convert.ToString((char)caracter);
                cifrado = cifrado + Convert.ToString((char)caracter);
            }
            return cifrado;
        }

        public static string Desencriptar(string par_passwordencrypt)
        {
            long longitud, counter, caracter, semilla;
            string cifrado, prueba;
            cifrado = "";
            longitud = (par_passwordencrypt).Trim().Length;
            var loopTo = longitud;
            for (counter = 1; counter <= loopTo; counter++)
            {
                caracter = Convert.ToChar(Mid(par_passwordencrypt, Convert.ToInt32(counter), 1));
                semilla = counter;
                caracter = caracter - semilla;
                prueba = Convert.ToString((char)caracter);
                cifrado = cifrado + Convert.ToString((char)caracter);
            }
            return cifrado;
        }
        public static string Mid(string param, int startIndex, int length)
        {
            string result = param.Substring(startIndex - 1, length);
            return result;
        }

    }
}
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Configuration;
using System.Web.Mvc;
using PromPeru;
using PromPeru.Entities;
using PromPeru.Presentation.helpers;
using DocumentFormat.OpenXml.EMMA;
using System.Web;

namespace PromPeru.Presentation.Areas.Administrativo.Controllers
{
    [SessionFilter]
    [Authorize]
    public class HomeController : Controller
    {
        readonly IServiceProxyClient proxy;

        #region [ Constructor ]

        public HomeController(IServiceProxyClient proxy)
        {
            this.proxy = proxy;
        }

        #endregion

        [HttpGet]
        public FileResult DownLoadFile_Logo(string doc)
        {
            try
            {
                byte[] fileContent = null;

                string directorio_virtual = ConfigurationManager.AppSettings["RutaAdjuntoLogo"];
                var sFileLocation = Path.Combine(directorio_virtual, doc);

                if (!System.IO.File.Exists(sFileLocation))
                {
                    return null;
                }

                fileContent = System.IO.File.ReadAllBytes(sFileLocation);

                return File(fileContent, System.Net.Mime.MediaTypeNames.Application.Octet, doc);
            }
            catch (Exception)
            {

            }
            return null;
        }

        public FileResult DownLoadFile_BannerPrincipal(string doc)
        {
            try
            {
                byte[] fileContent = null;

                string directorio_virtual = ConfigurationManager.AppSettings["RutaAdjuntoBannerPrincipal"];
                var sFileLocation = Path.Combine(directorio_virtual, doc);

                if (!System.IO.File.Exists(sFileLocation))
                {
                    return null;
                }

                fileContent = System.IO.File.ReadAllBytes(sFileLocation);

                return File(fileContent, System.Net.Mime.MediaTypeNames.Application.Octet, doc);
            }
            catch (Exception)
            {

            }
            return null;
        }

        public FileResult DownLoadFile_FormatoCarga()
        {
            try
            {
                byte[] fileContent = null;

                string directorio_virtual = ConfigurationManager.AppSettings["RutaAdjuntoImport"];
                var sFileLocation = Path.Combine(directorio_virtual, "PlantillaImportacionLicenciatarios.xlsx");

                if (!System.IO.File.Exists(sFileLocation))
                {
                    return null;
                }

                fileContent = System.IO.File.ReadAllBytes(sFileLocation);

                return File(fileContent, System.Net.Mime.MediaTypeNames.Application.Octet, "PlantillaImportacionLicenciatarios.xlsx");
            }
            catch (Exception)
            {

            }
            return null;
        }

        public FileResult DownLoadFile_BannerRegistro(string doc)
        {
            try
            {
                byte[] fileContent = null;

                string directorio_virtual = ConfigurationManager.AppSettings["RutaAdjuntoBannerRegistro"];
                var sFileLocation = Path.Combine(directorio_virtual, doc);

                if (!System.IO.File.Exists(sFileLocation))
                {
                    return null;
                }

                fileContent = System.IO.File.ReadAllBytes(sFileLocation);

                return File(fileContent, System.Net.Mime.MediaTypeNames.Application.Octet, doc);
            }
            catch (Exception)
            {

            }
            return null;
        }

        [HttpPost]
        public void RemoveFiles(string id)
        {
            Dictionary<string, HttpPostedFile> hashDocumentos = (Dictionary<string, HttpPostedFile>)Session["hashDocumentos"];
            if (hashDocumentos.ContainsKey(id))
            {
                hashDocumentos.Remove(id);
                Session["hashDocumentos"] = hashDocumentos;
            }
        }

    }
}
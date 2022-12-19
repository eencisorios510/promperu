using DocumentFormat.OpenXml.Wordprocessing;
using PromPeru.Presentation.helpers;
using System.Web.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using PromPeru.Entities;

namespace PromPeru.Presentation.helpers
{
    public class UploadFiles : IHttpHandler , IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            string FileName = string.Empty;
            if (context.Request.Files.Count > 0)
            {
                HttpFileCollection files = context.Request.Files;
                HttpPostedFile file = files[0];

                Dictionary<string, HttpPostedFile> hashDocumentos = (Dictionary<string, HttpPostedFile>)HttpContext.Current.Session["hashDocumentos"] ?? new Dictionary<string, HttpPostedFile>();
                hashDocumentos["-1"] = file;
                HttpContext.Current.Session["hashDocumentos"] = hashDocumentos;
                FileName = file.FileName;
            }
            context.Response.Write(FileName);
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }

}
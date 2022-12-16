using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using PromPeru.Entities;

namespace PromPeru.Presentation
{
    public class SOAP
    {
        public Response SendSoap(string USUARIO, string PASSWORD)
        {
            Response soapresponse = new Response();
            try
            {

                //string usuarioRemoto = Environment.UserDomainName;
                string usuarioRemoto = Environment.UserName;
                int posicionSlash = string.IsNullOrEmpty(usuarioRemoto) ? 0 : usuarioRemoto.IndexOf("\\");
                if (posicionSlash > 0)
                {
                    string WSValidaAD = ConfigurationManager.AppSettings["WSValidaAD"].ToString();
                    XNamespace WSNameSpace = ConfigurationManager.AppSettings["WSNameSpace"].ToString();
                    string WSFunction = ConfigurationManager.AppSettings["WSFunction"].ToString();

                    XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";
                    XNamespace xsd = "http://www.w3.org/2001/XMLSchema";
                    XNamespace soap12 = "http://www.w3.org/2003/05/soap-envelope";

                    XDocument xdoc = new XDocument(
                    new XDeclaration("1.0", "utf-8", null),
                    new XElement(soap12 + "Envelope",
                            new XAttribute(XNamespace.Xmlns + "soap12", soap12.NamespaceName),
                            new XAttribute(XNamespace.Xmlns + "xsi", xsi.NamespaceName),
                            new XAttribute(XNamespace.Xmlns + "xsd", xsd.NamespaceName),
                        new XElement(soap12 + "Body",
                            new XElement(WSNameSpace + WSFunction)
                            )
                        )
                    );

                    if (!string.IsNullOrEmpty(USUARIO))
                    {
                        XElement val1 = xdoc.Descendants(WSNameSpace + WSFunction).Last();
                        val1.Add(new XElement(WSNameSpace + "Val1", USUARIO));
                    }
                    if (!string.IsNullOrEmpty(PASSWORD))
                    {
                        XElement val2 = xdoc.Descendants(WSNameSpace + WSFunction).Last();
                        val2.Add(new XElement(WSNameSpace + "Val2", PASSWORD));
                    }

                    string xmlstr = xdoc.Declaration.ToString() + Environment.NewLine + xdoc.ToString();

                    string response = "";

                    byte[] buffer = Encoding.ASCII.GetBytes(xmlstr);
                    HttpWebRequest request = WebRequest.Create(WSValidaAD) as HttpWebRequest;
                    request.Method = "POST";
                    request.ContentType = "application/soap+xml";
                    request.ContentLength = buffer.Length;
                    Stream post = request.GetRequestStream();

                    post.Write(buffer, 0, buffer.Length);
                    post.Close();

                    HttpWebResponse rpta = request.GetResponse() as HttpWebResponse;
                    Stream responsedata = rpta.GetResponseStream();
                    StreamReader responsereader = new StreamReader(responsedata);
                    response = responsereader.ReadToEnd();

                    XmlDocument xmlresponse = new XmlDocument();
                    xmlresponse.LoadXml(response);
                    XmlNode returned = xmlresponse.DocumentElement.SelectSingleNode("/*/*//returned");
                    if (returned != null)
                    {
                        if (Convert.ToBoolean(returned.InnerText))
                        {
                            soapresponse.status = true;
                            XmlNode value = xmlresponse.DocumentElement.SelectSingleNode("/*/*//value");
                            soapresponse.data = value.InnerText.Replace(".", string.Empty).Replace(",", string.Empty);
                        }
                        else
                        {
                            soapresponse.status = false;
                            soapresponse.titleMessage = "Error";
                            soapresponse.message = "Su perfil esta obligado a usar su cuenta de Red para identificarse, favor identifiquese con usuario y password de dominio"; ;
                        }
                    }
                    else
                    {
                        soapresponse.status = false;
                        soapresponse.titleMessage = "Advertencia";
                        soapresponse.message = "Ha ocurrido un error, intentelo nuevamente";
                    }
                }
                else
                {
                    soapresponse.status = true;
                    soapresponse.data = string.Empty;
                }
                return soapresponse;
            }
            catch (Exception ex)
            {
                soapresponse.status = false;
                soapresponse.titleMessage = "Error";
                soapresponse.message = ex.Message;
                return soapresponse;
            }
        }
    }
}
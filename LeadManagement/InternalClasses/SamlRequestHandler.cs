using System;
using System.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.IO;
using System.Text;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using System.Configuration;
using Gabriels.CRM.LeadManagement.SAML.Schema;
using Gabriels.CRM.LeadCore.Exceptions;
using System.IO.Compression;

namespace Gabriels.CRM.LeadManagement
{
    public class SamlRequestHandler : IHttpHandler, IRequiresSessionState
    {
        #region SamlRequestHandler Members
        
        public bool IsReusable
        {
            // Return false in case your Managed Handler cannot be reused for another request.
            // Usually this would be false in case you have some state information preserved per request.
            get { return true; }
        }
      
        public static string UnZipStr(byte[] input)
        {
            using (MemoryStream inputStream = new MemoryStream(input))
            {
                using (DeflateStream gzip =
                  new DeflateStream(inputStream, CompressionMode.Decompress))
                {
                    using (StreamReader reader =
                      new StreamReader(gzip, System.Text.Encoding.UTF8))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
        }

        public void ProcessRequest(HttpContext context)
        {
            try
            {
                //IDP-initiated SSO process

                //SP-initiated sso process - docusign sends the assertion for processing, the assertion is processed and we redirect process to our sso/saml.aspx page
                //to build saml response
                ExceptionLogger.LogException(new CRMException(String.Format("{0}[METHOD]; -- {1}[Raw SAMLRequest]", context.Request.HttpMethod, (context.Request.Params["SAMLRequest"] ?? string.Empty).ToString())));
                
                //switch (context.Request.HttpMethod)
                //{
                //case "POST":
                // Checking to verify that a SAML Assertion is included
                if (context.Request.Params["SAMLRequest"] == null )
                        {
                            context.Response.End();                            
                        }

                        //RelayState is not passed so, remove from the check
                        string relayState = "";
                        if (context.Request.Params["RelayState"] != null && !String.IsNullOrEmpty(context.Request.Params["RelayState"]))
                        {
                            relayState = context.Request.Params["RelayState"].ToString();
                        }

                        // pull Base 64 encoded XML saml assertion from Request and decode it

                        XmlDocument SAMLXML = new XmlDocument();
                        String SAMLRequestString = "";
                        try
                        {
                            SAMLRequestString = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(context.Request.Params["SAMLRequest"]));
                            SAMLXML.LoadXml(SAMLRequestString);                            
                        }
                        catch(Exception exc)
                        {
                            //if the loadxml fires error lets try and deflate the string - could be zipped xml
                            SAMLRequestString = UnZipStr(Convert.FromBase64String(context.Request.Params["SAMLRequest"]));
                            SAMLXML.LoadXml(SAMLRequestString);                            
                        } 
                        ExceptionLogger.LogException(new CRMException(String.Format(" ASSERTION {0} -  RELAYSTATE {1}", SAMLRequestString, relayState)));
                        string issuer = "";
                        try
                        {
                            //SAMLXML.LoadXml(SAMLRequestString);
                            string consumerurl = GetConsumerServiceURL(SAMLXML);
                            
                            if (!String.IsNullOrEmpty(consumerurl))
                            {
                                context.Session["ConsumerServiceUrl"] = consumerurl;
                            }

                            issuer = GetIssuer(SAMLXML);
                            if (!String.IsNullOrEmpty(issuer))
                            {
                                context.Session["Issuer"] = issuer;
                            }
                            ExceptionLogger.LogException(new CRMException(String.Format(" CONSUMER {0} ISSUER {1}", consumerurl, issuer)));
                            //seems that they dont sign their assertions

                            // Validate X509 Certificate Signature
                            //if (!ValidateX509CertificateSignature(SAMLXML))
                            //{
                            //    context.Response.End();
                            //}
                        }
                        catch (Exception ex)
                        {
                            ExceptionLogger.LogException(new CRMException(String.Format("Load assertion from {0}", issuer), ex));
                        }


                        //should we log assertions 
                        //AssertionType assertion = GetAssertionFromXMLDoc(SAMLXML);

                        // At this point any specific work that needs to be done to establish user context with
                        // the SSOData should be executed before redirecting the user browser to the target
                        context.Session["RelayState"] = relayState;
                        context.Session["SAMLRequest"] = SAMLRequestString;

                        context.Response.Redirect("/SSO");
                        //break;
                //}

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("SamlRequestHandler try/catch block request" ), ex));
            }
            
        }
        private string GetConsumerServiceURL(XmlDocument SAMLXML)
        {
            XmlNamespaceManager ns = new XmlNamespaceManager(SAMLXML.NameTable);
            ns.AddNamespace("samlp", "urn:oasis:names:tc:SAML:2.0:protocol");
            XmlElement xeAuthnRequest = SAMLXML.DocumentElement; //("samlp:AuthnRequest", ns) as XmlElement;
            return xeAuthnRequest.GetAttribute("AssertionConsumerServiceURL");
        }
        private string GetIssuer(XmlDocument SAMLXML)
        {
            XmlNamespaceManager ns = new XmlNamespaceManager(SAMLXML.NameTable);
            ns.AddNamespace("saml", "urn:oasis:names:tc:SAML:2.0:assertion");
            XmlElement xeIssuer = SAMLXML.DocumentElement.SelectSingleNode("saml:Issuer", ns) as XmlElement;
            return xeIssuer.InnerText;
        }
        private AssertionType GetAssertionFromXMLDoc(XmlDocument SAMLXML)
        {
            XmlNamespaceManager ns = new XmlNamespaceManager(SAMLXML.NameTable);
            ns.AddNamespace("saml", "urn:oasis:names:tc:SAML:2.0:assertion");
            XmlElement xeAssertion = SAMLXML.DocumentElement.SelectSingleNode("saml:Assertion", ns) as XmlElement;

            XmlSerializer serializer = new XmlSerializer(typeof(AssertionType));
            AssertionType assertion = (AssertionType)serializer.Deserialize(new XmlNodeReader(xeAssertion));

            return assertion;
        }

        private bool ValidateX509CertificateSignature(XmlDocument SAMLResponse)
        {
            XmlNodeList XMLSignatures = SAMLResponse.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#");

            // Checking If the Response or the Assertion has been signed once and only once.
            //if (XMLSignatures.Count != 1) return false;
            SignedXml SignedSAML = new SignedXml(SAMLResponse);
            SignedSAML.LoadXml((XmlElement)XMLSignatures[0]);

            String CertPath = System.Web.Hosting.HostingEnvironment.MapPath(@"~/App_Data/gabriels-cert.cer");
            X509Certificate2 SigningCert = new X509Certificate2(CertPath);

            return SignedSAML.CheckSignature(SigningCert, true);
        }

        #endregion
    }
}

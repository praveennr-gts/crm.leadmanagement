using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Web;
using System.Web.SessionState;
using System.Xml;
using System.Xml.Serialization;

namespace Gabriels.CRM.LeadManagement
{
	public class SamlRequestHandler : IHttpHandler, IRequiresSessionState
	{
		#region SamlRequestHandler Members

		// Return false in case your Managed Handler cannot be reused for another request.
		// Usually this would be false in case you have some state information preserved per request.
		public bool IsReusable => true;

		public static string UnZipStr(byte[] input)
		{
			using (MemoryStream inputStream = new MemoryStream(input))
			{
				using (var gzip = new DeflateStream(inputStream, CompressionMode.Decompress))
				{
					using (var reader = new StreamReader(gzip, System.Text.Encoding.UTF8))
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
				ExceptionLogger.LogInfo(new CRMException(String.Format("{0}[METHOD]; -- {1}[Raw SAMLRequest]",
					context.Request.HttpMethod, (context.Request.Params["SAMLRequest"] ?? string.Empty))));

				//switch (context.Request.HttpMethod)
				//{
				//case "POST":
				// Checking to verify that a SAML Assertion is included
				if (context.Request.Params["SAMLRequest"] == null)
				{
					context.Response.End();
				}

				//RelayState is not passed so, remove from the check
				var relayState = string.Empty;
				if (context.Request.Params["RelayState"] != null &&
				    !string.IsNullOrEmpty(context.Request.Params["RelayState"]))
				{
					relayState = context.Request.Params["RelayState"];
				}

				// pull Base 64 encoded XML saml assertion from Request and decode it

				var samlXml = new XmlDocument();
				string samlRequestString;
				try
				{
					samlRequestString = System.Text.Encoding.UTF8.GetString(
						Convert.FromBase64String(context.Request.Params["SAMLRequest"]));
					samlXml.LoadXml(samlRequestString);
				}
				catch (Exception)
				{
					//if the load xml fires error lets try and deflate the string - could be zipped xml
					samlRequestString = UnZipStr(Convert.FromBase64String(context.Request.Params["SAMLRequest"]));
					samlXml.LoadXml(samlRequestString);
				}

				ExceptionLogger.LogInfo(new CRMException(String.Format(" ASSERTION {0} -  RELAYSTATE {1}",
					samlRequestString, relayState)));

				var issuer = string.Empty;
				try
				{
					//SAMLXML.LoadXml(SAMLRequestString);
					var consumerServiceURL = GetConsumerServiceURL(samlXml);
					if (!string.IsNullOrEmpty(consumerServiceURL))
					{
						context.Session["ConsumerServiceUrl"] = consumerServiceURL;
					}

					issuer = GetIssuer(samlXml);
					if (!string.IsNullOrEmpty(issuer))
					{
						context.Session["Issuer"] = issuer;
					}

					ExceptionLogger.LogInfo(new CRMException(String.Format(" CONSUMER {0} ISSUER {1}",
						consumerServiceURL, issuer)));
					//seems that they don't sign their assertions

					// Validate X509 Certificate Signature
					//if (!ValidateX509CertificateSignature(SAMLXML))
					//{
					//    context.Response.End();
					//}
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException($"Load assertion from {issuer}", ex));
				}


				//should we log assertions 
				//AssertionType assertion = GetAssertionFromXMLDoc(SAMLXML);

				// At this point any specific work that needs to be done to establish user context with
				// the SSOData should be executed before redirecting the user browser to the target
				context.Session["RelayState"] = relayState;
				context.Session["SAMLRequest"] = samlRequestString;

				context.Response.Redirect("/SSO");
				//break;
				//}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("SamlRequestHandler try/catch block request", ex));
			}

		}

		private string GetConsumerServiceURL(XmlDocument samlXml)
		{
			var ns = new XmlNamespaceManager(samlXml.NameTable);
			ns.AddNamespace("samlp", "urn:oasis:names:tc:SAML:2.0:protocol");
			var xeAuthRequest = samlXml.DocumentElement; //("samlp:AuthnRequest", ns) as XmlElement;
			return xeAuthRequest?.GetAttribute("AssertionConsumerServiceURL");
		}

		private string GetIssuer(XmlDocument samlXml)
		{
			var ns = new XmlNamespaceManager(samlXml.NameTable);
			ns.AddNamespace("saml", "urn:oasis:names:tc:SAML:2.0:assertion");
			var xeIssuer = samlXml.DocumentElement?.SelectSingleNode("saml:Issuer", ns) as XmlElement;
			return xeIssuer?.InnerText;
		}

		[Obsolete]
		private AssertionType GetAssertionFromXMLDoc(XmlDocument samlXml)
		{
			var ns = new XmlNamespaceManager(samlXml.NameTable);
			ns.AddNamespace("saml", "urn:oasis:names:tc:SAML:2.0:assertion");
			var xeAssertion = samlXml.DocumentElement?.SelectSingleNode("saml:Assertion", ns) as XmlElement;

			var serializer = new XmlSerializer(typeof(AssertionType));
			return xeAssertion != null ? (AssertionType) serializer.Deserialize(new XmlNodeReader(xeAssertion)) : null;
		}

		[Obsolete]
		private bool ValidateX509CertificateSignature(XmlDocument samlResponse)
		{
			var xmlSignatures = samlResponse.GetElementsByTagName("Signature", "http://www.w3.org/2000/09/xmldsig#");

			// Checking If the Response or the Assertion has been signed once and only once.
			//if (XMLSignatures.Count != 1) return false;
			var signedSAML = new SignedXml(samlResponse);
			signedSAML.LoadXml((XmlElement) xmlSignatures[0]);

			var certPath = System.Web.Hosting.HostingEnvironment.MapPath(@"~/App_Data/gabriels-cert.cer");
			if (certPath != null)
			{
				var signingCert = new X509Certificate2(certPath);

				return signedSAML.CheckSignature(signingCert, true);
			}
			else
			{
				return false;
			}
		}

		#endregion
	}
}

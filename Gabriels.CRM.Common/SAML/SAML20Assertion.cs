using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.SAML
{
    /// <summary>
    /// Encapsulate functionality for building a SAML Response using the Schema object
    ///     created by xsd.exe from the OASIS spec
    /// </summary>
    /// <remarks>Lots of guidance from this CodeProject implementation
    ///     http://www.codeproject.com/Articles/56640/Performing-a-SAML-Post-with-C#xx0xx
    /// </remarks>
    public class SAML20Assertion
    {
	    /// <summary>
	    /// Build a signed XML SAML Response string to be inlcuded in an HTML Form
	    /// for POSTing to a SAML Service Provider
	    /// </summary>
	    /// <param name="inResponseTo"></param>
	    /// <param name="issuer">Identity Provider - Used to match the certificate for verifying Response signing</param>
	    /// <param name="assertionExpirationMinutes">Assertion lifetime</param>
	    /// <param name="audience"></param>
	    /// <param name="subject"></param>
	    /// <param name="destination"></param>
	    /// <param name="attributes">Dictionary of attributes to send through for user SSO</param>
	    /// <returns></returns>
	    public static string CreateSAML20Response(
            string inResponseTo, 
            string issuer,
            int assertionExpirationMinutes,
            string audience,
            string subject,
            string destination,
            Dictionary<string, string> attributes)
        {
            // Create SAML Response object with a unique ID and correct version
		    var response = new ResponseType
		    {
			    Version = "2.0",
			    InResponseTo = inResponseTo,
			    IssueInstant = DateTime.UtcNow,
			    Destination = destination.Trim(),
			    Issuer = new NameIDType {Value = issuer.Trim()},
			    Status = new StatusType
				    {
					    StatusMessage = string.Format("Authenticated the user: {0}", subject),
					    StatusCode = new StatusCodeType {Value = "urn:oasis:names:tc:SAML:2.0:status:Success"}
				    },
			    Items = new object[] {CreateSAML20Assertion(issuer, assertionExpirationMinutes, audience, subject, destination, attributes)}
		    };

		    // Put SAML 2.0 Assertion in Response

		    var xmlResponse = SerializeAndSignSAMLResponse(response);
            var samlresponse = xmlResponse.OuterXml;
            ExceptionLogger.LogException(new CRMException(string.Format("SAML20Assertion SAMLRESPONSE {0}", samlresponse)));

            return Convert.ToBase64String(Encoding.UTF8.GetBytes(samlresponse));
        }

        /// <summary>
        /// Build a signed XML SAML Response string to be inlcuded in an HTML Form
        /// for POSTing to a SAML Service Provider
        /// </summary>
        /// <param name="issuer">Identity Provider - Used to match the certificate for verifying Response signing</param>
        /// <param name="assertionExpirationMinutes">Assertion lifetime</param>
        /// <param name="audience"></param>
        /// <param name="subject"></param>
        /// <param name="recipient"></param>
        /// <param name="attributes">Dictionary of attributes to send through for user SSO</param>
        /// <param name="signingCert">X509 Certificate used to sign Assertion</param>
        /// <returns></returns>
        public static string CreateSAML20Response(string issuer,
            int assertionExpirationMinutes,
            string audience,
            string subject,
            string recipient,
            Dictionary<string, string> attributes,
            X509Certificate2 signingCert)
        {
            // Create SAML Response object with a unique ID and correct version
	        var response = new ResponseType
	        {
		        Version = "2.0",
		        IssueInstant = DateTime.UtcNow,
		        Destination = recipient.Trim(),
		        Issuer = new NameIDType
		        {
			        Value = issuer.Trim()
		        },
		        Status = new StatusType
		        {
			        StatusCode = new StatusCodeType {Value = "urn:oasis:names:tc:SAML:2.0:status:Success"}
		        },
				// put SAML 2.0 Assertion in Response
				Items = new object[]
				{
					CreateSAML20Assertion(issuer, assertionExpirationMinutes, audience, subject, recipient, attributes)
				},
				ID = "_" + Guid.NewGuid()
	        };

	        var xmlResponse = SerializeAndSignSAMLResponse(response, signingCert);
            var samlresponse = xmlResponse.OuterXml;
            ExceptionLogger.LogException(new CRMException(string.Format("SAML20Assertion SAMLRESPONSE {0}", samlresponse)));
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(samlresponse));
        }

        /// <summary>
        /// Accepts SAML Response, serializes it to XML and signs using the supplied certificate
        /// </summary>
        /// <param name="response">SAML 2.0 Response</param>
        /// <param name="signingCert">X509 certificate</param>
        /// <returns>XML Document with computed signature</returns>
        private static XmlDocument SerializeAndSignSAMLResponse(ResponseType response, X509Certificate2 signingCert = null)
        {
            // Set serializer and writers for action
            var responseSerializer = new XmlSerializer(response.GetType());
            var stringWriter = new StringWriter();
            var responseWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true, Encoding = Encoding.UTF8 });
            responseSerializer.Serialize(responseWriter, response);
            responseWriter.Close();
            var xmlResponse = new XmlDocument();
            xmlResponse.LoadXml(stringWriter.ToString());

            // Set the namespace for prettire and more consistent XML
            var ns = new XmlNamespaceManager(xmlResponse.NameTable);
            ns.AddNamespace("saml", "urn:oasis:names:tc:SAML:2.0:assertion");

            if (signingCert == null)
            {
                return xmlResponse;
            }

            ns.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
            CertificateUtility.AppendSignatureToXmlDocument(ref xmlResponse, "#" + ((AssertionType)response.Items[0]).ID, signingCert);

            return xmlResponse;
        }

        /// <summary>
        /// Creates a SAML 2.0 Assertion Segment for a Response
        /// Simple implmenetation assuming a list of string key and value pairs
        /// </summary>
        /// <param name="issuer"></param>
        /// <param name="assertionExpirationMinutes"></param>
        /// <param name="audience"></param>
        /// <param name="subject"></param>
        /// <param name="recipient"></param>
        /// <param name="attributes">Dictionary of string key, string value pairs</param>
        /// <returns>Assertion to sign and include in Response</returns>
        private static AssertionType CreateSAML20Assertion(string issuer,
            int assertionExpirationMinutes,
            string audience,
            string subject,
            string recipient,
            Dictionary<string, string> attributes
            )
        {
	        var newAssertion = new AssertionType
	        {
		        Version = "2.0",
		        IssueInstant = DateTime.UtcNow,
		        ID = "_" + Guid.NewGuid(),

				// create issuer
		        Issuer = new NameIDType
		        {
			        Value = issuer.Trim()
		        },

		        // create Assertion Subject
		        Subject = new SubjectType
		        {
			        Items = new object[]
			        {
				        new NameIDType
				        {
					        Value = subject.Trim(),
					        Format = "urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress"
				        },
				        new SubjectConfirmationType
				        {
					        Method = "urn:oasis:names:tc:SAML:2.0:cm:bearer",
					        SubjectConfirmationData = new SubjectConfirmationDataType
					        {
						        NotOnOrAfter = DateTime.UtcNow.AddMinutes(assertionExpirationMinutes),
						        Recipient = recipient
					        }
				        }
			        }
		        },

				// create Assertion Conditions
				Conditions = new ConditionsType
		        {
			        NotBefore = DateTime.UtcNow,
			        NotBeforeSpecified = true,
			        NotOnOrAfter = DateTime.UtcNow.AddMinutes(assertionExpirationMinutes),
			        NotOnOrAfterSpecified = true,
			        Items = new ConditionAbstractType[] {new AudienceRestrictionType {Audience = new[] {audience.Trim()}}}
		        }
	        };

	        // add AuthnStatement and Attributes as Items
            var authStatement = new AuthnStatementType { AuthnInstant = DateTime.UtcNow, SessionIndex = newAssertion.ID };
	        var context = new AuthnContextType
	        {
		        ItemsElementName = new[] {ItemsChoiceType5.AuthnContextClassRef},
				Items = new object[] { "urn:oasis:names:tc:SAML:2.0:ac:classes:PasswordProtectedTransport" }
	        };
	        authStatement.AuthnContext = context;

	        var attributeStatement = new AttributeStatementType
	        {
		        Items = new object[attributes.Count]
	        };

	        var i = 0;
            foreach (var attribute in attributes)
            {
                attributeStatement.Items[i] = new AttributeType
                {
                    Name = attribute.Key,
                    AttributeValue = new object[] { attribute.Value },
                    NameFormat = "urn:oasis:names:tc:SAML:2.0:attrname-format:basic"
                };
                i++;
            }

            newAssertion.Items = new StatementAbstractType[] { authStatement, attributeStatement };
                       
            return newAssertion;
        }

    }
}
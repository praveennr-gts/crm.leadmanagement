using System;
using System.Threading.Tasks;
using System.Text;
using System.Xml;
using Microsoft.IdentityModel.Tokens.Saml2;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Saml;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Saml;
using System.Linq;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	public class ServiceProviderBL : BaseBL, IServiceProviderBL
	{
		private const string ServiceProviderEntityId = "gts-xcelerate-sp-generic";

		private IIdentityProviderDAL identityProviderDAL;
		private IdentityProvider identityProvider;

		public string IssuerId { get; private set; }

		public ServiceProviderBL(IIdentityProviderDAL identityProviderDAL)
		{
			this.identityProviderDAL = identityProviderDAL;
		}

		public async Task<ServiceProviderResponseRequestResult> GetServiceProviderResultFromSamlResponseAsync(string rawSAMLResponse)
		{
			if (string.IsNullOrEmpty(rawSAMLResponse))
			{
				throw new ArgumentException("Empty SAML document.", "rawSAMLResponse");
			}

			var saml2ResponseDocument = GetSamlResponseDocument(rawSAMLResponse);

			// get issuer node from the document
			var issuerNode = saml2ResponseDocument.DocumentElement.ChildNodes.OfType<XmlElement>().FirstOrDefault(element => element.LocalName.Equals("Issuer"));
			if (issuerNode == null || string.IsNullOrEmpty(issuerNode.InnerText))
			{
				throw new Exception("SAML response document is missing the issuer details.");
			}
			IssuerId = issuerNode.InnerText;


			// get the identity provider info for the issuer id
			var identityProviderInfo = await identityProviderDAL.GetIdentityProviderInfoAsync(IssuerId);
			if (identityProviderInfo == null)
			{
				throw new Exception("The SAML response is issued by an unrecognized identity provider.");
			}
			identityProvider = mapper.Map<IdentityProvider>(identityProviderInfo);


			// validate that the document is signed correctly and that the signature is trusted (matches the identity provider certificate if exists)
			if (!saml2ResponseDocument.IsDocumentSignatureValid(identityProvider.Certificate))
			{
				throw new Exception("Invalid SAML response document signature.");
			}

			// get assertion from the saml response
			var samlAssertion = GetSaml2AssertionFromDocument(saml2ResponseDocument, identityProvider.Certificate);
			ValidateSaml2Assertion(samlAssertion, ServiceProviderEntityId);

			// return assertion subject
			return new ServiceProviderResponseRequestResult()
			{
				AssertionSubject = samlAssertion.Subject.NameId.Value,
				IdentityProvider = identityProvider
			};
		}

		private static XmlDocument GetSamlResponseDocument(string rawSAMLResponse)
		{
			var saml2Response = Encoding.UTF8.GetString(Convert.FromBase64String(rawSAMLResponse));

			// get saml2 response as xml
			var saml2Document = new XmlDocument();
			saml2Document.PreserveWhitespace = true;
			saml2Document.LoadXml(saml2Response);

			return saml2Document;
		}

		private static Saml2Assertion GetSaml2AssertionFromDocument(XmlDocument samlResponseDocument, X509Certificate2 trustedCertificate)
		{
			// get the assertions in the saml document
			var assertionNode = samlResponseDocument.DocumentElement.ChildNodes.OfType<XmlElement>().FirstOrDefault(element => element.LocalName.Equals("Assertion"));
			if (assertionNode == null)
			{
				throw new Exception("No assertions found in the SAML response.");
			}

			// read first assertion
			var assertionDocument = new XmlDocument();
			assertionDocument.PreserveWhitespace = true;
			assertionDocument.LoadXml(assertionNode.OuterXml);

			// validate that the assertion signature is valid
			if (!assertionDocument.IsDocumentSignatureValid(trustedCertificate))
			{
				throw new Exception("SAML assertion signature is not valid.");
			}

			// get saml2 assertion
			return new Saml2Serializer().ReadAssertion(XmlReader.Create(new StringReader(assertionDocument.OuterXml)));
		}

		private static void ValidateSaml2Assertion(Saml2Assertion assertion, string serviceProviderEntityId)
		{
			// check assertion audience to include the current service provider entity id (basically confirmed it's meant for this service provider)
			if (!assertion.Conditions.AudienceRestrictions.Any(audienceRestriction => audienceRestriction.Audiences.Contains(serviceProviderEntityId)))
			{
				throw new Exception("Assertion meant for different audience.");
			}

			// check assertion date constraints
			if (assertion.Conditions.NotBefore.HasValue && assertion.Conditions.NotBefore.Value > DateTime.UtcNow)
			{
				throw new Exception("Assertion not yet valid.");
			}
			if (assertion.Conditions.NotOnOrAfter.HasValue && assertion.Conditions.NotOnOrAfter.Value <= DateTime.UtcNow)
			{
				throw new Exception("Assertion expired.");
			}
		}
	}
}

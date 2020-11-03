using System;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.IdentityModel.Tokens.Saml2;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Saml;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Saml;
using System.Linq;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Microsoft.IdentityModel.Tokens;
using Gabriels.CRM.Common.Configuration;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	public class ServiceProviderBL : BaseBL, IServiceProviderBL
	{
		private const string ServiceProviderEntityId = "gts-xcelerate-sp-generic";

		private readonly IServiceProviderDAL _serviceProviderDAL;
		private readonly IIdentityProviderDAL _identityProviderDAL;
		private Saml2Assertion _saml2Assertion;
		private IApplicationConfigurationProvider _applicationConfigurationProvider;

		public string IssuerId { get; private set; }

		public IdentityProvider IdentityProvider { get; private set; }

		public ServiceProviderBL(IServiceProviderDAL serviceProviderDAL, IIdentityProviderDAL identityProviderDAL, IApplicationConfigurationProvider applicationConfigurationProvider)
		{
			_identityProviderDAL = identityProviderDAL;
			_serviceProviderDAL = serviceProviderDAL;
			_applicationConfigurationProvider = applicationConfigurationProvider;
		}

		public async Task ParseSamlResponseAsync(string rawSamlResponseString)
		{
			if (string.IsNullOrEmpty(rawSamlResponseString))
			{
				throw new ArgumentException("Empty SAML document.", "rawSamlResponseString");
			}

			var saml2ResponseDocument = GetSamlResponseDocument(rawSamlResponseString);

			// get issuer node from the document
			var issuerNode = saml2ResponseDocument.DocumentElement != null ? saml2ResponseDocument.DocumentElement.ChildNodes.OfType<XmlElement>().FirstOrDefault(element => element.LocalName.Equals("Issuer")) : null;
			if (issuerNode == null || string.IsNullOrEmpty(issuerNode.InnerText))
			{
				throw new Exception("SAML response document is missing the issuer details.");
			}
			IssuerId = issuerNode.InnerText;


			// get the identity provider info for the issuer id
			var identityProviderInfo = await _identityProviderDAL.GetIdentityProviderInfoAsync(IssuerId);
			if (identityProviderInfo == null)
			{
				throw new Exception("The SAML response is issued by an unrecognized identity provider.");
			}
			IdentityProvider = Mapper.Map<IdentityProvider>(identityProviderInfo);


			// validate that the document is signed correctly and that the signature is trusted (matches the identity provider certificate if exists)
			if (!saml2ResponseDocument.IsDocumentSignatureValid(IdentityProvider.Certificate, IdentityProvider.AllowUnsignedSamlResponse))
			{
				throw new Exception("Invalid SAML response document signature.");
			}

			// get assertion from the saml response
			_saml2Assertion = GetSaml2AssertionFromDocument(saml2ResponseDocument, IdentityProvider.Certificate);
		}

		public void ValidateSaml2Assertion()
		{
			// check assertion audience to include the current service provider entity id (basically confirmed it's meant for this service provider)
			if (_saml2Assertion.Conditions.AudienceRestrictions.Count > 0 && !_saml2Assertion.Conditions.AudienceRestrictions.Any(audienceRestriction => audienceRestriction.Audiences.Contains(ServiceProviderEntityId)))
			{
				throw new Exception("Assertion meant for different audience.");
			}

			// check assertion date constraints
			if (_saml2Assertion.Conditions.NotBefore.HasValue && _saml2Assertion.Conditions.NotBefore.Value > DateTime.UtcNow.AddMinutes(_applicationConfigurationProvider.GetSamlSkewMinutes()))
			{
				throw new SecurityTokenValidationException("Assertion not yet valid.");
			}
			if (_saml2Assertion.Conditions.NotOnOrAfter.HasValue && _saml2Assertion.Conditions.NotOnOrAfter.Value <= DateTime.UtcNow)
			{
				throw new SecurityTokenValidationException("Assertion expired.");
			}
		}

		public string GetSaml2AssertionSubject()
		{
			// if no nameid format, then return null
			if (string.IsNullOrEmpty(IdentityProvider.NameIdFormat))
			{
				return null;
			}

			// if the identity provider name-id format is claims based
			if (IdentityProvider.NameIdFormat.StartsWith("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/"))
			{
				// get the first attribute statement that has an attribute with the name-id format required by the identity provider
				var matchingAttributeStatement = _saml2Assertion.Statements.OfType<Saml2AttributeStatement>()
						.FirstOrDefault(attributeStatement => attributeStatement.Attributes.Any(attribute => attribute.Name.Equals(IdentityProvider.NameIdFormat) && attribute.Values.Any()));

				var nameIdFormatAttribute = matchingAttributeStatement != null ? matchingAttributeStatement.Attributes.FirstOrDefault(attribute => attribute.Name.Equals(IdentityProvider.NameIdFormat)) : null;
				if (nameIdFormatAttribute != null)
				{
					return nameIdFormatAttribute.Values.First();
				}
			}

			// for non claims based identity provider, the subject should be in the subject node
			if (IdentityProvider.NameIdFormat == "urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress")
			{
				return _saml2Assertion.Subject.NameId.Value;
			}

			return null;
		}

		public async Task<int> GetIdAppUserFromAssertionSubjectAsync(string samlAssertionSubject)
		{
			return await _serviceProviderDAL.GetIdAppUserByEmailAsync(samlAssertionSubject, IdentityProvider.IdWebsite);
		}



		private static XmlDocument GetSamlResponseDocument(string samlResponseString)
		{
			// get saml2 response as xml
			var saml2Document = new XmlDocument { PreserveWhitespace = true };
			saml2Document.LoadXml(samlResponseString);

			return saml2Document;
		}

		private static Saml2Assertion GetSaml2AssertionFromDocument(XmlDocument samlResponseDocument, X509Certificate2 trustedCertificate)
		{
			// get the assertions in the saml document
			var assertionNode = samlResponseDocument.DocumentElement != null ? samlResponseDocument.DocumentElement.ChildNodes.OfType<XmlElement>().FirstOrDefault(element => element.LocalName.Equals("Assertion")) : null;

			if (assertionNode == null)
			{
				throw new Exception("No assertions found in the SAML response.");
			}

			// read first assertion
			var assertionDocument = new XmlDocument { PreserveWhitespace = true };
			assertionDocument.LoadXml(assertionNode.OuterXml);

			// validate that the assertion signature is valid
			if (!assertionDocument.IsDocumentSignatureValid(trustedCertificate))
			{
				throw new Exception("SAML assertion signature is not valid.");
			}

			// get saml2 assertion
			using (var stringReader = new StringReader(assertionDocument.OuterXml))
			{
				using (var xmlReader = XmlReader.Create(stringReader))
				{
					return new Saml2Serializer().ReadAssertion(xmlReader);
				}
			}
		}
	}
}

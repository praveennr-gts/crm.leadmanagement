using System.Xml;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using Castle.Components.DictionaryAdapter.Xml;

namespace Gabriels.CRM.Common.SAML
{
    /// <summary>
    /// Methods specific to interacting with certificate on the machine
    /// </summary>
    public class CertificateUtility
    {

        /// <summary>
        /// Use an X509 certificate to append a computed signature to an XML serialized Response
        /// </summary>
        /// <param name="xmlSerializedSamlResponse"></param>
        /// <param name="referenceUri">Assertion ID from SAML Response</param>
        /// <param name="signingCert">X509 Certificate for signing</param>
       
        public static void AppendSignatureToXmlDocument(ref XmlDocument xmlSerializedSamlResponse, string referenceUri, X509Certificate2 signingCert)
        {
            var ns = new XmlNamespaceManager(xmlSerializedSamlResponse.NameTable);
            ns.AddNamespace("saml", "urn:oasis:names:tc:SAML:2.0:assertion");
            ns.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
            var xeAssertion = xmlSerializedSamlResponse.DocumentElement.SelectSingleNode("saml:Assertion", ns) as XmlElement;

            //SignedXml signedXML = new SignedXml(XMLSerializedSAMLResponse);
	        var signedXml = new SignedXml(xeAssertion)
	        {
		        SigningKey = signingCert.PrivateKey
	        };

	        signedXml.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigExcC14NTransformUrl;

	        var reference = new Reference
	        {
		        Uri = referenceUri
	        };
	        reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
            reference.AddTransform(new XmlDsigExcC14NTransform());
            signedXml.AddReference(reference);
            var keyInfo = new KeyInfo();
            var keyData = new KeyInfoX509Data(signingCert);
            keyInfo.AddClause(keyData);
            signedXml.KeyInfo = keyInfo;

            signedXml.ComputeSignature();

            var signature = signedXml.GetXml();
			signature.Prefix = "ds";
			foreach (XmlNode n in signature.SelectNodes("//*"))
			{
				n.Prefix = "ds";
			}
            xmlSerializedSamlResponse.DocumentElement.SelectSingleNode("saml:Assertion", ns).PrependChild(signature);
        }
    }
}
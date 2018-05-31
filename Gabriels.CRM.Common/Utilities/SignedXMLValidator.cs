using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Gabriels.CRM.Common.Utilities
{
	public static class SignedXmlValidator
	{
		/// <summary>
		/// Helper method to check if an XML document's signature is valid and optionally if the signing certificate is trusted.
		/// </summary>
		/// <param name="document">The <see cref="XmlDocument"/> whose signature to validate.</param>
		/// <param name="trustedCertificate">A trusted certificate to validate the <paramref name="document"/> signature against. 
		/// If provided, the public key of the certificate used to sign the <paramref name="document"/> should match the public key of the trusted certificate.
		/// If not provided, then the <paramref name="document"/> signature is considered to be trusted.
		/// </param>
		/// <param name="unsignedDocumentIsValid">Specifies if a document without signature is considered valid.</param>
		/// <returns>Returns true if the document is signed and the signature is valid, and optionally checks whether the signature is trusted (if <paramref name="trustedCertificate"/> is specified).</returns>
		public static bool IsDocumentSignatureValid(this XmlDocument document, X509Certificate2 trustedCertificate = null, bool acceptUnsignedDocuments = false)
		{
			// get signatures in the document
			var signatures = document.DocumentElement == null 
				? null 
				: document.DocumentElement.ChildNodes.OfType<XmlElement>().Where(element => element.LocalName.Equals("Signature")).ToList();

			// if no signatures
			if (signatures == null || signatures.Count == 0)
			{
				if (acceptUnsignedDocuments)
				{
					return true;
				}

				throw new Exception("No signatures found to validate the XML Document.");
			}

			// if multiple signatures
			if (signatures.Count > 1)
			{
				throw new Exception("Multiple signatures found in the XML Document.");
			}

			// create a new signed xml from the original document and load the signature
			var signedXml = new SignedXml(document);
			signedXml.LoadXml(signatures[0]);

			// check that the document is correctly signed
			if (!signedXml.CheckSignature())
			{
				return false;
			}

			// if no trusted certificate provided, then we can't check the authenticity of the key used to sign the document
			// against a trusted source (meaning the signature used to sign the document may be one we don't necessarily trust)
			// so we return true as we validated that the document is correctly signed
			if (trustedCertificate == null)
			{
				return true;
			}

			// extract document's signing certificate
			var x509Data = signedXml.Signature.KeyInfo.OfType<KeyInfoX509Data>().First();
			var documentCertificate = x509Data.Certificates[0] as X509Certificate2;

			if (documentCertificate == null)
			{
				throw new Exception("Certificate enclosed in the document is not a valid X509 certificate.");
			}

			// get document certiticate public key data
			var documentCertificatePublicKey = BitConverter.ToString(documentCertificate.GetPublicKey());

			// get trusted certificate public key data
			var trustedCertificatePublicKey = BitConverter.ToString(trustedCertificate.GetPublicKey());

			// check that the trusted certificate's public key is the same as the public key of the certificate included in the document (with which the document was signed)
			return trustedCertificatePublicKey.Equals(documentCertificatePublicKey);
		}
	}
}

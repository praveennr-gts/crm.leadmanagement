using System.Xml.Serialization;

namespace Gabriels.CRM.BusinessLayer.Entities.Saml.XpressDocs
{
	[XmlRoot(ElementName = "order")]
	public class XpressDocsPrintOrder
	{
		[XmlElement(ElementName = "sessionid")]
		public string Sessionid { get; set; }

		[XmlElement(ElementName = "externalOrderId")]
		public string ExternalOrderId { get; set; }

		[XmlElement(ElementName = "productid")]
		public string Productid { get; set; }

		[XmlElement(ElementName = "templatekey")]
		public string Templatekey { get; set; }

		[XmlElement(ElementName = "pdfUrl")]
		public string PdfUrl { get; set; }
	}
}

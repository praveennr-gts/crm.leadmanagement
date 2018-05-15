using System.Xml.Serialization;

namespace Gabriels.CRM.BusinessLayer.Entities.PrintProviders.XpressDocs
{
	/* expected XML looks like:
	<result>
		<orderid>7599809</orderid>
		<externalOrderId>RL1234</externalOrderId>
		<redirectUrl>http%3A%2F%2Fwww.stage.xpressdocs.com%2Fnext%2Fdistribution.php%3Fid_order%3D7599809%26uuid%3Dafe3abe5146207eec4892e9c382b4c48d46f49a4</redirectUrl>
		<status>SUCCESS</status>
		<code/>
		<message/>
		<severity/>
	</result>
	*/

	[XmlRoot(ElementName = "result")]
	public class XpressDocsPrintOrderApiResult
	{
		[XmlElement(ElementName = "orderid")]
		public string OrderId;

		[XmlElement(ElementName = "externalOrderId")]
		public string ExternalOrderId;

		[XmlElement(ElementName = "redirectUrl")]
		public string RedirectUrl;

		[XmlElement(ElementName = "status")]
		public string Status;

		[XmlElement(ElementName = "code")]
		public string Code;

		[XmlElement(ElementName = "message")]
		public string Message;

		[XmlElement(ElementName = "severity")]
		public string Severity;
	}
}

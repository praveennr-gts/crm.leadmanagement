namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	public class cXMLHeaderSender
	{

		/// <remarks/>
		[System.Xml.Serialization.XmlElement(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public string UserAgent { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlElement("Credential")]
		public Credential Credential { get; set; }
	}
}

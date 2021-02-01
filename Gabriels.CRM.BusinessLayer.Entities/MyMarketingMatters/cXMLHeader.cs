namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	public class cXMLHeader
	{
		/// <remarks/>

		[System.Xml.Serialization.XmlElement("From", typeof(cXMLFromTo), IsNullable = false)]
		public cXMLFromTo From { get; set; }

		/// <remarks/>

		[System.Xml.Serialization.XmlElement("To", typeof(cXMLFromTo), IsNullable = false)]
		public cXMLFromTo To { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlElement("Sender", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLHeaderSender Sender { get; set; }
	}
}

namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
    [System.Serializable]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot(Namespace = "", IsNullable = false)]
    public class cXML
    {

		/// <remarks/>
		[System.Xml.Serialization.XmlElement("Header", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLHeader Header { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlElement("Request", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLRequest Request { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlElement("Response", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLResponse Response { get; set; }
		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute]
		public string PayloadId { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute]
		public string Timestamp { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute]
		public string Version { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute(Form = System.Xml.Schema.XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
		public string Lang { get; set; }
	}
}

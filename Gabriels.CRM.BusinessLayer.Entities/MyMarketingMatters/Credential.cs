namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	[System.Xml.Serialization.XmlRoot(Namespace = "", IsNullable = false)]
	public class Credential
	{
		/// <remarks/>
		[System.Xml.Serialization.XmlElement(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public string Identity { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlElement(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public string SharedSecret { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute]
		public string Domain { get; set; }
	}
}

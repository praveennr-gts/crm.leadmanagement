namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	public class cXMLFromTo
	{
		[System.Xml.Serialization.XmlElement("Credential", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public Credential Credential { get; set; }
	}
}

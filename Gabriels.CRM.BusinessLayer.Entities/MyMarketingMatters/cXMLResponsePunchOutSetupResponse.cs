namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	public class cXMLResponsePunchOutSetupResponse
	{
		[System.Xml.Serialization.XmlElement("StartPage", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLResponsePunchOutSetupResponseStartPage StartPage { get; set; }

	}
}

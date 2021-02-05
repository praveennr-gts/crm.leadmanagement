namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	public class cXMLResponse
	{

		/// <remarks/>
		[System.Xml.Serialization.XmlElement("PunchOutSetupResponse", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLResponsePunchOutSetupResponse PunchOutSetupResponse { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlElement("Status", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLResponseStatus Status { get; set; }
	}
}

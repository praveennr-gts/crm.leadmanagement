namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	public partial class cXMLRequest
	{

		/// <remarks/>
		[System.Xml.Serialization.XmlElement("PunchOutSetupRequest", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLRequestPunchOutSetupRequest PunchOutSetupRequest { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute]
		public string DeploymentMode { get; set; }
	}
}

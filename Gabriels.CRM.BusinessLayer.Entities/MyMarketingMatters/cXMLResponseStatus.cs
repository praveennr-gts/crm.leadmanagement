namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	public class cXMLResponseStatus
	{
		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute]
		public string Code { get; set; }
		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute]
		public string Text { get; set; }
	}
}

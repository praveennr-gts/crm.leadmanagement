namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
	[System.Serializable]
	[System.Xml.Serialization.XmlType(AnonymousType = true)]
	public class cXMLRequestPunchOutSetupRequestExtrinsic
	{

		/// <remarks/>
		[System.Xml.Serialization.XmlAttribute]
		public string Name { get; set; }

		/// <remarks/>
		[System.Xml.Serialization.XmlText]
		public string Value { get; set; }
	}
}

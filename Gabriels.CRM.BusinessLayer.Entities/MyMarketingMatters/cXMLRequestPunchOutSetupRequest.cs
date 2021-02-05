using System.Xml;
using System.Xml.Serialization;

namespace Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters
{
    [System.Serializable]
    [XmlType(AnonymousType = true)]
    public class cXMLRequestPunchOutSetupRequest
    {
        private string _value;

        [XmlIgnore]
        public string Extra { get; set; }

        /// <remarks/>
        [XmlElement(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public string BuyerCookie { get; set; }

		/// <remarks/>
		[XmlElement("Extrinsic", Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = true)]
		public cXMLRequestPunchOutSetupRequestExtrinsic[] Extrinsic { get; set; }

		/// <remarks/>
		[XmlElement("BrowserFormPost", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		public cXMLRequestPunchOutSetupRequestBrowserFormPost BrowserFormPost { get; set; }

		/// <remarks/>
		[XmlArray(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
		[XmlArrayItem("ItemID", typeof(cXMLRequestPunchOutSetupRequestSelectedItemItemID), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
		public cXMLRequestPunchOutSetupRequestSelectedItemItemID[] SelectedItem { get; set; }

		/// <remarks/>
		[XmlAttribute()]
		public string Operation { get; set; }


		[XmlText]
        public XmlNode[] CDataContent
        {
            get
            {
                return new XmlNode[] { (new XmlDocument()).CreateCDataSection(Extra) };
            }
            set
            {
                _value = "";
            }
        }
    }
}

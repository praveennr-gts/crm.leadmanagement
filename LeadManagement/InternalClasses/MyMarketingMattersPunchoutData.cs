using System.Xml.Serialization;
using System.Xml;

namespace Gabriels.CRM.LeadManagement
{
    [System.SerializableAttribute()]   
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class Credential
    {

        private string identityField;
        private string sharedSecretField;
        private string domainField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public string Identity
        {
            get
            {
                return this.identityField;
            }
            set
            {
                this.identityField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public string SharedSecret
        {
            get
            {
                return this.sharedSecretField;
            }
            set
            {
                this.sharedSecretField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string domain
        {
            get
            {
                return this.domainField;
            }
            set
            {
                this.domainField = value;
            }
        }
    }
  
    [System.SerializableAttribute()]    
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class cXML
    {

        private cXMLHeader headerField;
        private cXMLRequest requestField;
        private string payloadIDField;
        private string timestampField;
        private string versionField;
        private string langField;
        private cXMLResponse responseField; 

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Header", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLHeader Header
        {
            get
            {
                return this.headerField;
            }
            set
            {
                this.headerField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Request", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLRequest Request
        {
            get
            {
                return this.requestField;
            }
            set
            {
                this.requestField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Response", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLResponse Response
        {
            get
            {
                return this.responseField;
            }
            set
            {
                this.responseField = value;
            }
        }
        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string payloadID
        {
            get
            {
                return this.payloadIDField;
            }
            set
            {
                this.payloadIDField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string timestamp
        {
            get
            {
                return this.timestampField;
            }
            set
            {
                this.timestampField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string version
        {
            get
            {
                return this.versionField;
            }
            set
            {
                this.versionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(Form = System.Xml.Schema.XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
        public string lang
        {
            get
            {
                return this.langField;
            }
            set
            {
                this.langField = value;
            }
        }
    }

    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLFromTo
    {
        private Credential credential;
        [System.Xml.Serialization.XmlElementAttribute("Credential", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public Credential Credential
        {
            get
            {
                return this.credential;
            }
            set
            {
                this.credential = value;
            }
        }

    }

    [System.SerializableAttribute()]    
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLHeader
    {

       
        private cXMLHeaderSender senderField;
        private cXMLFromTo fromField;
        private cXMLFromTo toField;
        /// <remarks/>

        [System.Xml.Serialization.XmlElementAttribute("From", typeof(cXMLFromTo),  IsNullable = false)]
        public cXMLFromTo From
        {
            get
            {
                return this.fromField;
            }
            set
            {
                this.fromField = value;
            }
        }

        /// <remarks/>

        [System.Xml.Serialization.XmlElementAttribute("To", typeof(cXMLFromTo), IsNullable = false)]
        public cXMLFromTo To
        {
            get
            {
                return this.toField;
            }
            set
            {
                this.toField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Sender", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLHeaderSender Sender
        {
            get
            {
                return this.senderField;
            }
            set
            {
                this.senderField = value;
            }
        }
    }

    [System.SerializableAttribute()]   
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLHeaderSender
    {

        private string userAgentField;
        private Credential credentialField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public string UserAgent
        {
            get
            {
                return this.userAgentField;
            }
            set
            {
                this.userAgentField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Credential")]
        public Credential Credential
        {
            get
            {
                return this.credentialField;
            }
            set
            {
                this.credentialField = value;
            }
        }
    }

    [System.SerializableAttribute()]   
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLRequest
    {

        private cXMLRequestPunchOutSetupRequest punchOutSetupRequestField;
        private string deploymentModeField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("PunchOutSetupRequest", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLRequestPunchOutSetupRequest PunchOutSetupRequest
        {
            get
            {
                return this.punchOutSetupRequestField;
            }
            set
            {
                this.punchOutSetupRequestField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string deploymentMode
        {
            get
            {
                return this.deploymentModeField;
            }
            set
            {
                this.deploymentModeField = value;
            }
        }
    }

    [System.SerializableAttribute()]   
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLRequestPunchOutSetupRequest
    {
        private string buyerCookieField;
        private string _value;
        [XmlIgnore]
        public string Extra { get; set; }

        private cXMLRequestPunchOutSetupRequestExtrinsic[] extrinsicField;
        private cXMLRequestPunchOutSetupRequestBrowserFormPost browserFormPostField;
        private cXMLRequestPunchOutSetupRequestSelectedItemItemID[] selectedItemField;

        private string operationField;
       
        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public string BuyerCookie
        {
            get
            {
                return this.buyerCookieField;
            }
            set
            {
                this.buyerCookieField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Extrinsic", Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = true)]
        public cXMLRequestPunchOutSetupRequestExtrinsic[] Extrinsic
        {
            get
            {
                return this.extrinsicField;
            }
            set
            {
                this.extrinsicField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("BrowserFormPost", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLRequestPunchOutSetupRequestBrowserFormPost BrowserFormPost
        {
            get
            {
                return this.browserFormPostField;
            }
            set
            {
                this.browserFormPostField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        [System.Xml.Serialization.XmlArrayItemAttribute("ItemID", typeof(cXMLRequestPunchOutSetupRequestSelectedItemItemID), Form = System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = false)]
        public cXMLRequestPunchOutSetupRequestSelectedItemItemID[] SelectedItem
        {
            get
            {
                return this.selectedItemField;
            }
            set
            {
                this.selectedItemField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string operation
        {
            get
            {
                return this.operationField;
            }
            set
            {
                this.operationField = value;
            }
        }


        [XmlText]
        public XmlNode[] CDataContent 
        {
            get
            {
                return  new XmlNode[] { (new XmlDocument()).CreateCDataSection(this.Extra) };
            }
            set
            {
                this._value = "";
            }           
        }

    }

    [System.SerializableAttribute()]    
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLRequestPunchOutSetupRequestExtrinsic
    {

        private string nameField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLRequestPunchOutSetupRequestBrowserFormPost
    {

        private string uRLField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public string URL
        {
            get
            {
                return this.uRLField;
            }
            set
            {
                this.uRLField = value;
            }
        }
    }

    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLRequestPunchOutSetupRequestSelectedItemItemID
    {

        private string supplierPartIDField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public string SupplierPartID
        {
            get
            {
                return this.supplierPartIDField;
            }
            set
            {
                this.supplierPartIDField = value;
            }
        }
    }
    
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLResponsePunchOutSetupResponse
    {
        
        private cXMLResponsePunchOutSetupResponseStartPage startPage;
        
        
        [System.Xml.Serialization.XmlElementAttribute("StartPage", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLResponsePunchOutSetupResponseStartPage StartPage
        {
            get
            {
                return this.startPage;
            }
            set
            {
                this.startPage = value;
            }
        }

    }

    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLResponsePunchOutSetupResponseStartPage    {

        private string uRLField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public string URL
        {
            get
            {
                return this.uRLField;
            }
            set
            {
                this.uRLField = value;
            }
        }
    }

    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLResponseStatus    {

        private string responseStatusCodeField;
        private string responseStatusTextField;
        

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string code
        {
            get
            {
                return this.responseStatusCodeField;
            }
            set
            {
                this.responseStatusCodeField = value;
            }
        }
        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string text
        {
            get
            {
                return this.responseStatusTextField;
            }
            set
            {
                this.responseStatusTextField = value;
            }
        }
    }
   
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class cXMLResponse
    {

        private cXMLResponsePunchOutSetupResponse punchOutSetupResponseField;
        private cXMLResponseStatus responseStatusField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("PunchOutSetupResponse", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLResponsePunchOutSetupResponse PunchOutSetupResponse
        {
            get
            {
                return this.punchOutSetupResponseField;
            }
            set
            {
                this.punchOutSetupResponseField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Status", Form = System.Xml.Schema.XmlSchemaForm.Unqualified)]
        public cXMLResponseStatus Status
        {
            get
            {
                return this.responseStatusField;
            }
            set
            {
                this.responseStatusField = value;
            }
        }
    }
}

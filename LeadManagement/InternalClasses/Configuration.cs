using System;
using System.Collections.Generic;
using System.Data;
using System.IO;


namespace Gabriels.CRM.LeadManagement
{
    public class Configuration
    {
        #region Fields and Properties
        /// <summary>
        /// Used to set configuration options for user
        /// </summary>
        public string JSONConfiguration { get; set; }

        public Dictionary<string, string> templates { get; set; }
        private Dictionary<string, object> _options = new Dictionary<string, object>();
        
        //public Dictionary<string, object> Options
        //{
        //    get { return _options; }
        //}

        private object _defaultConfiguration =
            new
                {
                    host = "",
                    isMobile = false,
                    tplBaseUrl = "/includes/templates/",
                    allowChildContactsPerAccount = false,
                    enableGTS = false,
                    enableDripMarketing = false, 
                    enableSingleAccount = false,
                    enablePocketListing = false,
                    enableReporting = true,
                    enableDeal = true,
                    enablePropertyWebsite = false,
                    enablePropertyDomain = false,
                    allowGoogleSync = false,
                    allowAgentAccessBrokerContacts = false,
                    enableLeadDocuments = false,
                    enablePremiumBrochureProcessing = true,
                    enableContactManager = true,
                    enableLeadListingAlert = true,
                    enableXcelerateConnect = false,
                    enableExpiredListingsOnLoad = false,
                    enableLeadCalendar = false,
                    enableBHS=false,
                    enableServiceProvider=false,
                    enableListingImpression = false,
                    enableShowings = true,
                    enableLocalCurrency = false,
                    enableListingWorkflow = false,
                    enableListingExpense = false,
                    enableTemplateStudio = false,
                    enableMessageCenter = false,
                    enableNewListingsWidget = false,
                    allowAgentDeleteLead = false,
                    allowAgentAccessBrokerListings=false,
                    enableListingEnhancement=false,
                    enableListingNotes = false,
                    enableListingDocumentPrintOrder = false,
                    enableMassEmailAudit = false,
                    enableAdminV4SSO=false,
                    enableSendEmailUsingTemplateStudio = false,
                    enableRSVP = false,
                    enableProjectManager = false,
                    enableAgentContactGroup = false,
                    enableOpenHouse = false,
                    enableSendSMSToLead=false,
                    enableShowLeadDeals = false,
                    enableAssistanceOnDemandManager=false,
                    enablePropertyMarketingImageUpload = false,
                    enablePrintOrderRadiusSupport = false,
                    enableApprovalQueue  = false
            };
        #endregion

        #region Constructor
        public Configuration(string Configuration = null, Website Website = null, int IdAccountGroup = -1, int IdAccount = -1)
        {

            Dictionary<string, object> c = String.IsNullOrEmpty(Configuration) ?
                    new Dictionary<string, object>()
                    : (Dictionary<string, object>)LeadManagementHelper.Deserialize(Configuration, typeof(Dictionary<string, object>)); ;

            int IdWebsite = (Website == null) ? -1 : Website.IdWebsite;

            string WebsiteName = (Website == null) ? "" : Website.WebsiteUrl.Replace("www.","").Split('?')[0];
            
            if (IdAccount > -1 && IdAccountGroup > -1)
            {
                c.Add("leadType", LeadController.GetLeadType(IdAccountGroup, IdAccount, WebsiteName));
                c.Add("leadFlag", LeadController.GetLeadFlag(IdAccountGroup, IdAccount));
                c.Add("leadStatus", LeadController.GetLeadStatus(IdAccountGroup, IdAccount));
            }

            if (LeadManagementHelper.CustomTemplateCollection.ContainsKey(IdWebsite))
            {
                templates = LeadManagementHelper.CustomTemplateCollection[IdWebsite];
                c.Add("templates", templates);
            }

            if(c.Count>0)
            {
                Configuration = LeadManagementHelper.Serialize(c);
            }
            

            JSONConfiguration = (string.IsNullOrEmpty(Configuration)
                                     ? LeadManagementHelper.Serialize(_defaultConfiguration)
                                     : Configuration);
            
            Dictionary<string, object> temp = (Dictionary<string, object>)LeadManagementHelper.Deserialize(JSONConfiguration, typeof(Dictionary<string, object>));
            foreach (string key in temp.Keys)
            {
                _options.Add(key.ToLower(), temp[key]);
            }
        }

        #endregion

        #region Access Methods
        public int GetInt(string Key)
        {
            try
            {
                return Convert.ToInt32(_options[Key.ToLower()]); ;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public string GetString(string Key)
        {
            try
            {
                return Convert.ToString(_options[Key.ToLower()]);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public bool GetBool(string Key)
        {
            if(Exists(Key))
            {
                return Convert.ToBoolean(_options[Key.ToLower()]);
            }
            return false;
        }
        public bool Exists(string Key)
        {
            return _options.ContainsKey(Key.ToLower());

        }
        #endregion
    }



}

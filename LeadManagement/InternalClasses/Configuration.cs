using System;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using LeadManagement.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Gabriels.CRM.LeadManagement
{
    public class Configuration
    {
        #region Fields and Properties

        /// <summary>
        /// Used to set configuration options for user.
        /// </summary>
        public string JsonConfiguration => JsonConvert.SerializeObject(_currentConfiguration);

		/// <summary>
		/// List of options and their values.
		/// </summary>
	    private readonly Dictionary<string, object> _currentConfiguration;

		/// <summary>
		/// Default configuration options and their values.
		/// </summary>
	    private readonly Dictionary<string, object> _defaultConfiguration = new Dictionary<string, object>
	    {
		    {"host", ""},
		    {"isMobile", false},
		    {"tplBaseUrl", "/includes/templates/"},
		    {"allowChildContactsPerAccount", false},
		    {"enableGTS", false},
		    {"enableDripMarketing", false},
		    {"enableSingleAccount", false},
		    {"enablePocketListing", false},
		    {"enableReporting", true},
		    {"enableDeal", true},
		    {"enablePropertyWebsite", false},
		    {"enablePropertyDomain", false},
		    {"allowGoogleSync", false},
		    {"allowAgentAccessBrokerContacts", false},
		    {"enableLeadDocuments", false},
		    {"enablePremiumBrochureProcessing", true},
		    {"enableContactManager", true},
		    {"enableLeadListingAlert", true},
		    {"enableXcelerateConnect", false},
		    {"enableExpiredListingsOnLoad", false},
		    {"enableLeadCalendar", false},
		    {"enableBHS", false},
		    {"enableServiceProvider", false},
		    {"enableListingImpression", false},
		    {"enableShowings", true},
		    {"enableLocalCurrency", false},
		    {"enableListingWorkflow", false},
		    {"enableListingExpense", false},
		    {"enableTemplateStudio", false},
		    {"enableMessageCenter", false},
		    {"enableNewListingsWidget", false},
		    {"allowAgentDeleteLead", false},
		    {"allowAgentAccessBrokerListings", false},
		    {"enableListingEnhancement", false},
		    {"enableListingNotes", false},
		    {"enableListingDocumentPrintOrder", false},
		    {"enableMassEmailAudit", false},
		    {"enableAdminV4SSO", false},
		    {"enableSendEmailUsingTemplateStudio", false},
		    {"enableRSVP", false},
		    {"enableProjectManager", false},
		    {"enableAgentContactGroup", false},
		    {"enableOpenHouse", false},
		    {"enableSendSMSToLead", false},
		    {"enableShowLeadDeals", false},
		    {"enableAssistanceOnDemandManager", false},
		    {"enablePropertyMarketingImageUpload", false},
		    {"enablePrintOrderRadiusSupport", false},
		    {"enableApprovalQueue", false}
	    };

        #endregion

        #region Constructor

        public Configuration(string configuration = "{}", Website website = null, int idAccountGroup = -1, int idAccount = -1)
        {
			// get the current site configuration
	        var currentSiteConfiguration = SiteSettings.Current;

			// parse the seed configuration
			var configurationJson = JObject.Parse(configuration);

			// get id website
            var idWebsite = website?.IdWebsite ?? (currentSiteConfiguration.IdWebsite == 0 ? -1 : currentSiteConfiguration.IdWebsite);
            var websiteName = website == null ? "" : website.WebsiteUrl.Replace("www.", "").Split('?')[0];
            
			// if account and account group are specified
            if (idAccount > -1 && idAccountGroup > -1)
            {
				configurationJson.Add("leadType", JToken.FromObject(LeadController.GetLeadType(idAccount, idAccountGroup, websiteName)));
				configurationJson.Add("leadFlag", JToken.FromObject(LeadController.GetLeadFlag(idAccount, idAccountGroup)));
				configurationJson.Add("leadStatus", JToken.FromObject(LeadController.GetLeadStatus(idAccount, idAccountGroup)));
            }

			// add website custom templates if they exist
            if (LeadManagementHelper.CustomTemplateCollection.ContainsKey(idWebsite))
            {
                var templates = LeadManagementHelper.CustomTemplateCollection[idWebsite];
				configurationJson.Add("templates", JToken.FromObject(templates));
            }

			// add site settings configuration
			configurationJson.Add("siteSettings", JObject.FromObject(SiteSettings.Current));

			// get the default configuration JSON
			var defaultConfigurationJson = JObject.FromObject(_defaultConfiguration);

			// merge account features with user features
			defaultConfigurationJson.Merge(configurationJson, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Union });

			// set the current configuration
	        _currentConfiguration = defaultConfigurationJson.ToObject<Dictionary<string, object>>();
        }

		#endregion
		
		#region Access Methods

		public bool GetBool(string key)
        {
	        return Exists(key) && Convert.ToBoolean(_currentConfiguration[key]);
        }

	    public bool Exists(string key)
        {
            return _currentConfiguration.ContainsKey(key);
        }

        #endregion
    }
}

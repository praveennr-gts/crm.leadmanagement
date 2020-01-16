using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
    public class Configuration : IBusinessEntity
    {
	    /// <summary>
	    /// List of options and their values.
	    /// </summary>
	    public Dictionary<string, object> Current { get; set; }

	    /// <summary>
		/// Default configuration options and their values.
		/// </summary>
	    public static readonly Dictionary<string, object> DefaultConfiguration = new Dictionary<string, object>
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
		    {"allowExchangeSync", false},		   
		    {"allowExchangeServerSync", false},		   
		    {"enableLeadDocuments", false},
		    {"enablePremiumBrochureProcessing", true},
		    {"enableContactManager", true},
		    {"enableLeadListingAlert", true},
		    {"enableXcelerateConnect", false},
		    {"enableExpiredListingsOnLoad", false},
			{"enableContractSignedListingsOnLoad", false},
			{"enableTemporaryOffMarketListingsOnLoad", false},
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
		    {"enableOpenHouse", false},
		    {"enableSendSMSToLead", false},
		    {"enableShowLeadDeals", false},
		    {"enableAssistanceOnDemandManager", false},
		    {"enablePropertyMarketingImageUpload", false},
		    {"enablePrintOrderRadiusSupport", false},
		    {"enableApprovalQueue", false},
			{"enableYapmoIntegration", false},
			{"enableSalesPipelineWidget", true },
			{"enableMarketPulseWidget", true },
			{"enableSearchContactsByConsultant", false },
			{"enableCrossMarketing", false },
			{"enableLeadAssignmentWidget", false },
			{"enableMatchingBuyer", true },
			{"enableFollowUpLead", true },
			{"enableLeadSummaryWidget", true },
			{"enableWidgetsStatsWidget", true },
			{"enableDuplicatedContactWidget", false },
			{"enableDuplicatedContactsNotificationWidget", false },
			{"enableRecentInquiriesWidget", true },
			{"enableCalendarWidget", true },
			{"enableNewsWidget", true },
			{"enableListingTemplateGeneration", true }
		};
    }
}

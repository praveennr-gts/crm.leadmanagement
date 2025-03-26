using Gabriels.CRM.BusinessLayer.Entities.Base;
using System.Collections.Generic;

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
			{ "allowAgentAccessBrokerListings", false },
			{ "allowAgentDeleteLead", false },
			{ "allowChildContactsPerAccount", false },
			{ "allowExchangeServerSync", false },
			{ "allowExchangeSync", false },
			{ "allowGoogleSync", false },
			{ "enableAdminV4SSO", false },
			{ "enableApprovalQueue", false },
			{ "enableAssistanceOnDemandManager", false },
			{ "enableBHS", false },
			{ "enableCalendarWidget", true },
			{ "enableContactManager", true },
			{ "enableContractSignedListingsOnLoad", false },
			{ "enableCrossMarketing", false },
			{ "enableDeal", true },
			{ "enableDripMarketing", false },
			{ "enableDuplicatedContactsNotificationWidget", false },
			{ "enableDuplicatedContactWidget", false },
			{ "enableExpiredListingsOnLoad", false },
			{ "enableFollowUpLead", true },
			{ "enableGTS", false },
			{ "enableLeadAssignmentWidget", false },
			{ "enableLeadCalendar", false },
			{ "enableLeadDocuments", false },
			{ "enableLeadListingAlert", true },
			{ "enableLeadSummaryWidget", true },
			{ "enableListingDocumentPrintOrder", false },
			{ "enableListingEnhancement", false },
			{ "enableListingExpense", false },
			{ "enableListingImpression", false },
			{ "enableListingNotes", false },
			{ "enableListingTemplateGeneration", true },
			{ "enableListingWorkflow", false },
			{ "enableLocalCurrency", false },
			{ "enableMarketingAutomation", false },
			{ "enableMarketPulseWidget", true },
			{ "enableMassEmailAudit", false },
			{ "enableMatchingBuyer", true },
			{ "enableMessageCenter", false },
			{ "enableNewListingsWidget", false },
			{ "enableNewsWidget", true },
			{ "enableOpenHouse", false },
			{ "enablePocketListing", false },
			{ "enablePremiumBrochureProcessing", true },
			{ "enablePrintOrderRadiusSupport", false },
			{ "enableProjectManager", false },
			{ "enablePropertyDomain", false },
			{ "enablePropertyMarketingImageUpload", false },
			{ "enablePropertyWebsite", false },
			{ "enableRecentInquiriesWidget", true },
			{ "enableReporting", true },
			{ "enableRSVP", false },
			{ "enableSalesPipelineWidget", true },
			{ "enableSearchContactsByConsultant", false },
			{ "enableSendEmailUsingTemplateStudio", false },
			{ "enableServiceProvider", false },
			{ "enableShowings", true },
			{ "enableShowLeadDeals", false },
			{ "enableSingleAccount", false },
			{ "enableTemplateStudio", false },
			{ "enableTemporaryOffMarketListingsOnLoad", false },
			{ "enableTwilioSMSMessage", false },
			{ "enableWidgetsStatsWidget", true },
			{ "enableXcelerateConnect", false },
			{ "enableYapmoIntegration", false },
			{ "host", "" },
			{ "tplBaseUrl", "/includes/templates/" }
		};
	}
}

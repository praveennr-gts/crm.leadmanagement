using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Account;
using Gabriels.CRM.DataAccessLayer.Agents;
using Gabriels.CRM.DataAccessLayer.Authorization;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Billings;
using Gabriels.CRM.DataAccessLayer.Calendar;
using Gabriels.CRM.DataAccessLayer.Campaign;
using Gabriels.CRM.DataAccessLayer.ComingSoonPropertyWebsite;
using Gabriels.CRM.DataAccessLayer.Configuration;
using Gabriels.CRM.DataAccessLayer.Contacts;
using Gabriels.CRM.DataAccessLayer.Contacts.Api.Getters;
using Gabriels.CRM.DataAccessLayer.Contacts.Getters;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Contacts.Search;
using Gabriels.CRM.DataAccessLayer.Contacts.Utilities;
using Gabriels.CRM.DataAccessLayer.Deals;
using Gabriels.CRM.DataAccessLayer.EnviromentVariables;
using Gabriels.CRM.DataAccessLayer.EWS;
using Gabriels.CRM.DataAccessLayer.EWS.Getters;
using Gabriels.CRM.DataAccessLayer.Files;
using Gabriels.CRM.DataAccessLayer.Help;
using Gabriels.CRM.DataAccessLayer.Instrumentation;
using Gabriels.CRM.DataAccessLayer.Lead;
using Gabriels.CRM.DataAccessLayer.ListingDocuments;
using Gabriels.CRM.DataAccessLayer.ListingNotes;
using Gabriels.CRM.DataAccessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Listings.Metas;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Gabriels.CRM.DataAccessLayer.ListingSearch;
using Gabriels.CRM.DataAccessLayer.MarketingAutomationSettings;
using Gabriels.CRM.DataAccessLayer.MassEmail;
using Gabriels.CRM.DataAccessLayer.MessageCenter;
using Gabriels.CRM.DataAccessLayer.MyMarketingMatters;
using Gabriels.CRM.DataAccessLayer.PrintManager;
using Gabriels.CRM.DataAccessLayer.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayer.PropertyMarketingPackage;
using Gabriels.CRM.DataAccessLayer.PropertyWebsite;
using Gabriels.CRM.DataAccessLayer.QuickSearch;
using Gabriels.CRM.DataAccessLayer.Reports;
using Gabriels.CRM.DataAccessLayer.Saml;
using Gabriels.CRM.DataAccessLayer.Saml.Dotloop;
using Gabriels.CRM.DataAccessLayer.Saml.XpressDocs;
using Gabriels.CRM.DataAccessLayer.ServiceProviders;
using Gabriels.CRM.DataAccessLayer.Sharing;
using Gabriels.CRM.DataAccessLayer.SSOUrlProvider;
using Gabriels.CRM.DataAccessLayer.Teams;
using Gabriels.CRM.DataAccessLayer.Templates;
using Gabriels.CRM.DataAccessLayer.Views;
using Gabriels.CRM.DataAccessLayer.WebsiteSettings;
using Gabriels.CRM.DataAccessLayer.Workflows;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Agents;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Billing;
using Gabriels.CRM.DataAccessLayerContracts.Calendar;
using Gabriels.CRM.DataAccessLayerContracts.Campaigns;
using Gabriels.CRM.DataAccessLayerContracts.ComingSoonPropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Api.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Gabriels.CRM.DataAccessLayerContracts.EnviromentVariables;
using Gabriels.CRM.DataAccessLayerContracts.EWS;
using Gabriels.CRM.DataAccessLayerContracts.EWS.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Files;
using Gabriels.CRM.DataAccessLayerContracts.Help;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Lead;
using Gabriels.CRM.DataAccessLayerContracts.ListingDocuments;
using Gabriels.CRM.DataAccessLayerContracts.ListingNotes;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using Gabriels.CRM.DataAccessLayerContracts.MarketingAutomationSettings;
using Gabriels.CRM.DataAccessLayerContracts.MassEmail;
using Gabriels.CRM.DataAccessLayerContracts.MessageCenter;
using Gabriels.CRM.DataAccessLayerContracts.MyMarketingMatters;
using Gabriels.CRM.DataAccessLayerContracts.PrintManager;
using Gabriels.CRM.DataAccessLayerContracts.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.PropertyMarketingPackage;
using Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;
using Gabriels.CRM.DataAccessLayerContracts.Reports;
using Gabriels.CRM.DataAccessLayerContracts.Saml;
using Gabriels.CRM.DataAccessLayerContracts.Saml.Dotloop;
using Gabriels.CRM.DataAccessLayerContracts.Saml.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.ServiceProviders;
using Gabriels.CRM.DataAccessLayerContracts.Sharing;
using Gabriels.CRM.DataAccessLayerContracts.Teams;
using Gabriels.CRM.DataAccessLayerContracts.Templates;
using Gabriels.CRM.DataAccessLayerContracts.Views;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;
using Gabriels.CRM.DataAccessLayerContracts.SSOUrlProvider;
using Gabriels.CRM.DataAccessLayerContracts.Workflows;
using Module = Autofac.Module;
using Gabriels.CRM.DataAccessLayer.Users;
using Gabriels.CRM.DataAccessLayerContracts.Users;
using Gabriels.CRM.DataAccessLayer.CustomWidgets;
using Gabriels.CRM.DataAccessLayerContracts.CustomWidget;

namespace Gabriels.CRM.DataAccessLayer
{
	public class DataAccessLayerModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<CRMSqlConfigurationProvider>().As<ISqlConfigurationProvider>().SingleInstance();
			builder.RegisterType<CRMListingsSqlConfigurationProvider>().As<ICRMListingsSqlConfigurationProvider>().SingleInstance();
			builder.RegisterType<CRMListingAlertSqlConfigurationProvider>().As<ICRMListingAlertSqlConfigurationProvider>().SingleInstance();
			
			builder.RegisterType<AccountDAL>().As<IAccountDAL>();
			builder.RegisterType<AdminToolSSODAL>().As<IAdminToolSSODAL>();
			builder.RegisterType<AuthorizationDAL>().As<IAuthorizationDAL>();
			builder.RegisterType<ServiceProviderDAL>().As<IServiceProviderDAL>();
			builder.RegisterType<IdentityProviderDAL>().As<IIdentityProviderDAL>();
			builder.RegisterType<IdentityProviderLoggerDAL>().As<IIdentityProviderLoggerDAL>();
			builder.RegisterType<ListingsDAL>().As<IListingsDAL>();
			builder.RegisterType<ListingEnhancementDAL>().As<IListingEnhancementDAL>();
			builder.RegisterType<ViewsDAL>().As<IViewsDAL>();
			builder.RegisterType<XpressDocsServiceProviderDAL>().As<IXpressDocsServiceProviderDAL>();
			builder.RegisterType<XpressDocsPrintProviderDAL>().As<IXpressDocsPrintProviderDAL>();
			builder.RegisterType<DotloopServiceProviderDAL>().As<IDotloopServiceProviderDAL>();
			builder.RegisterType<ContactsDAL>().As<IContactsDAL>();
			builder.RegisterType<ContactsForAgentGetter>().As<IContactsForAgentGetter>();
			builder.RegisterType<AssignedContactsGetter>().As<IAssignedContactsGetter>();
			builder.RegisterType<ContactsForClearingCenterManagerGetter>().As<IContactsForClearingCenterManagerGetter>();
			builder.RegisterType<ContactsForClearingCenterAndCityRealtyGetter>().As<IContactsForClearingCenterAndCityRealtyGetter>();
			builder.RegisterType<ContactsForAdminGetter>().As<IContactsForAdminGetter>();
			builder.RegisterType<ConfigurationDAL>().As<IConfigurationDAL>();
			builder.RegisterType<QuickSearchConfigurationDAL>().As<IQuickSearchConfigurationDAL>();
			builder.RegisterType<QuickSearcherDAL>().As<IQuickSearcherDAL>();
			builder.RegisterType<EnviromentVariablesDAL>().As<IEnviromentVariablesDAL>();
			builder.RegisterType<PropertyMarketingPackageDAL>().As<IPropertyMarketingPackageDAL>();
			builder.RegisterType<TemplatesDAL>().As<ITemplatesDAL>();
			builder.RegisterType<CampaignDAL>().As<ICampaignDAL>();
			builder.RegisterType<MassEmailDAL>().As<IMassEmailDAL>();
			builder.RegisterType<ComingSoonPropertyWebsiteDAL>().As<IComingSoonPropertyWebsiteDAL>();
			builder.RegisterType<PropertyWebsiteDAL>().As<IPropertyWebsiteDAL>();
			builder.RegisterType<EWSDAL>().As<IEWSDAL>();
			builder.RegisterType<FilesDAL>().As<IFilesDAL>();
			builder.RegisterType<DealsDAL>().As<IDealsDAL>();
			builder.RegisterType<LeadSuggestResultGetter>().As<ILeadSuggestResultGetter>();
			builder.RegisterType<ContactsByContactIdsResultGetter>().As<IContactsByContactIdsResultGetter>();
			builder.RegisterType<ContactsByContactIdsAllFieldsResultGetter>().As<IContactsByContactIdsAllFieldsResultGetter>();
			builder.RegisterType<MatchingRentersByAgentResultsGetter>().As<IMatchingRentersByAgentResultsGetter>();
			builder.RegisterType<AgentsWithMatchingRentersGetter>().As<IAgentsWithMatchingRentersGetter>();
			builder.RegisterType<TagsContactsCountGetter>().As<ITagsContactsCountGetter>();
			builder.RegisterType<TagsContactsCountForClearingCenterManagerGetter>().As<ITagsContactsCountForClearingCenterManagerGetter>();
			builder.RegisterType<MatchingResidentialBuyerIdsGetter>().As<IMatchingResidentialBuyerIdsGetter>();
			builder.RegisterType<MatchingResidentialBuyersResultsGetter>().As<IMatchingResidentialBuyersResultsGetter>();
			builder.RegisterType<AgentsWithMatchingResidentialBuyersGetter>().As<IAgentsWithMatchingResidentialBuyersGetter>();
			builder.RegisterType<TeamsDAL>().As<ITeamsDAL>();
			builder.RegisterType<ListingSearchTemplatesDAL>().As<IListingSearchTemplatesDAL>();
			builder.RegisterType<ListingSearchDAL>().As<IListingSearchDAL>();
			builder.RegisterType<ListingSearchFiltersDAL>().As<IListingSearchFiltersDAL>();
			builder.RegisterType<AgentsDAL>().As<IAgentsDAL>();
			builder.RegisterType<RankByContactIdsGetter>().As<IRankByContactIdsGetter>();
			builder.RegisterType<MarketingAutomationSettingsDAL>().As<IMarketingAutomationSettingsDAL>();
			builder.RegisterType<ListingDocumentsDAL>().As<IListingDocumentsDAL>();
			builder.RegisterType<ListingNotesDAL>().As<IListingNotesDAL>();
			builder.RegisterType<CalendarDAL>().As<ICalendarDAL>();
			builder.RegisterType<BillingDAL>().As<IBillingDAL>();
			builder.RegisterType<MarketingMattersDAL>().As<IMarketingMattersDAL>();
			builder.RegisterType<LeadRoutingDAL>().As<ILeadRoutingDAL>();
			builder.RegisterType<LeadStatsDAL>().As<ILeadStatsDAL>();
			builder.RegisterType<LeadReferralDAL>().As<ILeadReferralDAL>();
			builder.RegisterType<LeadUpdateRequestDAL>().As<ILeadUpdateRequestDAL>();
			builder.RegisterType<LeadDAL>().As<ILeadDAL>();
			builder.RegisterType<PrintManagerDAL>().As<IPrintManagerDAL>();
			builder.RegisterType<SharingDAL>().As<ISharingDAL>();
			builder.RegisterType<WorkflowDAL>().As<IWorkflowDAL>();
			builder.RegisterType<SSOUrlProviderDAL>().As<ISSOUrlProviderDAL>();
			builder.RegisterType<ListingsInstructionsDAL>().As<IListingsInstructionsDAL>();
			builder.RegisterType<ListingShowingsDAL>().As<IListingShowingsDAL>();
			builder.RegisterType<ListingMarketingRequestDAL>().As<IListingMarketingRequestDAL>();
			builder.RegisterType<ListingExpenseDAL>().As<IListingExpenseDAL>();

			builder.RegisterType<AgentFollowUpContactsGetter>().As<IAgentFollowUpContactsGetter>();
			builder.RegisterType<CityRealtyManagerFollowUpContactsGetter>().As<ICityRealtyManagerFollowUpContactsGetter>();
			builder.RegisterType<CityRealtyConsultantFollowUpContactsGetter>().As<ICityRealtyConsultantFollowUpContactsGetter>();
			builder.RegisterType<ClearingCenterManagerFollowUpContactsGetter>().As<IClearingCenterManagerFollowUpContactsGetter>();
			builder.RegisterType<ClearingCenterConsultantFollowUpContactsGetter>().As<IClearingCenterConsultantFollowUpContactsGetter>();

			builder.RegisterType<TemplateEventDAL>().As<ITemplateEventDAL>();

			builder.RegisterType<MessageCenterDAL>().As<IMessageCenterDAL>();

			builder.RegisterType<DapperStatsMessageProvider>().As<IQueryStatsMessageProvider>();
			builder.RegisterType<ContactSortDescriptorProvider>().As<IContactSortDescriptorProvider>();
			builder.RegisterType<ListingSortDescriptorProvider>().As<IListingSortDescriptorProvider>();
			builder.RegisterType<ContactSearchFilterProvider>().As<IContactSearchFilterProvider>();
			builder.RegisterType<ListingSearchFilterProvider>().As<IListingSearchFilterProvider>();
			builder.RegisterType<ContactsFieldSuffixProvider>().As<IContactsFieldSuffixProvider>();
			builder.RegisterType<ListingsFieldSuffixProvider>().As<IListingsFieldSuffixProvider>();
			builder.RegisterType<CompanyLeadFlagProvider>().As<ICompanyLeadFlagProvider>();

			builder.RegisterType<ElasticSearchClientProvider>().As<IElasticSearchClientProvider>();

			builder.RegisterType<MatchingRentersByAgentResultsGetter>().As<IMatchingRentersByAgentResultsGetter>();

			builder.RegisterType<ElasticSearchConfigurationProvider>().As<IElasticSearchConfigurationProvider>().SingleInstance();

			builder.RegisterType<ConfluenceHelpDAL>().As<IConfluenceHelpDAL>();

			builder.RegisterType<ServiceProvidersDAL>().As<IServiceProvidersDAL>();

			builder.RegisterType<EWSContactsDAL>().As<IEWSContactsDAL>();
			builder.RegisterType<ContactsToSyncGetter>().As<IContactsToSyncGetter>();
			//builder.RegisterType<ScrollAsyncUtility>().As<IScrollAsyncUtility>();

			builder.RegisterType<ContactsApiGetter>().As<IContactsApiGetter>();
			builder.RegisterType<ScrollApiUtility>().As<IScrollApiUtility>();

			builder.RegisterType<WebsiteSettingsDAL>().As<IWebsiteSettingsDAL>();
			builder.RegisterType<UserDAL>().As<IUserDAL>();
			builder.RegisterType<CustomWidgetDAL>().As<ICustomWidgetDAL>();
		}
	}
}

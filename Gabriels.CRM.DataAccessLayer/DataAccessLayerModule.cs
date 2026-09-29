using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Account;
using Gabriels.CRM.DataAccessLayer.Account.AdminTool;
using Gabriels.CRM.DataAccessLayer.Agents;
using Gabriels.CRM.DataAccessLayer.Agents.Metas;
using Gabriels.CRM.DataAccessLayer.Agents.Search;
using Gabriels.CRM.DataAccessLayer.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Authorization;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.BrokerWebsite;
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
using Gabriels.CRM.DataAccessLayer.CustomWidgets;
using Gabriels.CRM.DataAccessLayer.Dashboard;
using Gabriels.CRM.DataAccessLayer.Deals;
using Gabriels.CRM.DataAccessLayer.EnterListings;
using Gabriels.CRM.DataAccessLayer.EnvironmentVariables;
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
using Gabriels.CRM.DataAccessLayer.StripePayments;
using Gabriels.CRM.DataAccessLayer.SupportService;
using Gabriels.CRM.DataAccessLayer.Tasks;
using Gabriels.CRM.DataAccessLayer.Teams;
using Gabriels.CRM.DataAccessLayer.Templates;
using Gabriels.CRM.DataAccessLayer.Testimonials;
using Gabriels.CRM.DataAccessLayer.UINotifications;
using Gabriels.CRM.DataAccessLayer.Users;
using Gabriels.CRM.DataAccessLayer.Views;
using Gabriels.CRM.DataAccessLayer.WebsiteSettings;
using Gabriels.CRM.DataAccessLayer.Workflows;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Account.AdminTool;
using Gabriels.CRM.DataAccessLayerContracts.Agents;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Calendar;
using Gabriels.CRM.DataAccessLayerContracts.Campaigns;
using Gabriels.CRM.DataAccessLayerContracts.ComingSoonPropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Api.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.CustomWidget;
using Gabriels.CRM.DataAccessLayerContracts.Dashboard;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Gabriels.CRM.DataAccessLayerContracts.EnterListings;
using Gabriels.CRM.DataAccessLayerContracts.EnvironmentVariables;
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
using Gabriels.CRM.DataAccessLayerContracts.SSOUrlProvider;
using Gabriels.CRM.DataAccessLayerContracts.StripePayments;
using Gabriels.CRM.DataAccessLayerContracts.SupportService;
using Gabriels.CRM.DataAccessLayerContracts.Tasks;
using Gabriels.CRM.DataAccessLayerContracts.Teams;
using Gabriels.CRM.DataAccessLayerContracts.Templates;
using Gabriels.CRM.DataAccessLayerContracts.Testimonials;
using Gabriels.CRM.DataAccessLayerContracts.UINotifications;
using Gabriels.CRM.DataAccessLayerContracts.Users;
using Gabriels.CRM.DataAccessLayerContracts.Views;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;
using Gabriels.CRM.DataAccessLayerContracts.Workflows;
using Module = Autofac.Module;

namespace Gabriels.CRM.DataAccessLayer
{
	public class DataAccessLayerModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<CRMSqlConfigurationProvider>().As<ISqlConfigurationProvider>().SingleInstance();
			builder.RegisterType<CRMListingsSqlConfigurationProvider>().As<ICRMListingsSqlConfigurationProvider>().SingleInstance();
			builder.RegisterType<CRMListingAlertSqlConfigurationProvider>().As<ICRMListingAlertSqlConfigurationProvider>().SingleInstance();
			//builder.RegisterType<CRMApiSqlConfigurationProvider>().As<ICRMApiSqlConfigurationProvider>().SingleInstance();
			
			builder.RegisterType<AccountDAL>().As<IAccountDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AdminToolSSODAL>().As<IAdminToolSSODAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AuthorizationDAL>().As<IAuthorizationDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ServiceProviderDAL>().As<IServiceProviderDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<IdentityProviderDAL>().As<IIdentityProviderDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<IdentityProviderLoggerDAL>().As<IIdentityProviderLoggerDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingsDAL>().As<IListingsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingEnhancementDAL>().As<IListingEnhancementDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ViewsDAL>().As<IViewsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<XpressDocsServiceProviderDAL>().As<IXpressDocsServiceProviderDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<XpressDocsPrintProviderDAL>().As<IXpressDocsPrintProviderDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<DotloopServiceProviderDAL>().As<IDotloopServiceProviderDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsDAL>().As<IContactsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsForAgentGetter>().As<IContactsForAgentGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AssignedContactsGetter>().As<IAssignedContactsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsForClearingCenterManagerGetter>().As<IContactsForClearingCenterManagerGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsForClearingCenterAndCityRealtyGetter>().As<IContactsForClearingCenterAndCityRealtyGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsForAdminGetter>().As<IContactsForAdminGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ConfigurationDAL>().As<IConfigurationDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<QuickSearchConfigurationDAL>().As<IQuickSearchConfigurationDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<QuickSearcherDAL>().As<IQuickSearcherDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<EnvironmentVariablesDAL>().As<IEnvironmentVariablesDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<PropertyMarketingPackageDAL>().As<IPropertyMarketingPackageDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TemplatesDAL>().As<ITemplatesDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CampaignDAL>().As<ICampaignDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MassEmailDAL>().As<IMassEmailDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ComingSoonPropertyWebsiteDAL>().As<IComingSoonPropertyWebsiteDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<PropertyWebsiteDAL>().As<IPropertyWebsiteDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<EWSDAL>().As<IEWSDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<FilesDAL>().As<IFilesDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<DealsDAL>().As<IDealsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadSuggestResultGetter>().As<ILeadSuggestResultGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsByContactIdsResultGetter>().As<IContactsByContactIdsResultGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsByContactIdsAllFieldsResultGetter>().As<IContactsByContactIdsAllFieldsResultGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MatchingRentersByAgentResultsGetter>().As<IMatchingRentersByAgentResultsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AgentsWithMatchingRentersGetter>().As<IAgentsWithMatchingRentersGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TagsContactsCountGetter>().As<ITagsContactsCountGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TagsContactsCountForClearingCenterManagerGetter>().As<ITagsContactsCountForClearingCenterManagerGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MatchingResidentialBuyerIdsGetter>().As<IMatchingResidentialBuyerIdsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MatchingResidentialBuyersResultsGetter>().As<IMatchingResidentialBuyersResultsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AgentsWithMatchingResidentialBuyersGetter>().As<IAgentsWithMatchingResidentialBuyersGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TeamsDAL>().As<ITeamsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingSearchTemplatesDAL>().As<IListingSearchTemplatesDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingSearchDAL>().As<IListingSearchDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingSearchFiltersDAL>().As<IListingSearchFiltersDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AgentsDAL>().As<IAgentsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AgentDAL>().As<IAgentDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<RankByContactIdsGetter>().As<IRankByContactIdsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MarketingAutomationSettingsDAL>().As<IMarketingAutomationSettingsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingDocumentsDAL>().As<IListingDocumentsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingNotesDAL>().As<IListingNotesDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CalendarDAL>().As<ICalendarDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MarketingMattersDAL>().As<IMarketingMattersDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadRoutingDAL>().As<ILeadRoutingDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadStatsDAL>().As<ILeadStatsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadReferralDAL>().As<ILeadReferralDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadUpdateRequestDAL>().As<ILeadUpdateRequestDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadDAL>().As<ILeadDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<PrintManagerDAL>().As<IPrintManagerDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<SharingDAL>().As<ISharingDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<WorkflowDAL>().As<IWorkflowDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<SSOUrlProviderDAL>().As<ISSOUrlProviderDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ReportsDAL>().As<IReportsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingsInstructionsDAL>().As<IListingsInstructionsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingShowingsDAL>().As<IListingShowingsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingMarketingRequestDAL>().As<IListingMarketingRequestDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingExpenseDAL>().As<IListingExpenseDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<AgentFollowUpContactsGetter>().As<IAgentFollowUpContactsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CityRealtyManagerFollowUpContactsGetter>().As<ICityRealtyManagerFollowUpContactsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CityRealtyConsultantFollowUpContactsGetter>().As<ICityRealtyConsultantFollowUpContactsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ClearingCenterManagerFollowUpContactsGetter>().As<IClearingCenterManagerFollowUpContactsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ClearingCenterConsultantFollowUpContactsGetter>().As<IClearingCenterConsultantFollowUpContactsGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<TemplateEventDAL>().As<ITemplateEventDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<MessageCenterDAL>().As<IMessageCenterDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<DapperStatsMessageProvider>().As<IQueryStatsMessageProvider>();
			builder.RegisterType<ContactSortDescriptorProvider>().As<IContactSortDescriptorProvider>();
			builder.RegisterType<ListingSortDescriptorProvider>().As<IListingSortDescriptorProvider>();
			builder.RegisterType<ContactSearchFilterProvider>().As<IContactSearchFilterProvider>();
			builder.RegisterType<ListingSearchFilterProvider>().As<IListingSearchFilterProvider>();
			builder.RegisterType<AgentSearchFilterProvider>().As<IAgentSearchFilterProvider>();
			builder.RegisterType<ContactsFieldSuffixProvider>().As<IContactsFieldSuffixProvider>();
			builder.RegisterType<ListingsFieldSuffixProvider>().As<IListingsFieldSuffixProvider>();
			builder.RegisterType<CompanyLeadFlagProvider>().As<ICompanyLeadFlagProvider>();

			builder.RegisterType<ElasticSearchClientProvider>().As<IElasticSearchClientProvider>();

			builder.RegisterType<MatchingRentersByAgentResultsGetter>().As<IMatchingRentersByAgentResultsGetter>();

			builder.RegisterType<ElasticSearchConfigurationProvider>().As<IElasticSearchConfigurationProvider>().SingleInstance();

			builder.RegisterType<ConfluenceHelpDAL>().As<IConfluenceHelpDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<ServiceProvidersDAL>().As<IServiceProvidersDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<EWSContactsDAL>().As<IEWSContactsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsToSyncGetter>().As<IContactsToSyncGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			//builder.RegisterType<ScrollAsyncUtility>().As<IScrollAsyncUtility>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<ContactsApiGetter>().As<IContactsApiGetter>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ScrollApiUtility>().As<IScrollApiUtility>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<WebsiteSettingsDAL>().As<IWebsiteSettingsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<UserDAL>().As<IUserDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CustomWidgetDAL>().As<ICustomWidgetDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TestimonialDAL>().As<ITestimonialDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<UINotificationDAL>().As<IUINotificationDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TaskDAL>().As<ITaskDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<DashboardDAL>().As<IDashboardDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			// Agent Website Management
			builder.RegisterType<AgentWebsiteMediaCarouselDAL>().As<IAgentWebsiteMediaCarouselDAL>();
			builder.RegisterType<BrokerWebsiteMediaCarouselDAL>().As<IBrokerWebsiteMediaCarouselDAL>();
			builder.RegisterType<NavigationManagementDAL>().As<INavigationManagementDAL>();
			builder.RegisterType<AgentWebsite.StyleManagementDAL>().As<DataAccessLayerContracts.AgentWebsite.IStyleManagementDAL>();
			builder.RegisterType<ContentManagementDAL>().As<IContentManagementDAL>();			
			builder.RegisterType<WebsiteManagementDAL>().As<IWebsiteManagementDAL>();
            builder.RegisterType<AgentWebsite.AgentWebsiteSettingsDAL>().As<DataAccessLayerContracts.AgentWebsite.IAgentWebsiteSettingsDAL>();
            builder.RegisterType<AgentWebsiteNavigationDAL>().As<IAgentWebsiteNavigationDAL>();

            builder.RegisterType<EnterListingsDAL>().As<IEnterListingsDAL>();

            builder.RegisterType<FeedSnapshotDAL>().As<IFeedSnapshotDAL>();
			
			//SupportService
			builder.RegisterType<SupportServiceDAL>().As<ISupportServiceDAL>();

            // Broker Website Management
            builder.RegisterType<BrokerDAL>().As<IBrokerDAL>();
			builder.RegisterType<BrokerWebsite.AgentWebsiteSettingsDAL>().As<DataAccessLayerContracts.BrokerWebsite.IAgentWebsiteSettingsDAL>();
			builder.RegisterType<BrokerWebsiteSettingsDAL>().As<IBrokerWebsiteSettingsDAL>();
            builder.RegisterType<MlsDAL>().As<IMlsDAL>();
            builder.RegisterType<BrokerWebsite.StyleManagementDAL>().As<DataAccessLayerContracts.BrokerWebsite.IStyleManagementDAL>();
            builder.RegisterType<BrokerWebsiteNavigationDAL>().As<IBrokerWebsiteNavigationDAL>();

            // StripePayments
            builder.RegisterType<StripePaymentsDAL>().As<IStripePaymentsDAL>();

            // Agent Website Preview
            builder.RegisterType<AgentWebsitePreviewDAL>().As<IAgentWebsitePreviewDAL>();
		}
    }
}

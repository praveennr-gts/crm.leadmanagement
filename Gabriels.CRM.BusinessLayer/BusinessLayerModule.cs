using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Agents;
using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Calendar;
using Gabriels.CRM.BusinessLayer.Campaigns;
using Gabriels.CRM.BusinessLayer.ComingSoonPropertyWebsite;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processors;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.CustomWidgets;
using Gabriels.CRM.BusinessLayer.Dashboard;
using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.BusinessLayer.Deals.Processors;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.EnterListings;
using Gabriels.CRM.BusinessLayer.EnvironmentVariables;
using Gabriels.CRM.BusinessLayer.EWS.Getters;
using Gabriels.CRM.BusinessLayer.Files;
using Gabriels.CRM.BusinessLayer.Help;
using Gabriels.CRM.BusinessLayer.Http;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.ListingDocuments;
using Gabriels.CRM.BusinessLayer.ListingNotes;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Listings.Expense;
using Gabriels.CRM.BusinessLayer.Listings.Getters;
using Gabriels.CRM.BusinessLayer.Listings.Instructions;
using Gabriels.CRM.BusinessLayer.Listings.MarketingRequests;
using Gabriels.CRM.BusinessLayer.Listings.Showings;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using Gabriels.CRM.BusinessLayer.MarketingAutomationSettings;
using Gabriels.CRM.BusinessLayer.MassEmail;
using Gabriels.CRM.BusinessLayer.MessageCenter;
using Gabriels.CRM.BusinessLayer.MyMarketingMatters;
using Gabriels.CRM.BusinessLayer.PrintManager;
using Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs;
using Gabriels.CRM.BusinessLayer.PropertyMarketingPackage;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.BusinessLayer.QuickSearch;
using Gabriels.CRM.BusinessLayer.QuickSearch.Searcher;
using Gabriels.CRM.BusinessLayer.Reports;
using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.BusinessLayer.Saml.Dotloop;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.BusinessLayer.Serialization;
using Gabriels.CRM.BusinessLayer.ServiceProviders;
using Gabriels.CRM.BusinessLayer.SSOUrlProvider;
using Gabriels.CRM.BusinessLayer.StripePayments;
using Gabriels.CRM.BusinessLayer.SupportService;
using Gabriels.CRM.BusinessLayer.Tags.Getters;
using Gabriels.CRM.BusinessLayer.Tasks;
using Gabriels.CRM.BusinessLayer.Teams;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.BusinessLayer.Testimonials;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BusinessLayer.UINotifications;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.BusinessLayer.Views;
using Gabriels.CRM.BusinessLayer.Views.Validators;
using Gabriels.CRM.BusinessLayer.WebsiteSettings;
using Gabriels.CRM.BusinessLayer.Workflows;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Contacts.Api.Getters;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Api.Getters;
using Module = Autofac.Module;

namespace Gabriels.CRM.BusinessLayer
{
	public class BusinessLayerModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			//General
			builder.RegisterType<TimeZoneBL>().As<ITimeZoneBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AccountBL>().As<IAccountBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AdminToolBL>().As<IAdminToolBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AccountUrlBL>().As<IAccountUrlBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AdminToolSSOBL>().As<IAdminToolSSOBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<WelcomeCardsBL>().As<IWelcomeCardsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AuthorizationBL>().As<IAuthorizationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<IdentityProviderBL>().As<IIdentityProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<IdentityProviderLoggerBL>().As<IIdentityProviderLoggerBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ServiceProviderBL>().As<IServiceProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingsBL>().As<IListingsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ViewsBL>().As<IViewsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsBL>().As<IContactsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsSearcher>().As<IContactsSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AssignedContactsSearcher>().As<IAssignedContactsSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ConfigurationBL>().As<IConfigurationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingSearchFiltersBL>().As<IListingSearchFilters>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingSearchFiltersBuilder>().As<IListingSearchFiltersBuilder>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<QuickSearchConfigurationBL>().As<IQuickSearchConfigurationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<QuickSearchBL>().As<IQuickSearchBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<QuickSearchersProvider>().As<IQuickSearchersProvider>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<PropertyMarketingPackageBL>().As<IPropertyMarketingPackageBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TemplatesBL>().As<ITemplatesBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CampaignBL>().As<ICampaignBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MD5Hasher>().As<IMD5Hasher>();
			builder.RegisterType<Encryptor>().As<IEncryptor>();
			builder.RegisterType<Decryptor>().As<IDecryptor>();
			builder.RegisterType<ComingSoonPropertyWebsiteBL>().As<IComingSoonPropertyWebsiteBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<PropertyWebsiteBL>().As<IPropertyWebsiteBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactESInfoByContactInfoGetter>().As<IContactESInfoByContactInfoGetter>();
			builder.RegisterType<ContactInfoByContactESInfoGetter>().As<IContactInfoByContactESInfoGetter>();
			builder.RegisterType<ContactCollectionConsultantProcessor>().As<IContactCollectionConsultantProcessor>();
			builder.RegisterType<ContactCollectionCityRealtyClearingCenterConsultantProcessor>().As<IContactCollectionCityRealtyClearingCenterConsultantProcessor>();
			builder.RegisterType<ContactCollectionParentContactProcessor>().As<IContactCollectionParentContactProcessor>();
			builder.RegisterType<ContactCollectionCompanyInfoProcessor>().As<IContactCollectionCompanyInfoProcessor>();
			builder.RegisterType<FilesBL>().As<IFilesBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<DealsBL>().As<IDealsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<DealCollectionProcessor>().As<IDealCollectionProcessor>();
			builder.RegisterType<ContactValidatorBL>().As<IContactValidatorBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AppUserTagsSearcher>().As<IAppUserTagsSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MatchingRentersSearcher>().As<IMatchingRentersSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MatchingRentersByAgentSearcher>().As<IMatchingRentersByAgentSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MatchingResidentialBuyersSearcher>().As<IMatchingResidentialBuyersSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MatchingResidentialBuyersByIdsSearcher>().As<IMatchingResidentialBuyersByIdsSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TeamsBL>().As<ITeamsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AgentsBL>().As<IAgentsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AgentBL>().As<IAgentBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingDocumentsBL>().As<IListingDocumentsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingNotesBL>().As<IListingNotesBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CalendarBL>().As<ICalendarBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MarketingMattersBL>().As<IMarketingMattersBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadRoutingBL>().As<ILeadRoutingBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadRoutingUpdateConfigBL>().As<ILeadRoutingUpdateConfigBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadStatsBL>().As<ILeadStatsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CustomerStatusBL>().As<ICustomerStatusBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadReferralBL>().As<ILeadReferralBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadUpdateRequestBL>().As<ILeadUpdateRequestBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<LeadBL>().As<ILeadBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<WorkflowBL>().As<IWorkflowBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AgentsWithMatchingRentersSearcher>().As<IAgentsWithMatchingRentersSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AgentsWithMatchingResidentialBuyersSearcher>().As<IAgentsWithMatchingResidentialBuyersSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<FamilyMemberToContactConverter>().As<IFamilyMemberToContactConverter>();
			builder.RegisterType<ListingESByListingESInfoGetter>().As<IListingESByListingESInfoGetter>();
			builder.RegisterType<MarketingAutomationSettingsBL>().As<IMarketingAutomationSettingsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<PrintManagerBL>().As<IPrintManagerBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<SSOUrlProviderBL>().As<ISSOUrlProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ReportsBL>().As<IReportsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingInstructionsBL>().As<IListingInstructionsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingShowingsBL>().As<IListingShowingsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingMarketingRequestBL>().As<IListingMarketingRequestBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingExpenseBL>().As<IListingExpenseBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<UINotificationBL>().As<IUINotificationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TaskBL>().As<ITaskBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<UserBL>().As<IUserBL>();
			builder.RegisterType<DashboardBL>().As<IDashboardBL>();
			builder.RegisterType<ContactStatusBulkHandlerBL>().As<IContactStatusBulkHandlerBL>();
			builder.RegisterType<ContactAgentBulkHandlerBL>().As<IContactAgentBulkHandlerBL>();
			builder.RegisterType<ContactTypesBulkHandlerBL>().As<IContactTypesBulkHandlerBL>();
			builder.RegisterType<ContactSyncBulkHandlerBL>().As<IContactSyncBulkHandlerBL>();
			builder.RegisterType<ContactSharedAgentBulkHandlerBL>().As<IContactSharedAgentBulkHandlerBL>();
			builder.RegisterType<ContactPhoneProcessor>().As<IContactPhoneProcessor>();
			builder.RegisterType<CompanyLeadFlagProvider>().As<ICompanyLeadFlagProvider>();

			builder.RegisterType<ListingSearchTemplatesBL>().As<IListingSearchTemplatesBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsByIdCampaignSearcher>().As<IContactsByIdCampaignSearcher>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingSearchBL>().As<IListingSearchBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<TemplateEventBL>().As<ITemplateEventBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<MessageCenterBL>().As<IMessageCenterBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<ServiceProvidersBL>().As<IServiceProvidersBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TestimonialBL>().As<ITestimonialBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<CustomWidgetBL>().As<ICustomWidgetBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			//Singletons
			builder.RegisterType<ViewFeatureFlagsDictionaryProvider>().As<IViewFeatureFlagsDictionaryProvider>().SingleInstance().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MassEmailBL>().As<IMassEmailBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			//Singletons
			builder.RegisterType<ViewFeatureFlagsDictionaryProvider>().As<IViewFeatureFlagsDictionaryProvider>().SingleInstance().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ViewPermissionsDictionaryProvider>().As<IViewPermissionsDictionaryProvider>().SingleInstance().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			//Factories
			builder.RegisterType<ViewFeatureValidator>();
			builder.RegisterType<ViewPermissionValidator>();
			builder.RegisterType<ViewValidatorFactory>().As<IViewValidatorFactory>();
			builder.RegisterType<XpressDocsServiceProviderBL>().As<IXpressDocsServiceProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<XpressDocsPrintProviderBL>().As<IXpressDocsPrintProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<HttpRequestor>().As<IHttpRequestor>();
			builder.RegisterType<XmlSerializerBL>().As<IXmlSerializerBL>();
			builder.RegisterType<DotloopServiceProviderBL>().As<IDotloopServiceProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<DotloopServiceProviderBL>().As<IDotloopServiceProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			//Searchers
			builder.RegisterType<LeadsDetailsSearcher>();
			builder.RegisterType<LeadsAdditionalDocsSearcher>();
			builder.RegisterType<MyListingsDocumentsSearcher>();
			builder.RegisterType<MyListingsDetailsSearcher>();
			builder.RegisterType<MyListingsAdditionalDocsSearcher>();
			builder.RegisterType<MLSListingsDocumentsSearcher>();
			builder.RegisterType<MLSListingsDetailsSearcher>();
			builder.RegisterType<MLSListingsAdditionalDocsSearcher>();
			builder.RegisterType<ExpiredListingsDetailsSearcher>();
			builder.RegisterType<PocketListingsDetailsSearcher>();
			builder.RegisterType<ListingAlertsSearcher>();
			builder.RegisterType<MassEmailsSearcher>();
			builder.RegisterType<TemplatesSearcher>();
			builder.RegisterType<ContactDetailsSearcher>();
			builder.RegisterType<BusinessDealsSearcher>();
			builder.RegisterType<BusinessDocumentsSearcher>();
			builder.RegisterType<BusinessReportsSearcher>();
			builder.RegisterType<ServiceProvidersSearcher>();
			builder.RegisterType<TeamsSearcher>();
			builder.RegisterType<UsersSearcher>();
			builder.RegisterType<RSVPSearcher>();
			builder.RegisterType<AQProjectDetailsSearcher>();
			builder.RegisterType<AEProjectDetailsSearcher>();
			builder.RegisterType<CustomerDetailsSearcher>();
			builder.RegisterType<PMPProjectDetailsSearcher>();
			builder.RegisterType<WorkflowDetailsSearcher>();
			builder.RegisterType<QuickSearcherFactory>().As<IQuickSearcherFactory>();

			//Metadata
			builder.RegisterType<ChannelMetadataMapper>().SingleInstance();
			builder.RegisterType<ClientCustomerTypeMetadataMapper>().SingleInstance();
			builder.RegisterType<ContactPhoneTypeMetadataMapper>().SingleInstance().PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
			builder.RegisterType<ContactPurchaseTypeMetadataMapper>().SingleInstance();
			builder.RegisterType<ContactRelationshipTypeMetadataMapper>().SingleInstance().PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
			builder.RegisterType<ContactTypeMetadataMapper>().SingleInstance().PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
			builder.RegisterType<ContactStatusMetadataMapper>().SingleInstance();
			builder.RegisterType<LifestyleMetadataMapper>().SingleInstance();
			builder.RegisterType<PropertyDescriptionTypeMetadataMapper>().SingleInstance();
			builder.RegisterType<PropertyTypeMetadataMapper>().SingleInstance();
			builder.RegisterType<LeadTypeMetadataMapper>().SingleInstance();
			builder.RegisterType<PropertyPurposeMetadataMapper>().SingleInstance();
			builder.RegisterType<LevelOfInterestMetadataMapper>().SingleInstance();
			builder.RegisterType<MetadataMapperFactory>().As<IMetadataMapperFactory>();

			// DX
			builder.RegisterType<EnvironmentVariablesBL>().As<IEnvironmentVariablesBL>();
			builder.RegisterType<DXServiceProxyBL>().As<IDXServiceProxyBL>();
			builder.RegisterType<DXServiceProviderBL>().As<IDXServiceProviderBL>();

			builder.RegisterType<ConfluenceHelpBL>().As<IConfluenceHelpBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TooltipHtmlNodesProvider>().As<ITooltipHtmlNodesProvider>().SingleInstance();

			builder.RegisterType<AuthorizationManager>().As<IAuthorizationManager>().SingleInstance();
			builder.RegisterType<ContactSyncApi>().As<IContactSyncApi>().SingleInstance();
			builder.RegisterType<WebsiteSettingsBL>().As<IWebsiteSettingsBL>().SingleInstance();

			builder.RegisterType<CrmContactInfoByContactESInfoGetter>().As<ICrmContactInfoByContactESInfoGetter>();

			// Contacts API
			builder.RegisterType<ContactsApiGetter>().As<IContactsApiGetter>();
			builder.RegisterType<ContactsApiBL>().As<IContactsApiBL>();
			builder.RegisterType<ExternalAuthorizationBL>().As<IExternalAuthorizationBL>();

			// Agent Website Management
			builder.RegisterType<MediaCarouselBL>().As<IMediaCarouselBL>();
			builder.RegisterType<NavigationManagementBL>().As<INavigationManagementBL>();
			builder.RegisterType<AgentWebsite.StyleManagementBL>().As<AgentWebsite.IStyleManagementBL>();
			builder.RegisterType<ContentManagementBL>().As<IContentManagementBL>();
			builder.RegisterType<WebsiteManagementBL>().As<IWebsiteManagementBL>();
            builder.RegisterType<AgentWebsite.AgentWebsiteSettingsBL>().As<AgentWebsite.IAgentWebsiteSettingsBL>();
            builder.RegisterType<AgentWebsiteNavigationBL>().As<IAgentWebsiteNavigationBL>();

            builder.RegisterType<EnterListingsBL>().As<IEnterListingsBL>();

			//SupportService
			builder.RegisterType<SupportServiceBL>().As<ISupportServiceBL>();

            // Broker Website Management
            builder.RegisterType<BrokerBL>().As<IBrokerBL>();
			builder.RegisterType<BrokerWebsite.AgentWebsiteSettingsBL>().As<BrokerWebsite.IAgentWebsiteSettingsBL>();
			builder.RegisterType<BrokerWebsiteSettingsBL>().As<IBrokerWebsiteSettingsBL>();
            builder.RegisterType<MlsBL>().As<IMlsBL>();
            builder.RegisterType<BrokerProxyBL>().As<IBrokerProxyBL>();
            builder.RegisterType<BrokerWebsite.StyleManagementBL>().As<BrokerWebsite.IStyleManagementBL>();
            builder.RegisterType<BrokerWebsiteNavigationBL>().As<IBrokerWebsiteNavigationBL>();

            // StripePayments
            builder.RegisterType<StripePaymentsBL>().As<IStripePaymentsBL>();

            // Agent Website Preview
            builder.RegisterType<AgentWebsitePreviewBL>().As<IAgentWebsitePreviewBL>();
		}
    }
}

using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Agents;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Billings;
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
using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.BusinessLayer.Deals.Processors;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.EnviromentVariables;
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
using Gabriels.CRM.BusinessLayer.Listings.MarketingRequest;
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
using Gabriels.CRM.BusinessLayer.Tags.Getters;
using Gabriels.CRM.BusinessLayer.Teams;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.BusinessLayer.TimeZone;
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
			builder.RegisterType<TimeZoneBL>().As<ITimeZoneBL>();
			builder.RegisterType<AccountBL>().As<IAccountBL>();
			builder.RegisterType<AccountUrlBL>().As<IAccountUrlBL>();
			builder.RegisterType<AdminToolSSOBL>().As<IAdminToolSSOBL>();
			builder.RegisterType<WelcomeCardsBL>().As<IWelcomeCardsBL>();
			builder.RegisterType<AuthorizationBL>().As<IAuthorizationBL>();
			builder.RegisterType<IdentityProviderBL>().As<IIdentityProviderBL>();
			builder.RegisterType<IdentityProviderLoggerBL>().As<IIdentityProviderLoggerBL>();
			builder.RegisterType<ServiceProviderBL>().As<IServiceProviderBL>();
			builder.RegisterType<ListingsBL>().As<IListingsBL>();
			builder.RegisterType<ViewsBL>().As<IViewsBL>();
			builder.RegisterType<ContactsBL>().As<IContactsBL>();
			builder.RegisterType<ContactsSearcher>().As<IContactsSearcher>();
			builder.RegisterType<AssignedContactsSearcher>().As<IAssignedContactsSearcher>();
			builder.RegisterType<ConfigurationBL>().As<IConfigurationBL>();
			builder.RegisterType<ListingSearchFiltersBL>().As<IListingSearchFilters>();
			builder.RegisterType<ListingSearchFiltersBuilder>().As<IListingSearchFiltersBuilder>();
			builder.RegisterType<QuickSearchConfigurationBL>().As<IQuickSearchConfigurationBL>();
			builder.RegisterType<QuickSearchBL>().As<IQuickSearchBL>();
			builder.RegisterType<QuickSearchersProvider>().As<IQuickSearchersProvider>();
			builder.RegisterType<PropertyMarketingPackageBL>().As<IPropertyMarketingPackageBL>();
			builder.RegisterType<TemplatesBL>().As<ITemplatesBL>();
			builder.RegisterType<CampaignBL>().As<ICampaignBL>();
			builder.RegisterType<MD5Hasher>().As<IMD5Hasher>();
			builder.RegisterType<Encryptor>().As<IEncryptor>();
			builder.RegisterType<Decryptor>().As<IDecryptor>();
			builder.RegisterType<ComingSoonPropertyWebsiteBL>().As<IComingSoonPropertyWebsiteBL>();
			builder.RegisterType<PropertyWebsiteBL>().As<IPropertyWebsiteBL>();
			builder.RegisterType<ContactESInfoByContactInfoGetter>().As<IContactESInfoByContactInfoGetter>();
			builder.RegisterType<ContactInfoByContactESInfoGetter>().As<IContactInfoByContactESInfoGetter>();
			builder.RegisterType<ContactCollectionConsultantProcessor>().As<IContactCollectionConsultantProcessor>();
			builder.RegisterType<ContactCollectionCityRealtyClearingCenterConsultantProcessor>().As<IContactCollectionCityRealtyClearingCenterConsultantProcessor>();
			builder.RegisterType<ContactCollectionParentContactProcessor>().As<IContactCollectionParentContactProcessor>();
			builder.RegisterType<ContactCollectionCompanyInfoProcessor>().As<IContactCollectionCompanyInfoProcessor>();
			builder.RegisterType<FilesBL>().As<IFilesBL>();
			builder.RegisterType<DealsBL>().As<IDealsBL>();
			builder.RegisterType<DealCollectionProcessor>().As<IDealCollectionProcessor>();
			builder.RegisterType<ContactValidatorBL>().As<IContactValidatorBL>();
			builder.RegisterType<AppUserTagsSearcher>().As<IAppUserTagsSearcher>();
			builder.RegisterType<MatchingRentersSearcher>().As<IMatchingRentersSearcher>();
			builder.RegisterType<MatchingRentersByAgentSearcher>().As<IMatchingRentersByAgentSearcher>();
			builder.RegisterType<MatchingResidentialBuyersSearcher>().As<IMatchingResidentialBuyersSearcher>();
			builder.RegisterType<MatchingResidentialBuyersByIdsSearcher>().As<IMatchingResidentialBuyersByIdsSearcher>();
			builder.RegisterType<TeamsBL>().As<ITeamsBL>();
			builder.RegisterType<AgentsBL>().As<IAgentsBL>();
			builder.RegisterType<ListingDocumentsBL>().As<IListingDocumentsBL>();
			builder.RegisterType<ListingNotesBL>().As<IListingNotesBL>();
			builder.RegisterType<CalendarBL>().As<ICalendarBL>();
			builder.RegisterType<BillingBL>().As<IBillingBL>();
			builder.RegisterType<MarketingMattersBL>().As<IMarketingMattersBL>();
			builder.RegisterType<LeadRoutingBL>().As<ILeadRoutingBL>();
			builder.RegisterType<LeadRoutingUpdateConfigBL>().As<ILeadRoutingUpdateConfigBL>();
			builder.RegisterType<LeadStatsBL>().As<ILeadStatsBL>();
			builder.RegisterType<CustomerStatusBL>().As<ICustomerStatusBL>();
			builder.RegisterType<LeadReferralBL>().As<ILeadReferralBL>();
			builder.RegisterType<LeadUpdateRequestBL>().As<ILeadUpdateRequestBL>();
			builder.RegisterType<LeadBL>().As<ILeadBL>();
			builder.RegisterType<WorkflowBL>().As<IWorkflowBL>();
			builder.RegisterType<AgentsWithMatchingRentersSearcher>().As<IAgentsWithMatchingRentersSearcher>();
			builder.RegisterType<AgentsWithMatchingResidentialBuyersSearcher>().As<IAgentsWithMatchingResidentialBuyersSearcher>();
			builder.RegisterType<FamilyMemberToContactConverter>().As<IFamilyMemberToContactConverter>();
			builder.RegisterType<ListingESByListingESInfoGetter>().As<IListingESByListingESInfoGetter>();
			builder.RegisterType<MarketingAutomationSettingsBL>().As<IMarketingAutomationSettingsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<PrintManagerBL>().As<IPrintManagerBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<SSOUrlProviderBL>().As<ISSOUrlProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingInstructionsBL>().As<IListingInstructionsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingShowingsBL>().As<IListingShowingsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingMarketingRequestBL>().As<IListingMarketingRequestBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingExpenseBL>().As<IListingExpenseBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<UserBL>().As<IUserBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			builder.RegisterType<ContactStatusBulkHandlerBL>().As<IContactStatusBulkHandlerBL>();
			builder.RegisterType<ContactAgentBulkHandlerBL>().As<IContactAgentBulkHandlerBL>();
			builder.RegisterType<ContactTypesBulkHandlerBL>().As<IContactTypesBulkHandlerBL>();
			builder.RegisterType<ContactSyncBulkHandlerBL>().As<IContactSyncBulkHandlerBL>();
			builder.RegisterType<ContactSharedAgentBulkHandlerBL>().As<IContactSharedAgentBulkHandlerBL>();
			builder.RegisterType<ContactPhoneProcessor>().As<IContactPhoneProcessor>();
			builder.RegisterType<CompanyLeadFlagProvider>().As<ICompanyLeadFlagProvider>();

			builder.RegisterType<ListingSearchTemplatesBL>().As<IListingSearchTemplatesBL>();
			builder.RegisterType<ContactsByIdCampaignSearcher>().As<IContactsByIdCampaignSearcher>();
			builder.RegisterType<ListingSearchBL>().As<IListingSearchBL>();

			builder.RegisterType<TemplateEventBL>().As<ITemplateEventBL>();

			builder.RegisterType<MessageCenterBL>().As<IMessageCenterBL>();

			builder.RegisterType<ServiceProvidersBL>().As<IServiceProvidersBL>();

			builder.RegisterType<CustomWidgetBL>().As<ICustomWidgetBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			//Singletons
			builder.RegisterType<ViewFeatureFlagsDictionaryProvider>().As<IViewFeatureFlagsDictionaryProvider>().SingleInstance();
			builder.RegisterType<MassEmailBL>().As<IMassEmailBL>();

			//Singletons
			builder.RegisterType<ViewFeatureFlagsDictionaryProvider>().As<IViewFeatureFlagsDictionaryProvider>().SingleInstance();
			builder.RegisterType<ViewPermissionsDictionaryProvider>().As<IViewPermissionsDictionaryProvider>().SingleInstance();

			//Factories
			builder.RegisterType<ViewFeatureValidator>();
			builder.RegisterType<ViewPermissionValidator>();
			builder.RegisterType<ViewValidatorFactory>().As<IViewValidatorFactory>();
			builder.RegisterType<XpressDocsServiceProviderBL>().As<IXpressDocsServiceProviderBL>();
			builder.RegisterType<XpressDocsPrintProviderBL>().As<IXpressDocsPrintProviderBL>();
			builder.RegisterType<HttpRequestor>().As<IHttpRequestor>();
			builder.RegisterType<XmlSerializerBL>().As<IXmlSerializerBL>();
			builder.RegisterType<DotloopServiceProviderBL>().As<IDotloopServiceProviderBL>();
			builder.RegisterType<DotloopServiceProviderBL>().As<IDotloopServiceProviderBL>();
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
			builder.RegisterType<EnviromentVariablesBL>().As<IEnviromentVariablesBL>();
			builder.RegisterType<DXServiceProxyBL>().As<IDXServiceProxyBL>();
			builder.RegisterType<DXServiceProviderBL>().As<IDXServiceProviderBL>();

			builder.RegisterType<ConfluenceHelpBL>().As<IConfluenceHelpBL>();
			builder.RegisterType<TooltipHtmlNodesProvider>().As<ITooltipHtmlNodesProvider>().SingleInstance();

			builder.RegisterType<AuthorizationManager>().As<IAuthorizationManager>().SingleInstance();
			builder.RegisterType<ContactSyncApi>().As<IContactSyncApi>().SingleInstance();
			builder.RegisterType<WebsiteSettingsBL>().As<IWebsiteSettingsBL>().SingleInstance();

			builder.RegisterType<CrmContactInfoByContactESInfoGetter>().As<ICrmContactInfoByContactESInfoGetter>();

			// Contacts API
			builder.RegisterType<ContactsApiGetter>().As<IContactsApiGetter>();
			builder.RegisterType<ContactsApiBL>().As<IContactsApiBL>();
			builder.RegisterType<ExternalAuthorizationBL>().As<IExternalAuthorizationBL>();
			

		}
	}
}

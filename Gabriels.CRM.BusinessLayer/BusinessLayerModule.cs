using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Campaign;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.ConfigurationProviders;
using Gabriels.CRM.BusinessLayer.ConfigurationProviders.ElasticSearch;
using Gabriels.CRM.BusinessLayer.ConfigurationProviders.Endeca;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.ContactsES;
using Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers;
using Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers.Abstract;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BusinessLayer.Views;
using Gabriels.CRM.BusinessLayer.Views.Validators;
using Gabriels.CRM.BusinessLayer.ContextDataProvider;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.CacheContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.HttpContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.SessionContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.StaticContext;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.EnviromentVariables;
using Gabriels.CRM.BusinessLayer.Http;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using Gabriels.CRM.BusinessLayer.MassEmail;
using Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs;
using Gabriels.CRM.BusinessLayer.PropertyMarketingPackage;
using Gabriels.CRM.BusinessLayer.QuickSearch;
using Gabriels.CRM.BusinessLayer.QuickSearch.Searcher;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.BusinessLayer.Serialization;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.Common.Interceptors.Setup;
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
			builder.RegisterType<AuthorizationBL>().As<IAuthorizationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ServiceProviderBL>().As<IServiceProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingsBL>().As<IListingsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ViewsBL>().As<IViewsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsBL>().As<IContactsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ConfigurationBL>().As<IConfigurationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingSearchFiltersBL>().As<IListingSearchFilters>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<QuickSearchConfigurationBL>().As<IQuickSearchConfigurationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<QuickSearchBL>().As<IQuickSearchBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<QuickSearchersProvider>().As<IQuickSearchersProvider>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<PropertyMarketingPackageBL>().As<IPropertyMarketingPackageBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<TemplatesBL>().As<ITemplatesBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<CampaignBL>().As<ICampaignBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<MD5Hasher>().As<IMD5Hasher>();
			builder.RegisterType<ContactsESBL>().As<IContactsESBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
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
			//Contexts
			builder.RegisterType<CacheContextGetter>();
			builder.RegisterType<HttpContextGetter>();
			builder.RegisterType<SessionContextGetter>();
			builder.RegisterType<StaticContextGetter>();
			builder.RegisterType<CacheContextSetter>();
			builder.RegisterType<HttpContextSetter>();
			builder.RegisterType<SessionContextSetter>();
			builder.RegisterType<StaticContextSetter>();
			builder.RegisterType<CacheContextRemover>();
			builder.RegisterType<HttpContextRemover>();
			builder.RegisterType<SessionContextRemover>();
			builder.RegisterType<StaticContextRemover>();
			builder.RegisterType<DynamicDataProviderFactory>().As<IDynamicDataProviderFactory>();
			builder.RegisterType<ContextRemoverFactory>().As<IContextRemoverFactory>();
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
			builder.RegisterType<ChannelMetadataMapper>();
			builder.RegisterType<ClientCustomerTypeMetadataMapper>();
			builder.RegisterType<ContactPhoneTypeMetadataMapper>();
			builder.RegisterType<ContactPurchaseTypeMetadataMapper>();
			builder.RegisterType<ContactRelationshipTypeMetadataMapper>();
			builder.RegisterType<ContactTypeMetadataMapper>();
			builder.RegisterType<LeadStatusMetadataMapper>();
			builder.RegisterType<LifestyleMetadataMapper>();
			builder.RegisterType<PropertyDescriptionTypeMetadataMapper>();
			builder.RegisterType<PropertyTypeMetadataMapper>();
			builder.RegisterType<LeadTypeMetadataMapper>();
			builder.RegisterType<MetadataMapperFactory>().As<IMetadataMapperFactory>();

			// DX
			builder.RegisterType<EnviromentVariablesBL>().As<IEnviromentVariablesBL>();
			builder.RegisterType<DXServiceProxyBL>().As<IDXServiceProxyBL>();
			builder.RegisterType<DXServiceProviderBL>().As<IDXServiceProviderBL>();

			builder.RegisterType<EndecaConfigurationProvider>().As<IEndecaConfigurationProvider>().SingleInstance();
			builder.RegisterType<ElasticSearchConfigurationProvider>().As<IElasticSearchConfigurationProvider>().SingleInstance();

		}
	}
}

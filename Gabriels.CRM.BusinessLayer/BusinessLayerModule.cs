using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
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
using Gabriels.CRM.BusinessLayer.Http;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;
using Gabriels.CRM.BusinessLayer.Serialization;
using Gabriels.CRM.Common.Interceptors.Setup;
using Module = Autofac.Module;

namespace Gabriels.CRM.BusinessLayer
{
	public class BusinessLayerModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<TimeZoneBL>().As<ITimeZoneBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AccountBL>().As<IAccountBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AuthorizationBL>().As<IAuthorizationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ServiceProviderBL>().As<IServiceProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingsBL>().As<IListingsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ViewsBL>().As<IViewsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ContactsBL>().As<IContactsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ConfigurationBL>().As<IConfigurationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
            builder.RegisterType<ListingSearchFiltersBL>().As<IListingSearchFilters>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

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
		}
	}
}

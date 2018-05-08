using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.ContextDataProvider;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.CacheContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.HttpContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.SessionContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.StaticContext;
using Gabriels.CRM.BusinessLayer.Http;
using Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs;
using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;
using Gabriels.CRM.BusinessLayer.Serialization;
using Gabriels.CRM.BusinessLayer.TimeZone;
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
			builder.RegisterType<ConfigurationBL>().As<IConfigurationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AuthorizationBL>().As<IAuthorizationBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ServiceProviderBL>().As<IServiceProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<XpressDocsServiceProviderBL>().As<IXpressDocsServiceProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<XpressDocsPrintProviderBL>().As<IXpressDocsPrintProviderBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<HttpBL>().As<IHttpBL>();
			builder.RegisterType<XmlSerializerBL>().As<IXmlSerializerBL>();

			builder.RegisterType<CacheContextGetter>().As<IContextGetter>();
			builder.RegisterType<HttpContextGetter>().As<IContextGetter>();
			builder.RegisterType<SessionContextGetter>().As<IContextGetter>();
			builder.RegisterType<StaticContextGetter>().As<IContextGetter>();
			builder.RegisterType<CacheContextSetter>().As<IContextSetter>();
			builder.RegisterType<HttpContextSetter>().As<IContextSetter>();
			builder.RegisterType<SessionContextSetter>().As<IContextSetter>();
			builder.RegisterType<StaticContextSetter>().As<IContextSetter>();
			builder.RegisterType<CacheContextRemover>().As<IContextRemover>();
			builder.RegisterType<HttpContextRemover>().As<IContextRemover>();
			builder.RegisterType<SessionContextRemover>().As<IContextRemover>();
			builder.RegisterType<StaticContextRemover>().As<IContextRemover>();
			builder.RegisterType<DynamicDataProviderFactory>().As<IDynamicDataProviderFactory>();
		}
	}
}

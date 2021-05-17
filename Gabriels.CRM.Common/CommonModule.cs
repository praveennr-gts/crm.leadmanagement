using Autofac;
using Castle.DynamicProxy;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Authorization.Validators;
using Gabriels.CRM.Common.Configuration;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.ContextDataProvider.CacheContext;
using Gabriels.CRM.Common.ContextDataProvider.CookieContext;
using Gabriels.CRM.Common.ContextDataProvider.HttpContext;
using Gabriels.CRM.Common.ContextDataProvider.SessionContext;
using Gabriels.CRM.Common.ContextDataProvider.StaticContext;
using Gabriels.CRM.Common.HttpContextInfo;
using Gabriels.CRM.Common.Interceptors;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.Common.Reflection;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.Common.Web;
using Microsoft.AspNetCore.Http;
using Module = Autofac.Module;

namespace Gabriels.CRM.Common
{
	public class CommonModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<HttpContextAccessor>().As<IHttpContextAccessor>().SingleInstance();
			builder.RegisterType<HttpContextInfoProvider>().As<IHttpContextInfoProvider>().SingleInstance();

			builder.RegisterType<ApplicationConfigurationProvider>().As<IApplicationConfigurationProvider>().SingleInstance();
			builder.RegisterType<WebsiteConfigurationProvider>().As<IWebsiteConfigurationProvider>().SingleInstance();
			builder.RegisterType<WebRequestor>().As<IWebRequestor>();

			builder.RegisterType<AuthorizationManager>().As<IAuthorizationManager>().SingleInstance();
			builder.RegisterType<CachedReflector>().As<IReflector>().SingleInstance();
			builder.RegisterType<JSSerializer>().As<IJSSerializer>().SingleInstance();

			builder.RegisterType<AsyncSecurityInterceptor>().As<IAsyncSecurityInterceptor>().SingleInstance();
			builder.RegisterType<AsyncCachingInterceptor>().As<IAsyncCachingInterceptor>().SingleInstance();
			builder.RegisterType<AsyncLoggingInterceptor>().As<IAsyncLoggingInterceptor>().SingleInstance();
			
			builder.RegisterType<SecurityInterceptor>().Named<IInterceptor>(InterceptorService.Security).SingleInstance();
			builder.RegisterType<CachingInterceptor>().Named<IInterceptor>(InterceptorService.Caching).SingleInstance();
			builder.RegisterType<LoggingInterceptor>().Named<IInterceptor>(InterceptorService.Logging).SingleInstance();

			builder.RegisterType<AuthenticationAttributeValidator>();
			builder.RegisterType<AuthorizationAttributeValidator>();
			builder.RegisterType<AuthorizationAttributeValidatorFactory>().As<IAuthorizationAttributeValidatorFactory>();

			//Contexts
			builder.RegisterType<CacheContextGetter>();
			builder.RegisterType<CookieContextGetter>();
			builder.RegisterType<HttpContextGetter>();
			builder.RegisterType<SessionContextGetter>();
			builder.RegisterType<StaticContextGetter>();
			builder.RegisterType<CacheContextSetter>();
			builder.RegisterType<CookieContextSetter>();
			builder.RegisterType<HttpContextSetter>();
			builder.RegisterType<SessionContextSetter>();
			builder.RegisterType<StaticContextSetter>();
			builder.RegisterType<CacheContextRemover>();
			builder.RegisterType<CookieContextRemover>();
			builder.RegisterType<HttpContextRemover>();
			builder.RegisterType<SessionContextRemover>();
			builder.RegisterType<StaticContextRemover>();
			builder.RegisterType<DynamicDataProviderFactory>().As<IDynamicDataProviderFactory>();
			builder.RegisterType<ContextRemoverFactory>().As<IContextRemoverFactory>();

			builder.RegisterType<ClientIdWebsiteProvider>().As< IClientIdWebsiteProvider>();
		}
	}
}

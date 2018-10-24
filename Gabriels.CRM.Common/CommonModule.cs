using Autofac;
using Castle.DynamicProxy;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Authorization.Validators;
using Gabriels.CRM.Common.Configuration;
using Gabriels.CRM.Common.Interceptors;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.Common.Reflection;
using Gabriels.CRM.Common.Serialization;
using Module = Autofac.Module;

namespace Gabriels.CRM.Common
{
	public class CommonModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<SqlConfigurationProvider>().As<ISqlConfigurationProvider>().SingleInstance();
			builder.RegisterType<WebsiteConfigurationProvider>().As<IWebsiteConfigurationProvider>().SingleInstance();

			builder.RegisterType<AuthorizationManager>().As<IAuthorizationManager>().SingleInstance();
			builder.RegisterType<CachedReflector>().As<IReflector>().SingleInstance();
			builder.RegisterType<JSSerializer>().As<IJSSerializer>().SingleInstance();

			builder.RegisterType<SecurityInterceptor>().Named<IInterceptor>(InterceptorService.Security);
			builder.RegisterType<CachingInterceptor>().Named<IInterceptor>(InterceptorService.Caching);
			builder.RegisterType<LoggingInterceptor>().Named<IInterceptor>(InterceptorService.Logging);

			builder.RegisterType<AuthenticationAttributeValidator>();
			builder.RegisterType<AuthorizationAttributeValidator>();
			builder.RegisterType<AuthorizationAttributeValidatorFactory>().As<IAuthorizationAttributeValidatorFactory>();
		}
	}
}

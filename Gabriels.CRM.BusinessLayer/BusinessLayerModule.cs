using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BusinessLayer.Views;
using Gabriels.CRM.BusinessLayer.Views.Validators;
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
			builder.RegisterType<ListingsBL>().As<IListingsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ViewsBL>().As<IViewsBL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);

			//Singletons
			builder.RegisterType<ViewFeatureFlagsDictionaryProvider>().As<IViewFeatureFlagsDictionaryProvider>().SingleInstance().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ViewPermissionsDictionaryProvider>().As<IViewPermissionsDictionaryProvider>().SingleInstance().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			
			//Factories
			builder.RegisterType<ViewFeatureValidator>();
			builder.RegisterType<ViewPermissionValidator>();
			builder.RegisterType<ViewValidatorFactory>().As<IViewValidatorFactory>();
		}
	}
}

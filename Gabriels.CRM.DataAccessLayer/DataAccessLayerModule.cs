using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Account;
using Gabriels.CRM.DataAccessLayer.Authorization;
using Gabriels.CRM.DataAccessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Saml;
using Gabriels.CRM.DataAccessLayer.Views;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Saml;
using Gabriels.CRM.DataAccessLayerContracts.Views;
using Module = Autofac.Module;

namespace Gabriels.CRM.DataAccessLayer
{
	public class DataAccessLayerModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<AccountDAL>().As<IAccountDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<AuthorizationDAL>().As<IAuthorizationDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ServiceProviderDAL>().As<IServiceProviderDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<IdentityProviderDAL>().As<IIdentityProviderDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ListingsDAL>().As<IListingsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
			builder.RegisterType<ViewsDAL>().As<IViewsDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
		}
	}
}

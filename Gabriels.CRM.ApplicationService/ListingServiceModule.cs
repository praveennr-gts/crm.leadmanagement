using Autofac;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Module = Autofac.Module;

namespace Gabriels.CRM.ApplicationService
{
	public class ListingServiceModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>().SingleInstance();
			builder.RegisterType<CRMApiSqlConfigurationProvider>().As<ICRMApiSqlConfigurationProvider>().SingleInstance();
			builder.RegisterType<ContactsApiDAL>().As<IContactsApiDAL>().EnableInterfaceInterceptors(InterceptorService.ProxyGenerationOptions);
		}
	}
}

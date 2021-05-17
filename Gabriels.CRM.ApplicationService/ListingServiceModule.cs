using Autofac;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.HttpContextInfo;
using Module = Autofac.Module;

namespace Gabriels.CRM.ApplicationService
{
	public class ListingServiceModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>().SingleInstance();
			builder.RegisterType<HttpContextInfoProvider>().As<IHttpContextInfoProvider>();
		}
	}
}

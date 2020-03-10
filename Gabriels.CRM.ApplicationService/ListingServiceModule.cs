using Autofac;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.ApplicationService;
using Module = Autofac.Module;

namespace Gabriels.CRM.ApplicationService
{
	public class ListingServiceModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
		}
	}
}
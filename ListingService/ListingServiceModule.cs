using Autofac;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.ListingService;
using Module = Autofac.Module;

namespace ListingService
{
	public class ListingServiceModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
		}
	}
}
using Autofac;
using Gabriels.CRM.Common.Authorization;
using Module = Autofac.Module;

namespace Gabriels.CRM.LeadService
{
	public class LeadServiceModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
		}
	}
}

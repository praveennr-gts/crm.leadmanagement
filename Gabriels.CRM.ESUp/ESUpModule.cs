using Autofac;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.ESUp.Fakes;
using Gabriels.CRM.ESUp.MigrationCore;
using Module = Autofac.Module;

namespace LeadManagement
{
	public class ESUpModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
			builder.RegisterType<MigrationHandler>().As<IMigrationHandler>();
		}
	}
}

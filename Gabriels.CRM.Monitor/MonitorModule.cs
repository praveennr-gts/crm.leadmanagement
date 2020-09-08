using Autofac;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Monitor.Fakes;
using AuthorizationManager = Gabriels.CRM.Monitor.Fakes.AuthorizationManager;
using Module = Autofac.Module;

namespace Gabriels.CRM.Monitor
{
	public class MonitorModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
			builder.RegisterType<AuthorizationManager>().As<IAuthorizationManager>();
		}
	}
}

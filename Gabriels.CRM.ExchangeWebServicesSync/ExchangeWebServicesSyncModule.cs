using Autofac;
using Module = Autofac.Module;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	public class ExchangeWebServicesSyncModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			 // builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
			 // manually resolve the instances using Container.Resolve - see other places in LeadManagement
		}
	}
}

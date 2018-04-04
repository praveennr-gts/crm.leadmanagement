using System.Reflection;
using Autofac;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.Utilities;
using Module = Autofac.Module;

namespace LeadManagement
{
	public class PresentationModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
		}
	}
}

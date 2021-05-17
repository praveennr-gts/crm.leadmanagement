using Autofac;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.HttpContextInfo;
using LeadManagement.Utilities;
using Module = Autofac.Module;

namespace LeadManagement
{
	public class PresentationModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
			builder.RegisterType<HttpContextInfoProvider>().As<IHttpContextInfoProvider>();
		}
	}
}

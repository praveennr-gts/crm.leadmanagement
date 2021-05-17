using Autofac;
using Gabriels.CRM.ApplicationService.Core.HttpContextInfo;
using Gabriels.CRM.Common.Authorization;
using Microsoft.AspNetCore.Http;
using Module = Autofac.Module;

namespace Gabriels.CRM.ApplicationService.Core.Modules
{
	public class CoreModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>().SingleInstance();
			builder.RegisterType<HttpContextAccessor>().AsImplementedInterfaces().SingleInstance();
			builder.RegisterType<CoreHttpContextInfoProvider>().AsImplementedInterfaces().SingleInstance();
		}
	}
}

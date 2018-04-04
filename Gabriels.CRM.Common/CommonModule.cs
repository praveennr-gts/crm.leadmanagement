using System.Reflection;
using Autofac;
using Gabriels.CRM.Common.Authorization;
using Module = Autofac.Module;

namespace Gabriels.CRM.Common
{
	public class CommonModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<AuthorizationManager>().As<IAuthorizationManager>().SingleInstance();
		}
	}
}

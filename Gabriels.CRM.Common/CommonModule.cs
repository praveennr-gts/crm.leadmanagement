using System.Reflection;
using Autofac;
using Module = Autofac.Module;

namespace Gabriels.CRM.Common
{
	public class CommonModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly()).AsImplementedInterfaces();
		}
	}
}

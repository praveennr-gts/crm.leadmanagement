using System.Reflection;
using Autofac;
using Module = Autofac.Module;

namespace LeadManagement
{
	public class PresentationModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly()).AsImplementedInterfaces();
		}
	}
}

using Autofac;
using Autofac.Core;
using Gabriels.CRM.BusinessLayer;
using Gabriels.CRM.DataAccessLayer;

namespace Gabriels.CRM.ModuleContainer
{
	public static class Container
	{
		private static IContainer container;

		public static void Initialize()
		{
			var builder = new ContainerBuilder();

			builder.RegisterModule<DataAccessLayerModule>();
			builder.RegisterModule<BusinessLayerModule>();

			container = builder.Build();
		}

		public static T Resolve<T>()
		{
			return container.Resolve<T>();
		}

		public static T Resolve<T>(params Parameter[] parameters)
		{
			return container.Resolve<T>(parameters);
		}
	}
}

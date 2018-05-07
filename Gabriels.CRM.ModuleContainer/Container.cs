using System.Collections.Generic;
using Autofac;
using Autofac.Core;
using Autofac.Integration.Web;
using Gabriels.CRM.BusinessLayer;
using Gabriels.CRM.Common;
using Gabriels.CRM.DataAccessLayer;

namespace Gabriels.CRM.ModuleContainer
{
	public static class Container
	{
		private static IContainer container;
		private static IContainerProvider containerProvider;

		public static IContainerProvider ContainerProvider
		{
			get { return containerProvider; }
		}

		public static void Initialize(IEnumerable<Module> modules = null)
		{
			var builder = new ContainerBuilder();

			builder.RegisterModule<DataAccessLayerModule>();
			builder.RegisterModule<BusinessLayerModule>();
			builder.RegisterModule<CommonModule>();

			if (modules != null)
			{
				foreach (var module in modules)
				{
					builder.RegisterModule(module);
				}
			}

			container = builder.Build();
			containerProvider = new ContainerProvider(container);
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

using System;
using System.Linq;
using Autofac;
using Autofac.Core;

namespace Gabriels.CRM.LeadManagement
{
	public static class Container
	{
		private static IContainer container;

		public static void Initialize()
		{
			var crmAssemblies = AppDomain.CurrentDomain.GetAssemblies().ToList().Where(assembly => assembly.FullName.Contains("Gabriels.CRM.")).ToArray();

			var builder = new ContainerBuilder();

			builder.RegisterAssemblyTypes(crmAssemblies)
					.AsImplementedInterfaces()
					.SingleInstance();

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

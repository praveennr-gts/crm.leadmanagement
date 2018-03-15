using System;
using System.Linq;
using Autofac;
using Autofac.Core;

namespace Gabriels.CRM.BusinessLayer
{
	public static class BLContainer
	{
		private static readonly IContainer container;

		static BLContainer()
		{
			var crmAssemblies = AppDomain.CurrentDomain.GetAssemblies().ToList().Where(assembly => assembly.FullName.Contains("Gabriels.CRM.BusinessLayer")
																								|| assembly.FullName.Contains("Gabriels.CRM.DataAccessLayer")).ToArray();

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

using System;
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
		private static IContainer _container;
		private static IContainerProvider _containerProvider;

		public static IContainerProvider ContainerProvider
		{
			get { return _containerProvider; }
		}

		public static IContainer Initialize(IEnumerable<Module> modules = null, Action<ContainerBuilder> initializeAction = null)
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

			initializeAction?.Invoke(builder);

			_container = builder.Build();
			_containerProvider = new ContainerProvider(_container);

			return _container;
		}

		public static T Resolve<T>()
		{
			return _container.Resolve<T>();
		}

		public static T Resolve<T>(params Parameter[] parameters)
		{
			return _container.Resolve<T>(parameters);
		}
	}
}

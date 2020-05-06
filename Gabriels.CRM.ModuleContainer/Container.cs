using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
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

		public static IContainer Initialize(IEnumerable<Autofac.Module> modules = null, Action<ContainerBuilder> initializeAction = null)
		{
			try { 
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
			}
			catch (ReflectionTypeLoadException ex)
			{
				StringBuilder sb = new StringBuilder();
				foreach (Exception exSub in ex.LoaderExceptions)
				{
					sb.AppendLine(exSub.Message);
					FileNotFoundException exFileNotFound = exSub as FileNotFoundException;
					if (exFileNotFound != null)
					{
						if (!string.IsNullOrEmpty(exFileNotFound.FusionLog))
						{
							sb.AppendLine("Fusion Log:");
							sb.AppendLine(exFileNotFound.FusionLog);
						}
					}
					sb.AppendLine();
				}
				string errorMessage = sb.ToString();
				//Display or log the error based on your application.
			}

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

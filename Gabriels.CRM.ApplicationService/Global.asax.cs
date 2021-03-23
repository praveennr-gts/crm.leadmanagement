using System;
using Autofac.Integration.WebApi;
using Gabriels.CRM.ModuleContainer;
using log4net.Config;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Web;
using System.Web.Http;
using Gabriels.CRM.Common.Logging;
using Module = Autofac.Module;

namespace Gabriels.CRM.ApplicationService
{
	public class WebApiApplication : HttpApplication
	{
		protected void Application_Start()
		{
			XmlConfigurator.Configure();

			GlobalConfiguration.Configure(WebApiConfig.Register);

			// Get your HttpConfiguration.
			var config = GlobalConfiguration.Configuration;

			var container = Container.Initialize(new List<Module> {new ListingServiceModule()},
				builder =>
				{
					// Register your Web API controllers.
					builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

					// OPTIONAL: Register the Autofac filter provider.
					builder.RegisterWebApiFilterProvider(config);

					// OPTIONAL: Register the Autofac model binder provider.
					builder.RegisterWebApiModelBinderProvider();
				});

			GlobalConfiguration.Configuration.DependencyResolver = new AutofacWebApiDependencyResolver(container);
		}
	}
}

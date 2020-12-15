using Autofac.Integration.WebApi;
using Gabriels.CRM.ModuleContainer;
using System.Collections.Generic;
using System.Reflection;
using System.Web.Http;

namespace Gabriels.CRM.ApplicationService
{
	public class WebApiApplication : System.Web.HttpApplication
	{
		protected void Application_Start()
		{
			log4net.Config.XmlConfigurator.Configure();

			GlobalConfiguration.Configure(WebApiConfig.Register);

			// Get your HttpConfiguration.
			var config = GlobalConfiguration.Configuration;

			var container = Container.Initialize(new List<Autofac.Module>
				{
					new ListingServiceModule(), new ContactServiceModule()
				},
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
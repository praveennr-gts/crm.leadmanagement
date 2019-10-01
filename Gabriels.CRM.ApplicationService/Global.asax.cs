using System.Collections.Generic;
using Gabriels.CRM.ModuleContainer;
using System.Web.Http;
using Autofac;

namespace Gabriels.CRM.ApplicationService
{
	public class WebApiApplication : System.Web.HttpApplication
	{
		protected void Application_Start()
		{
			GlobalConfiguration.Configure(WebApiConfig.Register);

			Container.Initialize(new List<Module> { new ListingServiceModule() });
		}
	}
}

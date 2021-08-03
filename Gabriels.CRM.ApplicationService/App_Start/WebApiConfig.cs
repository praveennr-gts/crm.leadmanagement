using System.Web.Http;
using Gabriels.CRM.ApplicationService.Filters;

namespace Gabriels.CRM.ApplicationService
{
	public static class WebApiConfig
	{
		public static void Register(HttpConfiguration config)
		{
			// Web API configuration and services

			// Web API routes
			config.MapHttpAttributeRoutes();

			config.Routes.MapHttpRoute(
				name: "LeadService",
				routeTemplate: "LeadService_svc/rest/{id}",
				defaults: new { controller = "Lead" });

			config.Routes.MapHttpRoute(
				name: "DefaultApi",
				routeTemplate: "api/{controller}/{id}",
				defaults: new {id = RouteParameter.Optional});

			config.Filters.Add(new ApplicationServiceExceptionFilter());
		}
	}
}

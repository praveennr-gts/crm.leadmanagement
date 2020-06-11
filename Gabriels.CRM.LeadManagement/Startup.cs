using LeadManagement.Utilities;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(LeadManagement.Startup))]
namespace LeadManagement
{
	public class Startup
	{
		public void Configuration(IAppBuilder app)
		{
			// For more information on how to configure your application, visit http://go.microsoft.com/fwlink/?LinkID=316888

			// register the user id provider for SignalR
			GlobalHost.DependencyResolver.Register(typeof(IUserIdProvider), () => new ApplicationUserIdProvider());
			// map all routes needed by SignalR
			app.MapSignalR();
		}
	}
}

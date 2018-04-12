using System;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.ModuleContainer;
using Autofac;

namespace LeadManagement.sso
{
	/// <summary>
	/// Summary description for SAMLHandler
	/// </summary>
	public class SAMLHandler : HttpTaskAsyncHandler
	{
		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;

		/// <summary>
		/// When overridden in a derived class, provides code that handles a synchronous task.
		/// </summary>
		/// <param name="context">The HTTP context.</param>
		/// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
		public override void ProcessRequest(HttpContext context)
		{
			throw new Exception("The ProcessRequest method has no implementation.");
		}

		/// <summary>
		/// When overridden in a derived class, provides code that handles an asynchronous task.
		/// </summary>
		/// <returns>The asynchronous task.</returns>
		/// <param name="context">The HTTP context.</param>
		public override async Task ProcessRequestAsync(HttpContext context)
		{
			var serviceProviderBL = Container.Resolve<IServiceProviderBL>();

			var serviceProviderResult = await serviceProviderBL.GetServiceProviderResultFromSamlResponseAsync(context.Request.Form["SAMLResponse"]);

			throw new NotImplementedException();
		}
	}
}
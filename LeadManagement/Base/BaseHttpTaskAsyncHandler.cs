using System;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Authorization.Validators;
using Gabriels.CRM.Common.Reflection;

namespace LeadManagement.Base
{
	public abstract class BaseHttpTaskAsyncHandler : HttpTaskAsyncHandler
	{
		public IAuthorizationAttributeValidatorFactory authorizationAttributeValidatorFactory { get; set; }

		public IReflector reflector { get; set; }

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

		public override async Task ProcessRequestAsync(HttpContext context)
		{
			var attributes = reflector.GetAttributes<AuthorizeAttribute>(GetType());

			authorizationAttributeValidatorFactory.AuthenticationAttributeValidator.Validate(attributes);
		}
	}
}
using Gabriels.CRM.Common.Logging;
using LeadManagement.Base;
using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement
{
	/// <summary>
	/// Summary description for ImpersonateHandler
	/// </summary>
	public class ImpersonateHandler : BaseHttpTaskAsyncHandler, IRequiresSessionState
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
			var authenticationToken = string.Empty;
			var redirectPage = AuthenticationManager.DefaultLandingPage;

			try
			{
				// sign out the current user / if any
				AuthenticationManager.SignOutCurrentUser();

				// try to authenticate as the user passed in
				authenticationToken = context.Request.QueryString["token"];
				await AuthenticationManager.SetLoginUserByTokenAsync(authenticationToken);

				var page = (context.Request.QueryString["redirectPage"] ?? string.Empty).Trim();
				if (!string.IsNullOrWhiteSpace(page))
				{
					if (!page.StartsWith("/"))
					{
						page = "/" + page;

					}

					redirectPage = page;
				}
			}
			catch (Exception ex)
			{
				// login failed authentication attempt using impersonate token
				ExceptionLogger.LogException(new CRMException(
					$"Impersonation failed for token {authenticationToken}", ex));
			}
			finally
			{
				var scheme = string.Equals(
					(context.Request.Headers["X-Forwarded-Proto"] ?? string.Empty).Trim(),
					"https", StringComparison.InvariantCultureIgnoreCase)
					|| context.Request.IsSecureConnection
						? "https" : "http";

				var absoluteRedirect = redirectPage.StartsWith("/")
					? $"{scheme}://{context.Request.Url.Host}{redirectPage}"
					: redirectPage;

				context.Response.Redirect(absoluteRedirect);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.ContextDataProvider;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using LeadManagement.Base;

namespace LeadManagement.admin
{
	[AuthorizeAttribute(new []{PermissionKey.ClearCache})]
	public class ClearCacheHandler : BaseHttpTaskAsyncHandler
	{
		public IContextRemoverFactory ContextRemoverFactory { get; set; }
		public IAuthorizationManager AuthorizationManager{ get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }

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
			await base.ProcessRequestAsync(context);

			var keys = new List<string>();

			var enumerator = HttpRuntime.Cache.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Key != null) keys.Add(enumerator.Key.ToString());
			}

			var pattern = context.Request.QueryString["pattern"];
			
			var regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);

			var removedKeys = new List<string>();
			foreach (string key in keys)
			{
				if (!regex.IsMatch(key)) continue;

				removedKeys.Add(key);
				HttpRuntime.Cache.Remove(key);
			}

			context.Response.Write(removedKeys.Any()
				? $"Removed following cache keys: <br><br>{string.Join("<br> ", removedKeys)}."
				: "No cache keys were removed.");

			context.Response.End();
		}
	}
}
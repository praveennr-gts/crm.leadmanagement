using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using LeadManagement.Base;

namespace LeadManagement.admin.clearcache
{
	[Authorize(new []{PermissionKey.ClearCache})]
	public class ClearCacheHandler : BaseHttpTaskAsyncHandler, IRequiresSessionState
	{
		public IContextRemoverFactory ContextRemoverFactory { get; set; }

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

			var pattern = context.Request.QueryString["pattern"];
			
			var regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);

			var removedData = RemoveData(ContextRemoverFactory.CacheDataRemover, regex);
			context.Response.Write("<br>" 
				+ (!string.IsNullOrEmpty(removedData)
				? $"Removed the following cache keys: <br><br>{removedData}."
				: "No cache keys were removed."));

			removedData = RemoveData(ContextRemoverFactory.CookieDataRemover, regex);
			context.Response.Write("<br>___________________________________________________<br>"
				+ (!string.IsNullOrEmpty(removedData)
				? $"Removed the following cookies: <br><br>{removedData}."
				: "No cookies were removed."));

			removedData = RemoveData(ContextRemoverFactory.SessionDataRemover, regex);
			context.Response.Write("<br>___________________________________________________<br>"
				+ (!string.IsNullOrEmpty(removedData)
				? $"Removed the following session data: <br><br>{removedData}."
				: "No session data was removed."));

			removedData = RemoveData(ContextRemoverFactory.StaticDataRemover, regex);
			context.Response.Write("<br>___________________________________________________<br>"
				+ (!string.IsNullOrEmpty(removedData)
				? $"Removed the following static dictionary keys: <br><br>{removedData}."
				: "No static dictionary keys were removed."));

			context.Response.End();
		}

		private string RemoveData(IContextRemover remover, Regex regex)
		{
			var removedKeys = new List<string>();
			foreach (string key in remover.GetAllKeys())
			{
				if (!regex.IsMatch(key)) continue;

				removedKeys.Add(key);
				remover.RemoveData(key);
			}

			return removedKeys.Any() ? string.Join("<br> ", removedKeys) : string.Empty;
		}
	}
}
using System;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Base;
using Gabriels.CRM.Common.Logging;

namespace LeadManagement.ajax
{
	public abstract class AjaxHandler : BaseHttpTaskAsyncHandler
	{
		protected ActionParams ActionParameters { get; private set; }

		protected bool ShouldMockData
		{
			get
			{
				return ActionParameters?.GetBoolorNull("shouldMockData") ?? false;
			}
		}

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
			ActionParameters = new ActionParams();
			try
			{
				ActionParameters.Deserialize(context.Request["params"]);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Casting ActionParams", ex));
			}

			var result = LeadManagementHelper.Serialize(await GetActionResult(context.Request["action"]));

			context.Response.Write(result);
			context.Response.End();
		}

		public abstract Task<ProcessActionResult> GetActionResult(string action);
	}
}
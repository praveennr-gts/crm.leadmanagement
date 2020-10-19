using System;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Base;

namespace LeadManagement.ajax
{
	public abstract partial class AjaxHandler : BaseHttpTaskAsyncHandler
	{
		public IAuthorizationManager AuthorizationManager { get; set; }

		public IConfigurationBL ConfigurationBL { get; set; }

		protected ActionParams ActionParameters { get; private set; }

		protected bool ShouldMockData => ActionParameters?.GetBoolorNull("shouldMockData") ?? false;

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
				if (context.Request["params"] != null)
				{
					ActionParameters.Deserialize(context.Request["params"]);
				}
				else
				{
					HandleError((int)HttpStatusCode.InternalServerError, "Required parameters are missing!");
					return;
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Casting ActionParams", ex));
			}

			// get page action
			var action = context.Request["action"];
			if (string.IsNullOrWhiteSpace(action))
			{
				HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action");
				return;
			}

			var permissionsDictionaryKey = new Tuple<Type, string>(GetType().BaseType, action);
			if (PageActionsPermissionsDictionary.ContainsKey(permissionsDictionaryKey) && !AuthorizationManager.IsUserAuthorized(PageActionsPermissionsDictionary[permissionsDictionaryKey]))
			{
				HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action");
				return;
			}

			var configurationFeatureDictionaryKey = new Tuple<Type, string>(GetType().BaseType, action);
			if (PageActionsConfigurationFeatureDictionary.ContainsKey(configurationFeatureDictionaryKey) &&
				!ConfigurationBL.IsConfigurationFeatureEnabled(PageActionsConfigurationFeatureDictionary[configurationFeatureDictionaryKey]))
			{
				HandleError((int)HttpStatusCode.InternalServerError, "Feature is not enabled");
				return;
			}

			var result = LeadManagementHelper.Serialize(await GetActionResult(context.Request["action"]));

			context.Response.Write(result);
			context.Response.End();
		}

		protected void HandleError(int statusCode, string message)
		{
			HttpContext.Current.Response.Clear();
			HttpContext.Current.Response.ClearContent();
			HttpContext.Current.Response.ClearHeaders();

			HttpContext.Current.Response.StatusCode = statusCode;

			var actionResult = new ProcessActionResult
			{
				Status = false,
				Message = message,
			};

			HttpContext.Current.Response.ContentType = "application/json";
			HttpContext.Current.Response.Write(LeadManagementHelper.Serialize(actionResult));
			HttpContext.Current.Response.End();
		}

		public abstract Task<ProcessActionResult> GetActionResult(string action);
	}
}
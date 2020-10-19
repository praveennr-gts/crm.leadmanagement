using System;
using System.IO.Compression;
using System.Net;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.LeadManagement
{
	public partial class BasePage : System.Web.UI.Page
	{
		public IAuthorizationManager AuthorizationManager { get; set; }

		public IConfigurationBL ConfigurationBL { get; set; }

		protected PageAction Action { get; private set; }
		protected ActionParams ActionParameters { get; private set; }

		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);

			// get page action
			if (!Enum.TryParse(Request["action"], true, out PageAction action))
			{
				HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action");
				return;
			}

			var permissionsDictionaryKey = new Tuple<Type, PageAction>(GetType().BaseType, action);

			if (PageActionsPermissionsDictionary.ContainsKey(permissionsDictionaryKey) && !AuthorizationManager.IsUserAuthorized(PageActionsPermissionsDictionary[permissionsDictionaryKey]))
			{
				HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action");
				return;
			}

			var configurationFeatureDictionaryKey = new Tuple<Type, PageAction>(GetType().BaseType, action);

			if (PageActionsConfigurationFeatureDictionary.ContainsKey(configurationFeatureDictionaryKey) && !ConfigurationBL.IsConfigurationFeatureEnabled(PageActionsConfigurationFeatureDictionary[configurationFeatureDictionaryKey]))
			{
				HandleError((int)HttpStatusCode.InternalServerError, "Feature is not enabled");
				return;
			}

			Action = action;

			// parse the JSON parameters for defined action
			ActionParameters = new ActionParams();
			try
			{
				if (Request["params"] != null)
				{
					ActionParameters.Deserialize(Request["params"]);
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


			// editable will not give much flexibility to control the AJAX parameters
			// LINQ to add the rest of the parameters excluding params

			if (Request["pk"] != null)
				ActionParameters.Add("pk", Request["pk"]);

			if (Request["value"] != null)
				ActionParameters.Add("value", Request["value"]);

			if (Request["campaigntype"] != null)
				ActionParameters.Add("campaigntype", Request["campaigntype"]);

			// used in toCSV on leads and customers
			if (Request["mode"] != null)
				ActionParameters.Add("mode", Request["mode"]);

			// used to acknowledge lead
			if (Request["verificationcode"] != null)
				ActionParameters.Add("verificationcode", Request["verificationcode"]);

			// used to acknowledge lead
			if (Request["agentfilter"] != null)
				ActionParameters.Add("agentfilter", Request["agentfilter"]);

			// GZip all except CSV download
			if (Action != PageAction.ToCSV)
			{
				Response.Filter = new GZipStream(Response.Filter, CompressionMode.Compress);
				Response.AddHeader("Content-Encoding", "gzip");
			}
		}

		protected void HandleError(int statusCode, string message)
		{
			Response.Clear();
			Response.ClearContent();
			Response.ClearHeaders();

			Response.StatusCode = statusCode;

			var actionResult = new ProcessActionResult
			{
				Status = false,
				Message = message
			};

			Response.ContentType = "application/json";
			Response.Write(LeadManagementHelper.Serialize(actionResult));
			Response.End();
		}
	}
}
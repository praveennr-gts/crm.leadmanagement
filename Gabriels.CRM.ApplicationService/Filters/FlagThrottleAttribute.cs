using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.Common.Utilities;
using System;
using System.Web;
using System.Web.Http.Controllers;

namespace Gabriels.CRM.ApplicationService.Filters
{
	public class FlagThrottleAttribute : ThrottleAttribute
	{
		public IConfigurationBL _configurationBL { get; set; }

		public override void OnActionExecuting(HttpActionContext actionContext)
		{
			var enableThrottleAndIPFiltering = false;
			var requestQueryString = HttpContext.Current.Request.QueryString;
			var idWebsite = Convert.ToInt32(requestQueryString[RequestKeys.IdWebsite]);
			enableThrottleAndIPFiltering = AsyncPump.Run(() => _configurationBL.CheckConfigurationFeatureByIdWebsiteAsync(idWebsite, FeatureFlags.EnableThrottleAndIPFiltering));
			if (!enableThrottleAndIPFiltering)
			{
				return;
			}

			base.OnActionExecuting(actionContext);
		}
	}
}
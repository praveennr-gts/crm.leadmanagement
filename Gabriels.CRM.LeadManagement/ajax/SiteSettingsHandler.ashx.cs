using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax
{
	/// <summary>
	/// Summary description for SiteSettingsHandler
	/// </summary>
	public class SiteSettingsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetSiteSettings = "GetSiteSettings";
		private const string GetUserConfig = "GetUserConfig";
		private const string GetDefaultConfig = "GetDefaultConfig";

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetSiteSettings:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							SiteSettings = await WebsiteSettingsBL.GetWebsiteSettingsAsync()
						}
					};
				}

				case GetUserConfig:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							config = await WebsiteSettingsBL.GetUserConfigurationAsync()
						}
					};
				}

				case GetDefaultConfig:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							config = WebsiteSettingsBL.GetDefaultConfiguration()
						}
					};
				}

				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}

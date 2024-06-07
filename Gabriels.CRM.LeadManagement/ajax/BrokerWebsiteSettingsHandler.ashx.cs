using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax
{
	/// <summary>
	/// Summary description for AgentWebsiteManagementHandler
	/// </summary>
	public class BrokerWebsiteSettingsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetSeo = "getSeo";
		private const string SetSeo = "setSeo";
		private const string GetGoogleAnalytics = "getGoogleAnalytics";
		private const string SetGoogleAnalytics = "setGoogleAnalytics";
		private const string GetGoogleMaps = "getGoogleMaps";
		private const string SetGoogleMaps = "setGoogleMaps";

		public IBrokerWebsiteSettingsBL BrokerWebsiteSettingsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetSeo:
				{
					var result = await BrokerWebsiteSettingsBL.GetSeoAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = result,
						Message = string.Empty
					};
				}

				case SetSeo:
				{
					var seo = new BrokerWebsiteSeo
					{
						HomePagePMT = ActionParameters.GetString("HomePagePageMetaTitle"),
						HomePagePMD = ActionParameters.GetString("HomePagePageMetaDescription"),
						SearchResultsPagePMT = ActionParameters.GetString("SearchResultsPagePageMetaTitle"),
						SearchResultsPagePMD = ActionParameters.GetString("SearchResultsPagePageMetaDescription"),
						ListingDetailsPagePMT = ActionParameters.GetString("ListingDetailsPagePageMetaTitle"),
						ListingDetailsPagePMD = ActionParameters.GetString("ListingDetailsPagePageMetaDescription"),
						AgentResultsPagePMT = ActionParameters.GetString("AgentResultsPagePageMetaTitle"),
						AgentResultsPagePMD = ActionParameters.GetString("AgentResultsPagePageMetaDescription"),
						AgentProfilePagePMT = ActionParameters.GetString("AgentProfilePagePageMetaTitle"),
						AgentProfilePagePMD = ActionParameters.GetString("AgentProfilePagePageMetaDescription"),
						OfficeResultsPagePMT = ActionParameters.GetString("OfficeResultsPagePageMetaTitle"),
						OfficeResultsPagePMD = ActionParameters.GetString("OfficeResultsPagePageMetaDescription"),
						OfficeProfilePagePMT = ActionParameters.GetString("OfficeProfilePagePageMetaTitle"),
						OfficeProfilePagePMD = ActionParameters.GetString("OfficeProfilePagePageMetaDescription")
					};

					var response = await BrokerWebsiteSettingsBL.SetSeoAsync(seo);

					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				case GetGoogleAnalytics:
				{
					var result = await BrokerWebsiteSettingsBL.GetGoogleAnalyticsAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = result,
						Message = string.Empty
					};
				}

				case SetGoogleAnalytics:
				{
					var googleAnalyticsTagId = ActionParameters.GetString("GoogleAnalyticsTagId");

					var response = await BrokerWebsiteSettingsBL.SetGoogleAnalyticsAsync(googleAnalyticsTagId);

					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				case GetGoogleMaps:
				{
					var result = await BrokerWebsiteSettingsBL.GetGoogleMapsAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = result,
						Message = string.Empty
					};
				}

				case SetGoogleMaps:
				{
					var googleMapsApiKey = ActionParameters.GetString("GoogleMapsApiKey");

					var response = await BrokerWebsiteSettingsBL.SetGoogleMapsAsync(googleMapsApiKey);

					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}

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
						HomePagePageMetaTitle = ActionParameters.GetString("HomePagePageMetaTitle"),
						HomePagePageMetaDescription = ActionParameters.GetString("HomePagePageMetaDescription"),
						SearchResultsPagePageMetaTitle = ActionParameters.GetString("SearchResultsPagePageMetaTitle"),
						SearchResultsPagePageMetaDescription = ActionParameters.GetString("SearchResultsPagePageMetaDescription"),
						ListingDetailsPagePageMetaTitle = ActionParameters.GetString("ListingDetailsPagePageMetaTitle"),
						ListingDetailsPagePageMetaDescription = ActionParameters.GetString("ListingDetailsPagePageMetaDescription"),
						AgentResultsPagePageMetaTitle = ActionParameters.GetString("AgentResultsPagePageMetaTitle"),
						AgentResultsPagePageMetaDescription = ActionParameters.GetString("AgentResultsPagePageMetaDescription"),
						AgentProfilePagePageMetaTitle = ActionParameters.GetString("AgentProfilePagePageMetaTitle"),
						AgentProfilePagePageMetaDescription = ActionParameters.GetString("AgentProfilePagePageMetaDescription"),
						OfficeResultsPagePageMetaTitle = ActionParameters.GetString("OfficeResultsPagePageMetaTitle"),
						OfficeResultsPagePageMetaDescription = ActionParameters.GetString("OfficeResultsPagePageMetaDescription"),
						OfficeProfilePagePageMetaTitle = ActionParameters.GetString("OfficeProfilePagePageMetaTitle"),
						OfficeProfilePagePageMetaDescription = ActionParameters.GetString("OfficeProfilePagePageMetaDescription")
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
						Data = new { GoogleAnalyticsTagId = result },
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
						Data = new { GoogleMapsApiKey = result },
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

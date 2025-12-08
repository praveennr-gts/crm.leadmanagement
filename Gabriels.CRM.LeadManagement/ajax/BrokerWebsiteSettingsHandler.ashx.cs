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
        private const string GetGoogleTagManager = "getGoogleTagManager";
        private const string SetGoogleTagManager = "setGoogleTagManager";
        private const string GetGoogleMaps = "getGoogleMaps";
		private const string SetGoogleMaps = "setGoogleMaps";

		private const string GetDomainStatusCheck = "GetDomainStatusCheck";
		private const string GetDomainName = "GetDomainName";
		private const string SetDomainName = "SetDomainName";


		private const string GetSSLCertificateTicketStatus = "GetSSLCertificateTicketStatus";
		private const string GetSSLCertificateIsAddedStatus = "GetSSLCertificateIsAddedStatus";
		private const string SetSSLCertificate = "SetSSLCertificate";


		public IBrokerWebsiteSettingsBL BrokerWebsiteSettingsBL { get; set; }

		public IBrokerBL BrokerBL { get; set; }


		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetSeo:
				{
					var defaultSeo = await BrokerWebsiteSettingsBL.GetSeoAsync(true);
					var customSeo = await BrokerWebsiteSettingsBL.GetSeoAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							defaultSEO = defaultSeo,
							customSEO = customSeo
						}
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
						Data = response
					};
				}

				case GetGoogleAnalytics:
				{
					var result = await BrokerWebsiteSettingsBL.GetGoogleAnalyticsAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new { GoogleAnalyticsTagId = result }
					};
				}

				case SetGoogleAnalytics:
				{
					var googleAnalyticsTagId = ActionParameters.GetString("GoogleAnalyticsTagId");

					var response = await BrokerWebsiteSettingsBL.SetGoogleAnalyticsAsync(googleAnalyticsTagId);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				case GetGoogleTagManager:
				{
					var result = await BrokerWebsiteSettingsBL.GetGoogleTagManagerAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new { GoogleTagManagerId = result }
					};
				}

				case SetGoogleTagManager:
				{
					var googleTagManagerId = ActionParameters.GetString("GoogleTagManagerId");

					var response = await BrokerWebsiteSettingsBL.SetGoogleTagManagerAsync(googleTagManagerId);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				case GetGoogleMaps:
				{
					var result = await BrokerWebsiteSettingsBL.GetGoogleMapsAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new { GoogleMapsApiKey = result }
					};
				}

				case SetGoogleMaps:
				{
					var googleMapsApiKey = ActionParameters.GetString("GoogleMapsApiKey");

					var response = await BrokerWebsiteSettingsBL.SetGoogleMapsAsync(googleMapsApiKey);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				#region Broker's Website Design Studio - Settings - Domain Name tab

				case GetDomainStatusCheck:
				{
					var result = await BrokerBL.GetBrokerWebsiteDomainStatusCheckAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = result
					};
				}

				case GetDomainName:
				{
					var result = await BrokerBL.GetDomainNameAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = result
					};
				}

				case SetDomainName:
				{
					var domainName = ActionParameters.GetString("DomainName");
					if (string.IsNullOrEmpty(domainName))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Domain name is missing"
						};
					}

					var response = await BrokerBL.SetDomainNameAsync(domainName);
					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				case GetSSLCertificateTicketStatus:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							Status = await BrokerBL.GetSslTicketStatusAsync()
						}
					};
				}

				case GetSSLCertificateIsAddedStatus:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							SSLCertificateAdded = await BrokerBL.GetSslIsAddedStatusAsync()
						}
					};
				}

				case SetSSLCertificate:
				{
					var isSslAdded = ActionParameters.GetBoolOrNull("SSLCertificateAdded") ?? true;
					var response = await BrokerBL.SetSslCertificateAsync(isSslAdded);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				#endregion Broker's Website Design Studio - Settings - Domain Name tab

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}

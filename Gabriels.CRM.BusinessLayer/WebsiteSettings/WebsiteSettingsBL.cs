using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web;

namespace Gabriels.CRM.BusinessLayer.WebsiteSettings
{
	public class WebsiteSettingsBL : BaseBL, IWebsiteSettingsBL
	{
		private readonly IWebsiteSettingsDAL _websiteSettingsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		// collection of website domains
		private static readonly ConcurrentDictionary<string, int> WebsiteDomains = new ConcurrentDictionary<string, int>(StringComparer.InvariantCultureIgnoreCase);

		// collection of website settings per id website
		private static readonly ConcurrentDictionary<int, SiteSettings> WebsiteSettings = new ConcurrentDictionary<int, SiteSettings>();

		public WebsiteSettingsBL(IWebsiteSettingsDAL websiteSettingsDAL,
			IApplicationUserProvider applicationUserProvider)
		{
			_websiteSettingsDAL = websiteSettingsDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<SiteSettings> GetWebsiteSettingsAsync(bool clearCache = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			int currentIdWebsite;
			if (user?.Website != null)
			{
				currentIdWebsite = user.Website.IdWebsite;
			}
			else
			{
				// get the host name from the request
				var domainName = HttpContext.Current.Request.Headers[HttpRequestHeader.Host.ToString()];

				// get IdWebsite from the dictionary
				if (WebsiteDomains.ContainsKey(domainName))
				{
					WebsiteDomains.TryGetValue(domainName, out currentIdWebsite);
				}

				// get IdWebsite based on the domain name and add it to dictionary
				else
				{
					currentIdWebsite = await _websiteSettingsDAL.GetIdWebsiteByDomainAsync(domainName);
					WebsiteDomains.TryAdd(domainName, currentIdWebsite);
				}
			}

			if (!clearCache && WebsiteSettings.ContainsKey(currentIdWebsite))
			{
				WebsiteSettings.TryGetValue(currentIdWebsite, out var siteSettings);
				return siteSettings;
			}

			var siteSettingsInfo = await GetWebsiteSettingsByIdWebsiteAsync(currentIdWebsite);
			if (siteSettingsInfo == null || string.IsNullOrEmpty(siteSettingsInfo.ThemeName))
			{
				if (!WebsiteSettings.ContainsKey(0))
				{
					WebsiteSettings.TryAdd(0, Mapper.Map<SiteSettings>(await GetWebsiteSettingsByIdWebsiteAsync(0)));
				}

				WebsiteSettings.TryGetValue(0, out var defaultSiteSettings);

				if (siteSettingsInfo == null)
				{
					return defaultSiteSettings;
				}

				// extend site settings with defaults from the default website
				siteSettingsInfo.ThemeName = defaultSiteSettings?.Theme;
			}

			var currentSiteSettings = Mapper.Map<SiteSettings>(siteSettingsInfo);
            WebsiteSettings.AddOrUpdate(currentIdWebsite, currentSiteSettings, (key, existing) => currentSiteSettings);

            return currentSiteSettings;

		}

		public async Task<int> GetIdWebsiteByDomainAsync()
			=> await _websiteSettingsDAL.GetIdWebsiteByDomainAsync();

		private async Task<SiteSettingsInfo> GetWebsiteSettingsByIdWebsiteAsync(int idWebsite)
			=> await _websiteSettingsDAL.GetWebsiteSettingsByIdWebsiteAsync(idWebsite);

		/// <summary>
		/// get the user configuration JSON
		/// </summary>
		/// <returns></returns>
		public async Task<SortedDictionary<string, object>> GetUserConfigurationAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			if (user?.Configuration?.Current != null)
			{
				return new SortedDictionary<string, object>(user.Configuration.Current);
			}

			var siteSettings = await GetWebsiteSettingsAsync();
			if (string.IsNullOrEmpty(siteSettings?.Configuration))
			{
				return GetDefaultConfiguration();
			}

			try
			{
				// deserialize account feature configuration JSON
				var accountConfiguration = JObject.Parse(string.IsNullOrEmpty(siteSettings.Configuration)
					? "{}"
					: siteSettings.Configuration);

				return accountConfiguration.ToObject<SortedDictionary<string, object>>();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"Could not deserialize JSON with account feature configuration for website {siteSettings.IdWebsite}. JSON is: {siteSettings.Configuration}",
					ex));
				return new SortedDictionary<string, object>();
			}
		}

		/// <summary>
		/// get the default configuration JSON
		/// </summary>
		/// <returns></returns>
		public SortedDictionary<string, object> GetDefaultConfiguration()
			=> new SortedDictionary<string, object>(Entities.Configuration.Configuration.DefaultConfiguration);
	}
}

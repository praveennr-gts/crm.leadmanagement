using System;
using System.Collections.Concurrent;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.HttpContextInfo;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;

namespace Gabriels.CRM.BusinessLayer.WebsiteSettings
{
	public class WebsiteSettingsBL : BaseBL, IWebsiteSettingsBL
	{
		private readonly IWebsiteSettingsDAL _websiteSettingsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		// collection of website domains
		private static readonly ConcurrentDictionary<string, int> WebsiteDomains = new ConcurrentDictionary<string, int>(StringComparer.InvariantCultureIgnoreCase);
		// collection of website settings per id website
		private static readonly ConcurrentDictionary<int, SiteSettings> WebsiteSettings = new ConcurrentDictionary<int, SiteSettings>();

		public WebsiteSettingsBL(IWebsiteSettingsDAL websiteSettingsDAL, IApplicationUserProvider applicationUserProvider, IHttpContextInfoProvider httpContextInfoProvider)
		{
			_websiteSettingsDAL = websiteSettingsDAL;
			_applicationUserProvider = applicationUserProvider;
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public async Task<SiteSettings> GetWebsiteSettingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			int currentIdWebsite;

			if (user != null && user.Website != null)
			{
				currentIdWebsite = user.Website.IdWebsite;
			}
			else
			{
				// get the host name from the request
				var domainName = _httpContextInfoProvider.DomainName;

				// get idwebsite from the dictionary
				if (WebsiteDomains.ContainsKey(domainName))
				{
					WebsiteDomains.TryGetValue(domainName, out currentIdWebsite);
				}
				// get idwebsite based on the domain name and add it to dictionary
				else
				{
					currentIdWebsite = await _websiteSettingsDAL.GetIdWebsiteByDomainAsync(domainName);
					WebsiteDomains.TryAdd(domainName, currentIdWebsite);
				}
			}

			if (WebsiteSettings.ContainsKey(currentIdWebsite))
			{
				WebsiteSettings.TryGetValue(currentIdWebsite, out SiteSettings siteSettings);
				return siteSettings;				
			}
			
			var siteSettingsInfo = await _websiteSettingsDAL.GetWebsiteSettingsByIdWebsiteAsync(currentIdWebsite);

			if (siteSettingsInfo == null || string.IsNullOrEmpty(siteSettingsInfo.ThemeName))
			{
				if (!WebsiteSettings.ContainsKey(0))
				{
					WebsiteSettings.TryAdd(0, Mapper.Map<SiteSettings>(await _websiteSettingsDAL.GetWebsiteSettingsByIdWebsiteAsync(0)));
				}
				WebsiteSettings.TryGetValue(0, out SiteSettings defaultSiteSettings);

				if (siteSettingsInfo == null)
				{					
					return defaultSiteSettings;
				}

				// extend site settings with defaults from the default website
				siteSettingsInfo.ThemeName = defaultSiteSettings.Theme;
			}

			var currentSiteSettings = Mapper.Map<SiteSettings>(siteSettingsInfo);
			WebsiteSettings.TryAdd(currentIdWebsite, currentSiteSettings);
			return currentSiteSettings;
		
		}
	}
}

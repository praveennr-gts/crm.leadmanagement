using System.Net;
using System.Web;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;

namespace Gabriels.CRM.BusinessLayer.WebsiteSettings
{
	public class WebsiteSettingsBL : BaseBL, IWebsiteSettingsBL
	{
		private readonly IWebsiteSettingsDAL _websiteSettingsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private SiteSettings _siteSettings;

		public WebsiteSettingsBL(IWebsiteSettingsDAL websiteSettingsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_websiteSettingsDAL = websiteSettingsDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public SiteSettings GetWebsiteSettings()
		{
			if (_siteSettings != null)
			{
				return _siteSettings;
			}

			var user = _applicationUserProvider.GetApplicationUser();

			int currentIdWebsite;

			if (user != null && user.Website != null)
			{
				currentIdWebsite = user.Website.IdWebsite;
			}
			else
			{
				// get the host name from the request
				var domain = HttpContext.Current.Request.Headers[HttpRequestHeader.Host.ToString()];

				// get the website with settings based on the current request domain
				// if not found, return default id website (0)
				currentIdWebsite = _websiteSettingsDAL.GetIdWebsiteByDomain(domain);
			}

			var currentSiteSettings = _websiteSettingsDAL.GetWebsiteSettingsByIdWebsite(currentIdWebsite);

			if (currentSiteSettings == null || string.IsNullOrEmpty(currentSiteSettings.ThemeName))
			{
				var defaultSiteSettings = _websiteSettingsDAL.GetWebsiteSettingsByIdWebsite(0);
				if (currentSiteSettings == null)
				{
					currentSiteSettings = defaultSiteSettings;
				}
				// extend site settings with defaults from the default website
				else
				{
					currentSiteSettings.ThemeName = defaultSiteSettings.ThemeName;
				}
			}

			_siteSettings = Mapper.Map<SiteSettings>(currentSiteSettings);
			return _siteSettings;
		}
	}
}

using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.WebsiteSettings
{
	[Intercept(InterceptorService.Security)]
	public interface IWebsiteSettingsBL
	{
		Task<SiteSettings> GetWebsiteSettingsAsync(bool clearCache = false);

		Task<int> GetIdWebsiteByDomainAsync();

		Task<SortedDictionary<string, object>> GetUserConfigurationAsync();

		SortedDictionary<string, object> GetDefaultConfiguration();
	}
}

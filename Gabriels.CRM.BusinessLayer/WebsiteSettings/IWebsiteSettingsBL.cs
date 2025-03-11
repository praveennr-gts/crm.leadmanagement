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
		Task<SiteSettings> GetWebsiteSettingsAsync();

		Task<int> GetIdWebsiteByDomainAsync();

		Dictionary<string, object> GetUserConfiguration();

		Dictionary<string, object> GetDefaultConfiguration();
	}
}

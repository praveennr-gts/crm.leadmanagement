using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.WebsiteSettings;

namespace Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings
{
	[Intercept(InterceptorService.Security)]
	public interface IWebsiteSettingsDAL
	{
		int GetIdWebsiteByDomain(string domain);

		SiteSettingsInfo GetWebsiteSettingsByIdWebsite(int idWebsite);
	}
}

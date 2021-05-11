using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.WebsiteSettings;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings
{
	[Intercept(InterceptorService.Security)]
	public interface IWebsiteSettingsDAL
	{
		Task<int> GetIdWebsiteByDomainAsync(string domain);

		Task<SiteSettingsInfo> GetWebsiteSettingsByIdWebsiteAsync(int idWebsite);
	}
}

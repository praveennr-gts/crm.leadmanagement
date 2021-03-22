using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.WebsiteSettings
{
	[Intercept(InterceptorService.Security)]
	public interface IWebsiteSettingsBL
	{
		SiteSettings GetWebsiteSettings();
	}
}

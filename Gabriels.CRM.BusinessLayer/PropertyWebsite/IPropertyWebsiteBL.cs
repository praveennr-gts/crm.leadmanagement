using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	[Intercept(InterceptorService.Security)]
	public interface IPropertyWebsiteBL
	{
		Task<PropertyWebsiteData> GetPropertyWebsiteAsync(string idListing);

		Task<IEnumerable<PropertyWebsiteTheme>> GetPropertyWebsiteThemesAsync();

		Task<PropertyWebsiteData> CreatePropertyWebsiteRequestAsync(int? requestType, string idListing, string listingAddress, string domainName, int idTemplate);

		Task UpdatePropertyWebsiteSiteSettingsAsync(int idPropertyWebsite, int processStatus, string siteSettings);
	}
}
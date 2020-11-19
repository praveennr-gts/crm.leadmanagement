using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.Common.Enums;

namespace Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite
{
	[Intercept(InterceptorService.Security)]
	public interface IPropertyWebsiteDAL
	{
		Task<PropertyWebsiteDataInfo> GetPropertyWebsiteAsync(string idListing);

		Task<IEnumerable<PropertyWebsiteThemeInfo>> GetPropertyWebsiteThemesAsync(int idWebsite);

		Task<PropertyWebsiteDataInfo> CreatePropertyWebsiteRequestAsync(PropertyWebsiteRequestType requestType, int idAppUser, string idListing, string listingAddress, string domainName, int idTemplate);

		Task UpdatePropertyWebsiteSiteSettingsAsync(int idPropertyWebsite, int processStatus, string siteSettings);

		Task<PropertyWebsiteDataInfo> ExtendPropertyWebsiteExpirationDateAsync(int idAppUserContext, int idPropertyWebsite);
	}
}
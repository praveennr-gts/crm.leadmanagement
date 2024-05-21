using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;

namespace Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite
{
	[Intercept(InterceptorService.Security)]
	public interface IPropertyWebsiteDAL
	{
		Task<PropertyWebsiteDataInfo> GetPropertyWebsiteAsync(string idListing);

		Task<IEnumerable<PropertyWebsiteThemeInfo>> GetPropertyWebsiteThemesAsync(int idWebsite);

		Task<PropertyWebsiteDataInfo> CreatePropertyWebsiteRequestAsync(PropertyWebsiteRequestType requestType,
			int idAppUser, string idListing, string listingAddress, string domainName, int idTemplate, string primaryColor,
			string subscriptionId);

		Task<PropertyWebsiteDataInfo> ExtendPropertyWebsiteExpirationDateAsync(int idAppUserContext,
			int idPropertyWebsite);

		Task<IEnumerable<PWListingInfo>> GetPropertyWebsiteForMainNavAsync(IEnumerable<StringValueInfo> idListings);
	}
}

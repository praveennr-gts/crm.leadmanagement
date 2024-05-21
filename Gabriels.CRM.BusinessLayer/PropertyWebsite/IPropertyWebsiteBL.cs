using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
	using Gabriels.CRM.Common.Entities.Enums;
	using System;

	[Intercept(InterceptorService.Security)]
	public interface IPropertyWebsiteBL
	{
		Task<PropertyWebsiteData> GetPropertyWebsiteAsync(string idListing);

		Task<IEnumerable<PropertyWebsiteTheme>> GetPropertyWebsiteThemesAsync();

		Task<PropertyWebsiteData> CreatePropertyWebsiteRequestAsync(PropertyWebsiteRequestType requestType,
			string idListing, string listingAddress, string domainName, int idTemplate, string primaryColor, string subscriptionId = "");

		Task<PropertyWebsiteData> ExtendPropertyWebsiteExpirationDateAsync(int idPropertyWebsite, string idListing,
			string listingAddress);

		Task<Tuple<PropertyWebsiteData, ListingES>> GetPropertyWebsiteForMainNavAsync(IEnumerable<ListingES> listings, bool? withPW);
	}
}

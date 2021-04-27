using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	using Gabriels.CRM.Common.Entities.Enums;

	[Intercept(InterceptorService.Security)]
	public interface IPropertyWebsiteBL
	{
		Task<PropertyWebsiteData> GetPropertyWebsiteAsync(string idListing);

		Task<IEnumerable<PropertyWebsiteTheme>> GetPropertyWebsiteThemesAsync();

		Task<PropertyWebsiteData> CreatePropertyWebsiteRequestAsync(PropertyWebsiteRequestType requestType, string idListing, string listingAddress, string domainName, int idTemplate);

		Task<PropertyWebsiteData> ExtendPropertyWebsiteExpirationDateAsync(int idPropertyWebsite, string idListing, string listingAddress);
	}
}
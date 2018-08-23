using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsBL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);
		
		Task<BusinessLayer.Entities.Listings.AccountSummary> GetAccountSummaryAsync(string email, int idContact);
		
		Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetFilteredListingsAsync(int idWebsite, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo);
		
		Task<Entities.Listings.MarketPulseData> GetMarketPulseDataAsync(string addrZip);
		
		Task<int> CreatePocketListingAsync(string listingInfo, string zipCode);

		Task<bool> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode);
	}
}
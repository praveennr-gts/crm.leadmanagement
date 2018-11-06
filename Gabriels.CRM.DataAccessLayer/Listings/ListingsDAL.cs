using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using LeadCore.Utilities.EndecaSort;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingsDAL : BaseDataAccessLayer, IListingsDAL
	{
		public ListingsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate)
		{
			await ExecuteAsync("usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate", new { IdListing = idListing, IdEmailTemplate = idEmailTemplate });
		}

		public async Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idContact, int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<AccountSummaryInfo>("usp_CRM_GetListingsSummary", new { Email = email, IdContact = idContact, IdWebsite = idWebsite });
		}

		public async Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetFilteredListingsAsync(int idWebsite, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo)
		{
			return await GetEndecaFilteredListingsAsync(idWebsite, minPrice, maxPrice, bedrooms, bathrooms, refinements, attributes, recordsFrom, recordsTo);
		}

		public async Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetMatchedListingsAsync(int idWebsite, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo)
		{
			return await GetEndecaFilteredListingsAsync(idWebsite, minPrice, maxPrice, bedrooms, bathrooms, refinements, attributes, recordsFrom, recordsTo, new []{new EndecaStratifySort("IdAgents")});
		}

		public async Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string zipcode, int idWebsite, int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<MarketPulseDataInfo>("usp_GetMarketPulseByZipcode", new { Zipcode = zipcode, IdWebsite = idWebsite, IdAppUser = idAppUser });
		}
		
		public async Task<int> CreatePocketListingAsync(int idAccountGroup, int idAccount, string idAgent, string listingInfo, string zipCode)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_Listing_CreatePocketListing", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount, IdAgent = idAgent, ListingInfo = listingInfo, ZipCode = zipCode });
		}

		public async Task<int> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode, string authenticationToken)
		{
			return await ExecuteAsync("usp_Listing_UpdatePocketListing", new { IdListing = idListing, ListingInfo = listingInfo, Active = active, ZipCode = zipCode, AuthenticationToken = authenticationToken });
		}

		public async Task<IEnumerable<ListingExpenseCategoryInfo>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite)
		{
			return await QueryAsync<ListingExpenseCategoryInfo>("usp_CRM_GetListingExpenseCategories", new { idWebsite = idWebsite });
		}
	}
}

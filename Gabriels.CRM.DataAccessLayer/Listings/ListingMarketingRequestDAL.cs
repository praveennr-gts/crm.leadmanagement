using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	public class ListingMarketingRequestDAL: BaseDataAccessLayer, IListingMarketingRequestDAL
	{
		public ListingMarketingRequestDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<MarketingRequestInfo> GetListingMarketingRequestAsync(string idListing)
		{
			return await QueryFirstOrDefaultAsync<MarketingRequestInfo>("usp_Listing_GetListingMarketingRequest", new
			{
				IdListing = idListing
			});
		}

		public async Task<int> CreateListingMarketingRequestAsync(string idListing, string marketingRequestData, int preferredDesigner, string comments, int idAppUser)
		{
			return await ExecuteAsync("usp_Listing_CreateListingMarketingRequest", new
			{
				IdListing = idListing,
				MarketingRequestData = marketingRequestData,
				CreatedBy = idAppUser,
				PreferredDesigner = preferredDesigner,
				Comments = comments
			});
		}

		public async Task<RawXmlDataInfo> GetListingRawDataByIdAsync(string idListing)
		{
			return await QueryFirstOrDefaultAsync<RawXmlDataInfo>("usp_Listings_GetRawXMLDataById", new
			{
				IdListing = idListing
			});
		}

	}
}

using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingsDataDAL : BaseDataAccessLayer, IListingsDataDAL
	{
		public ListingsDataDAL(ICRMListingsSqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) : base(sqlConfigurationProvider, queryStatsMessageProvider)
		{ }

		public async Task<ListingDataInfo> GetListingInfoAsync(string accountHierarchy, string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingDataInfo>("usp_EnhanceListing_GetListingInfo", new { AccountHierarchy = accountHierarchy, IdListing = idListing });
		}

		public async Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(string accountHierarchy, string idListing)
		{
			return await QueryAsync<ListingDataMultimediaInfo>("usp_EnhanceListing_GetMultimedia", new { AccountHierarchy = accountHierarchy, IdListing = idListing });
		}		
	}
}
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingsDataDAL : BaseDataAccessLayer, IListingsDataDAL
	{
		public ListingsDataDAL(ICRMListingsSqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) : base(sqlConfigurationProvider, queryStatsMessageProvider)
		{ }

		public async Task<ListingDataInfo> GetListingInfoAsync(int idWebsite, string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingDataInfo>("usp_EnhanceListing_GetListingInfo", new { IdWebsite = idWebsite, IdListing = idListing });
		}

		public async Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(int idWebsite, string idListing)
		{
			return await QueryAsync<ListingDataMultimediaInfo>("usp_EnhanceListing_GetMultimedia", new { IdWebsite = idWebsite, IdListing = idListing });
		}
	}
}
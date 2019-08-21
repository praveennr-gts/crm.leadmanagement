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

		public async Task<TypeListingInfo> GetListingInfoAsync(int idWebsite, string idListing)
		{
			return await QueryFirstOrDefaultAsync<TypeListingInfo>("usp_EnhanceListing_GetListingInfo", new { IdWebsite = idWebsite, IdListing = idListing });
		}

		public async Task<TypeListingInfo> GetListingExtraInfoAsync(int idAccountGroup, int idAccount, string idListing)
		{
			return await QueryFirstOrDefaultAsync<TypeListingInfo>("usp_Listing_GetExtraInfo", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount, IdListing = idListing });
		}

		public async Task<TypeListingInfo> GetListingMultimediaAsync(int idWebsite, string idListing)
		{
			return await QueryFirstOrDefaultAsync<TypeListingInfo>("usp_EnhanceListing_GetMultimedia", new { IdWebsite = idWebsite, IdListing = idListing });
		}
	}
}

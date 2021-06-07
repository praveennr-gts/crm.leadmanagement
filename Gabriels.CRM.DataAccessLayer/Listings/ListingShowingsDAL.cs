using System;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingShowingsDAL: BaseDataAccessLayer, IListingShowingsDAL
	{
		public ListingShowingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider) : base(sqlConfigurationProvider,
			queryStatsMessageProvider)
		{
		}
		public async Task<int> UpdateShowingAsync(int idShowing, DateTime? startDate, DateTime? endDate, int idContactShowingAgent, int idShowingStatusOption, string note, string buyer)
		{
			return await ExecuteAsync("usp_Listing_UpdateShowingEvent", new
			{
				IdShowingEvent = idShowing,
				StartDate = startDate,
				EndDate = endDate,
				IdContactShowingAgent = idContactShowingAgent,
				IdShowingStatusOption = idShowingStatusOption,
				Note = note,
				Buyer = buyer
			});
		}
	}
}

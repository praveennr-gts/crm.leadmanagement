using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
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

		public async Task<int> DeleteShowingAsync(int idShowing)
		{
			return await ExecuteAsync("usp_Listing_DeleteShowingEvent", new
			{
				IdShowingEvent = idShowing
			});
		}

		public async Task<int> AppendRecordLookupAsync(string idListing, string thumbnail, string channel, string title)
		{
			return await ExecuteAsync("usp_Utility_AppendRecordLookup", new
			{
				IdRecord = idListing,
				Channel = channel,
				PropertyThumbnail = thumbnail,
				Title = title
			});
		}

		public async Task<int> AddShowingAsync(string idListing, DateTime? startDate, DateTime? endDate, int idContactShowingAgent, int idShowingStatusOption, string note, string idListingAgent, string buyer)
		{
			return await ExecuteAsync("usp_Listing_CreateShowingEvent", new
			{
				IdListing = idListing,
				StartDate = startDate,
				EndDate = endDate,
				IdContactShowingAgent = idContactShowingAgent,
				IdShowingStatusOption = idShowingStatusOption,
				Note = note,
				IdListingAgent = idListingAgent,
				Buyer = buyer
			});
		}

		public async Task<IEnumerable<ListingShowingInfo>> GetAllShowingsAsync(int idAccount, int idAccountGroup, string idAgent)
		{
			return await QueryAsync<ListingShowingInfo>("usp_Listing_GetShowingEvent", new
			{
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup,
				IdAgent = idAgent
			});
		}

		public async Task<IEnumerable<ListingShowingInfo>> GetShowingsAsync(string idListing)
		{
			return await QueryAsync<ListingShowingInfo>("usp_Listing_GetShowingEventById", new
			{
				IdListing = idListing
			});
		}

	}
}

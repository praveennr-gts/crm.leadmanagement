using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingsInstructionsDAL: BaseDataAccessLayer, IListingsInstructionsDAL
	{
		public ListingsInstructionsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider) : base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<ListingInstructionsInfo> GetInstructionsAsync(string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingInstructionsInfo>("usp_Listing_GetShowingInstruction", new
			{
				IdListing = idListing
			});
		}

		public async Task<int> UpdateInstructionsAsync(string idListing, char ifActive, char ifVacant,
			int idShowingInstructionOption, int idEntryInstructionOption, string instructionDetail, string note)
		{
			return await ExecuteAsync("usp_Listing_UpdateShowingInstruction", new
			{
				IdListing = idListing,
				ActivelyShown = ifActive,
				Vacant = ifVacant,
				IdShowingInstructionOption = idShowingInstructionOption,
				IdEntryInstructionOption = idEntryInstructionOption,
				InstructionDetail = instructionDetail,
				SpecialNotes = note
			});
		}

	}
}

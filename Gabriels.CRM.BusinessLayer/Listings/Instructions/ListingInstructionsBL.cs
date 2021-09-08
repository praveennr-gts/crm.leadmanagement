using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.Instructions
{
	public class ListingInstructionsBL : BaseBL, IListingInstructionsBL
	{
		private readonly IListingsInstructionsDAL _listingsInstructionsDAL;

		public ListingInstructionsBL(IListingsInstructionsDAL listingsInstructionsDAL)
		{
			_listingsInstructionsDAL = listingsInstructionsDAL;
		}

		public async Task<ListingInstruction> GetInstructionsAsync(string idListing)
		{
			var result = await _listingsInstructionsDAL.GetInstructionsAsync(idListing);
			return result == null ? new ListingInstruction() : Mapper.Map<ListingInstructionsInfo, ListingInstruction>(result);
		}

		public async Task<bool> UpdateInstructionsAsync(string idListing, char ifActive, char ifVacant, int idShowingInstructionOption, int idEntryInstructionOption, string instructionDetail, string note)
		{
			var rowsAffected = await _listingsInstructionsDAL.UpdateInstructionsAsync(idListing, ifActive, ifVacant, idShowingInstructionOption, idEntryInstructionOption, instructionDetail, note);

			return (rowsAffected > 0);
		}
	}
}

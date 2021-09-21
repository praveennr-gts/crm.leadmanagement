using Gabriels.CRM.BusinessLayer.Entities.Listings;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings.Instructions
{
	public interface IListingInstructionsBL
	{
		Task<ListingInstruction> GetInstructionsAsync(string idListing);

		Task<bool> UpdateInstructionsAsync(string idListing, char ifActive, char ifVacant,
			int idShowingInstructionOption, int idEntryInstructionOption, string instructionDetail, string note);
	}
}

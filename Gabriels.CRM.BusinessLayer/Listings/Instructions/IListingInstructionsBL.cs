using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings.Instructions
{
	public interface IListingInstructionsBL
	{
		Task<Entities.Listings.Instructions> GetInstructionsAsync(string idListing);

		Task<bool> UpdateInstructionsAsync(string idListing, char ifActive, char ifVacant,
			int idShowingInstructionOption, int idEntryInstructionOption, string instructionDetail, string note);
	}
}

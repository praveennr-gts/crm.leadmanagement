using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	public interface IListingsInstructionsDAL
	{
		Task<ListingInstructionsInfo> GetInstructionsAsync(string idListing);

		Task<int> UpdateInstructionsAsync(string idListing, char ifActive, char ifVacant,
			int idShowingInstructionOption, int idEntryInstructionOption, string instructionDetail, string note);

	}
}

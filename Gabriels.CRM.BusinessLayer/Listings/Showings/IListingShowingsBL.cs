using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.Showings
{
	public interface IListingShowingsBL
	{
		Task<bool> UpdateShowingAsync(int idShowing, string startDate, string endDate, int idContactShowingAgent,
			int idShowingStatusOption, string note, string buyer);

		Task<bool> DeleteShowingAsync(int idShowing);

		Task<bool> AppendRecordLookupAsync(string idListing, string thumbnail, string channel, string title);

		Task<bool> AddShowingAsync(string idListing, string startDate, string endDate, int idContactShowingAgent,
			int idShowingStatusOption, string note, string idListingAgent, string buyer);

		Task<IEnumerable<ListingShowing>> GetAllShowingsAsync();

		Task<IEnumerable<ListingShowing>> GetShowingsAsync(string idListing);
	}
}

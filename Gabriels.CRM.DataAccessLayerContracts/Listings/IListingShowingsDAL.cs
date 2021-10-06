using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	public interface IListingShowingsDAL
	{
		Task<int> UpdateShowingAsync(int idShowing, DateTime? startDate, DateTime? endDate, int idContactShowingAgent,
			int idShowingStatusOption, string note, string buyer);

		Task<int> DeleteShowingAsync(int idShowing);

		Task<int> AppendRecordLookupAsync(string idListing, string thumbnail, string channel, string title);

		Task<int> AddShowingAsync(string idListing, DateTime? startDate, DateTime? endDate, int idContactShowingAgent,
			int idShowingStatusOption, string note, string idListingAgent, string buyer);

		Task<IEnumerable<ListingShowingInfo>> GetAllShowingsAsync(int idAccount, int idAccountGroup, string idAgent);

		Task<IEnumerable<ListingShowingInfo>> GetShowingsAsync(string idListing);
	}
}

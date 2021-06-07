using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	public interface IListingShowingsDAL
	{
		Task<int> UpdateShowingAsync(int idShowing, DateTime? startDate, DateTime? endDate, int idContactShowingAgent,
			int idShowingStatusOption, string note, string buyer);
	}
}

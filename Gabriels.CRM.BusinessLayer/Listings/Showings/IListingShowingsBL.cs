using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings.Showings
{
	public interface IListingShowingsBL
	{
		Task<bool> UpdateShowingAsync(int idShowing, string startDate, string endDate, int idContactShowingAgent,
			int idShowingStatusOption, string note, string buyer);
	}
}

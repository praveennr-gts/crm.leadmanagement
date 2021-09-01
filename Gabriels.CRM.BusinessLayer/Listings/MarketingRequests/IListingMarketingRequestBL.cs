using Gabriels.CRM.BusinessLayer.Entities.Listings;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings.MarketingRequests
{
	public interface IListingMarketingRequestBL
	{
		Task<MarketingRequest> GetListingMarketingRequestAsync(string idListing);
		Task<bool> CreateListingMarketingRequestAsync(string idListing, string marketingRequestData, int preferredDesigner, string comments);
	}
}

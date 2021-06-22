using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	public interface IListingMarketingRequestDAL
	{
		Task<MarketingRequestInfo> GetListingMarketingRequestAsync(string idListing);
		Task<int> CreateListingMarketingRequestAsync(string idListing, string marketingRequestData, int preferredDesigner, string comments, int idAppUser);
		Task<RawXmlDataInfo> GetListingRawDataByIdAsync(string idListing);
	}
}

using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Dashboard;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Dashboard;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Dashboard
{
	public class DashboardBL : BaseBL, IDashboardBL
	{
		private readonly IDashboardDAL _dashboardDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IMD5Hasher _md5Hasher;
		private readonly IListingsBL _listingsBL;

		public DashboardBL(IDashboardDAL dashboardDAL, IApplicationUserProvider applicationUserProvider, IMD5Hasher md5Hasher, IListingsBL listingsBL)
		{
			_dashboardDAL = dashboardDAL;
			_applicationUserProvider = applicationUserProvider;
			_md5Hasher = md5Hasher;
			_listingsBL = listingsBL;
		}

		public async Task<ActivityTicker> GetActivityTickerCountsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _dashboardDAL.GetActivityTickerCountsAsync(user.CurrentContext.IdAppUserContext);

			// Get Total My Listings Count from ES
			var filters = new Dictionary<string, object>
			{
				{ "maxrecords", 0 }
			};
			var myListings = await _listingsBL.GetFilteredListingsAsync(
								filters,
								Gabriels.CRM.BusinessLayer.Entities.Enums.ListingFilterType.AgentListings);
			result.TotalMyListings = myListings?.Item2 ?? 0;

			return Mapper.Map<ActivityTicker>(result);
		}
	}
}

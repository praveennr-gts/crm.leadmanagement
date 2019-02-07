using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Deals;

namespace Gabriels.CRM.BusinessLayer.Deals
{
	public class DealsBL : BaseBL, IDealsBL
	{
		private readonly IDealsDAL _dealsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public DealsBL(IDealsDAL dealsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_dealsDAL = dealsDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<IEnumerable<DealType>> GetDealTypesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return Mapper.Map<IEnumerable<DealType>>(await _dealsDAL.GetDealTypesAsync(user.Website.IdWebsite));
		}		

		public async Task<IEnumerable<DealStatus>> GetDealStatusesTypesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return Mapper.Map<IEnumerable<DealStatus>>(await _dealsDAL.GetDealStatusesTypesAsync(user.Website.IdWebsite));
		}
	}
}
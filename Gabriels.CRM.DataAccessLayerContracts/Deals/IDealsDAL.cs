using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;

namespace Gabriels.CRM.DataAccessLayerContracts.Deals
{
	[Intercept(InterceptorService.Security)]
	public interface IDealsDAL
	{
		Task<IEnumerable<DealTypeInfo>> GetDealTypesStatusesAsync(int idWebsite);

		Task<DealInfo> GetDealByIdDealAsync(int idDeal, string authenticationToken);
		
	}
}
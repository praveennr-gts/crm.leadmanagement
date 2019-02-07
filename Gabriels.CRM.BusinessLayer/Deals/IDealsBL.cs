using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Deals
{
	[Intercept(InterceptorService.Security)]
	public interface IDealsBL
	{
		Task<IEnumerable<DealType>> GetDealTypesAsync();

		Task<IEnumerable<DealStatus>> GetDealStatusesTypesAsync();
	}
}
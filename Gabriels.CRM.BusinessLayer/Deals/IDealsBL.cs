using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.Common.Interceptors.Setup;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Deals
{
	[Intercept(InterceptorService.Security)]
	public interface IDealsBL
	{
		Task<IEnumerable<DealType>> GetDealTypesStatusesAsync();

		Task<IEnumerable<DealSide>> GetDealSidesStatusesAsync();

		Task<Deal> GetDealByIdDealAsync(int idDeal);

		Task<Tuple<IEnumerable<Deal>, int>> GetDealsAsync(int? recordsFrom, int? recordsTo, string searchTerm, string orderBy,
			bool? orderAscending, int? dealStatus, int? channel, DateTime? startDate, DateTime? endDate,
			IEnumerable<ContactType> contactTypes);
	}
}
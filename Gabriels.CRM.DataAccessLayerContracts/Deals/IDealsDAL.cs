using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Deals
{
	[Intercept(InterceptorService.Security)]
	public interface IDealsDAL
	{
		Task<IEnumerable<DealTypeInfo>> GetDealTypesStatusesAsync(int idWebsite);

		Task<IEnumerable<DealSideInfo>> GetDealSidesStatusesAsync(int idWebsite);

		Task<DealInfo> GetDealByIdDealAsync(int idDeal, string authenticationToken);

		Task<Tuple<IEnumerable<DealInfo>, int>> GetDealsAsync(int idAppUser, int? recordsFrom, int? recordsTo, string searchTerm, string orderBy,
			bool? orderAscending, int? idDealStatus, int? idDealType, DateTime? startDate, DateTime? endDate,
			IEnumerable<ContactTypeInfo> contactTypes);
	}
}
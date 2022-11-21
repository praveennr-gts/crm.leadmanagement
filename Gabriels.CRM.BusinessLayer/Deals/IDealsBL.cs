using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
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

		Task<IEnumerable<DealSide>> GetDealSidesAsync();

		Task<Deal> GetDealByIdDealAsync(int idDeal);

		Task<Tuple<IEnumerable<Deal>, int>> GetDealsAsync(int? recordsFrom, int? recordsTo, string searchTerm,
			string orderBy, bool? orderAscending, int? dealStatus, int? channel, DateTime? startDate, DateTime? endDate,
			IEnumerable<ContactType> contactTypes);

		Task<IEnumerable<Deal>> GetDealsByIdLeadAsync(int idLead);

		Task<bool> AddDealAsync(int idAppUser, int idLead, int? idReferralAgent, string idListing, int? idDealStatus, string displayAddress,
			double listingPrice, string mlsId, double contractPrice, DateTime? startDate, DateTime? closingDate,
			int idDealSide, List<StringValue> idsAgentBuy, List<StringValue> idsAgentList, int? idDealType,
			double? referralAmount, decimal? referralRate, double? commissionBuy, double? commissionList,
			string paidDate);

		Task<bool> UpdateDealAsync(int idDeal, int? idLead, int? idReferralAgent, int? idDealStatus, double? listingPrice,
			double? contractPrice, DateTime? startDate, DateTime? closingDate, int? idDealSide,
			IEnumerable<StringValue> idsAgentBuy, IEnumerable<StringValue> idsAgentList, double? commissionBuy,
			double? commissionList, int? idDealType, string paidDate, double? referralAmount, decimal? referralRate);

		Task<bool> DeleteDeal(int idDeal);
	}
}

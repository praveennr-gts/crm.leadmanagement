using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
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
		Task<IEnumerable<DealTypeInfo>> GetDealTypesStatusesAsync(int idWebsite, bool isAdminUser);

		Task<IEnumerable<DealSideInfo>> GetDealSidesAsync(int idWebsite);

		Task<DealInfo> GetDealByIdDealAsync(int idDeal, int idAppUserContext);

		Task<Tuple<IEnumerable<DealInfo>, int>> GetDealsAsync(int idAppUserContext, int? recordsFrom, int? recordsTo,
			string searchTerm, string orderBy, bool? orderAscending, int? idDealStatus, int? idDealType,
			DateTime? startDate, DateTime? endDate, IEnumerable<ContactTypeInfo> contactTypes);

		Task<IEnumerable<DealInfo>> GetDealsByIdLeadAsync(int idLead);

		Task<int> AddDealAsync(int idAccount, int idAccountGroup, string idUser, int idAppUser, int idLead, int? idReferralAgent, string idListing,
			int? idDealStatus, string displayAddress, double listingPrice, string mlsId, double contractPrice,
			DateTime? startDate, DateTime? closingDate, int idDealSide, IEnumerable<StringValueInfo> idsAgentBuy,
			IEnumerable<StringValueInfo> idsAgentList, int? idDealType, double? referralAmount, decimal? referralRate,
			double? commissionBuy, double? commissionList, DateTime? paidDate);

		Task<int> UpdateDealAsync(int idDeal, int? idLead, int? idReferralAgent, int? idDealStatus, double? listingPrice, double? contractPrice,
			DateTime? startDate, DateTime? closingDate, int? idDealSide, IEnumerable<StringValueInfo> idsAgentBuy,
			IEnumerable<StringValueInfo> idsAgentList, double? commissionBuy, double? commissionList, int? idDealType,
			DateTime? paidDate, double? referralAmount, decimal? referralRate);

		Task<int> DeleteDeal(int idDeal);
	}
}

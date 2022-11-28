using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Deals.Processors;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Deals
{
	public class DealsBL : BaseBL, IDealsBL
	{
		private readonly IDealsDAL _dealsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IDealCollectionProcessor _dealCollectionProcessor;

		public DealsBL(IDealsDAL dealsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_dealsDAL = dealsDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public DealsBL(IDealsDAL dealsDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL,
			IDealCollectionProcessor dealCollectionProcessor)
		{
			_dealsDAL = dealsDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_dealCollectionProcessor = dealCollectionProcessor;
		}

		public async Task<IEnumerable<DealType>> GetDealTypesStatusesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return Mapper.Map<IEnumerable<DealType>>(await _dealsDAL.GetDealTypesStatusesAsync(user.Website.IdWebsite, user.RecordType == RecordType.Broker));
		}

		public async Task<IEnumerable<DealSide>> GetDealSidesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return Mapper.Map<IEnumerable<DealSide>>(await _dealsDAL.GetDealSidesAsync(user.Website.IdWebsite));
		}

		public async Task<Deal> GetDealByIdDealAsync(int idDeal)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _dealsDAL.GetDealByIdDealAsync(idDeal, user.CurrentContext.IdAppUserContext);
			var deal = Mapper.Map<Deal>(result);
			if (deal != null)
			{
				await _dealCollectionProcessor.ProcessAsync(new List<Deal> {deal});
			}

			return deal;
		}

		public async Task<Tuple<IEnumerable<Deal>, int>> GetDealsAsync(int? recordsFrom, int? recordsTo,
			string searchTerm, string orderBy, bool? orderAscending, int? idDealStatus, int? idDealType,
			DateTime? startDate, DateTime? endDate, IEnumerable<ContactType> contactTypes)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _dealsDAL.GetDealsAsync(user.CurrentContext.IdAppUserContext, recordsFrom, recordsTo,
				searchTerm, orderBy, orderAscending, idDealStatus, idDealType,
				_timeZoneBL.ConvertToServerTimeZone(startDate, user.UTCOffsetMinutes),
				_timeZoneBL.ConvertToServerTimeZone(endDate, user.UTCOffsetMinutes),
				Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes));
			var deals = Mapper.Map<IEnumerable<Deal>>(result.Item1);
			var count = result.Item2;
			await _dealCollectionProcessor.ProcessAsync(deals);
			return new Tuple<IEnumerable<Deal>, int>(deals, count);
		}

		/// <summary>
		/// Should replace DealController.GetLeadDeals soon.
		/// </summary>
		/// <param name="idLead"></param>
		/// <returns></returns>
		public async Task<IEnumerable<Deal>> GetDealsByIdLeadAsync(int idLead)
		{
			try
			{
				var result = await _dealsDAL.GetDealsByIdLeadAsync(idLead);
				var deals = Mapper.Map<IEnumerable<Deal>>(result);
				await _dealCollectionProcessor.ProcessAsync(deals);
				return deals;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"GetDealsByIdLeadAsync {idLead} Error ", ex));
				return null;
			}
		}

		public async Task<bool> AddDealAsync(int idAppUser, int idLead, int? idReferralAgent, string idListing, int? idDealStatus,
			string displayAddress, double listingPrice, string mlsId, double contractPrice, DateTime? startDate,
			DateTime? closingDate, int idDealSide, List<StringValue> idsAgentBuy, List<StringValue> idsAgentList,
			int? idDealType, double? referralAmount, decimal? referralRate, double? commissionBuy,
			double? commissionList, string paidDate)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();

			var idAccount = currentUser.CurrentContext.IdAccount;
			var idAccountGroup = currentUser.CurrentContext.IdAccountGroup;
			var idUser = currentUser.IdUser;

			try
			{
				var rowsAffected = await _dealsDAL.AddDealAsync(idAccount, idAccountGroup, idUser, idAppUser, idLead,
					idReferralAgent, idListing, idDealStatus, displayAddress, listingPrice, mlsId, contractPrice,
					_timeZoneBL.ConvertToServerTimeZone(startDate, currentUser.UTCOffsetMinutes),
					_timeZoneBL.ConvertToServerTimeZone(closingDate, currentUser.UTCOffsetMinutes),
					idDealSide, Mapper.Map<IEnumerable<StringValueInfo>>(idsAgentBuy),
					Mapper.Map<IEnumerable<StringValueInfo>>(idsAgentList), idDealType, referralAmount, referralRate,
					commissionBuy, commissionList,
					_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(paidDate),
						currentUser.UTCOffsetMinutes));

				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DealController AddDeal  Error for IdLead[{idLead}] IdListing[{idListing}] created by [{idUser}]",
					ex));
			}

			return false;
		}

		public async Task<bool> UpdateDealAsync(int idDeal, int? idLead, int? idReferralAgent, int? idDealStatus, double? listingPrice,
			double? contractPrice, DateTime? startDate, DateTime? closingDate, int? idDealSide,
			IEnumerable<StringValue> idsAgentBuy, IEnumerable<StringValue> idsAgentList, double? commissionBuy,
			double? commissionList, int? idDealType, string paidDate, double? referralAmount, decimal? referralRate)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();

			try
			{
				// TODO: confirm that we don't need to reproduce this log anymore.
				//var joinedParameters = string.Join(" ,",
				//	parameters.Select(param => $" {param.ParameterName}='{Convert.ToString(param.Value)}' ")
				//		.ToArray());
				//ExceptionLogger.LogException(new CRMException($"usp_CRM_UpdateDeal {joinedParameters}"));

				var rowsAffected = await _dealsDAL.UpdateDealAsync(idDeal, idLead, idReferralAgent, idDealStatus, listingPrice, contractPrice,
					_timeZoneBL.ConvertToServerTimeZone(startDate, currentUser.UTCOffsetMinutes),
					_timeZoneBL.ConvertToServerTimeZone(closingDate, currentUser.UTCOffsetMinutes), idDealSide,
					Mapper.Map<IEnumerable<StringValueInfo>>(idsAgentBuy),
					Mapper.Map<IEnumerable<StringValueInfo>>(idsAgentList), commissionBuy, commissionList, idDealType,
					_timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(paidDate),
						currentUser.UTCOffsetMinutes), referralAmount, referralRate);

				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"DealController UpdateDeal  Error - IdDeal [{idDeal}]",
					ex));
			}

			return false;
		}

		public async Task<bool> DeleteDeal(int idDeal)
		{
			try
			{
				var rowsAffected = await _dealsDAL.DeleteDeal(idDeal);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"DealController DeleteDeal  Error - IdDeal [{idDeal}]",
					ex));
			}

			return false;
		}
	}
}

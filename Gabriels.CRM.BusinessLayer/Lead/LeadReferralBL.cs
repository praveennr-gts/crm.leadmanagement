using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadReferralBL : BaseBL, ILeadReferralBL
	{
		private readonly ILeadReferralDAL _leadReferralDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public LeadReferralBL(ILeadReferralDAL leadReferralDAL, IApplicationUserProvider applicationUserProvider)
		{
			_leadReferralDAL = leadReferralDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public LeadReferralBL(ILeadReferralDAL leadReferralDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_leadReferralDAL = leadReferralDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<IEnumerable<LeadReferralSources>> GetLeadReferralSourcesAsync()
		{
			var results = await _leadReferralDAL.GetLeadReferralSourcesAsync();
			return Mapper.Map<IEnumerable<LeadReferralSources>>(results);
		}

		public async Task<IEnumerable<LeadReferralCategory>> GetLeadReferralCategoryAsync()
		{
			var results = await _leadReferralDAL.GetLeadReferralCategoryAsync();
			return Mapper.Map<IEnumerable<LeadReferralCategory>>(results);
		}

		public async Task<IEnumerable<LeadReferralStatus>> GetContactReferralStatusAsync()
		{
			var results = await _leadReferralDAL.GetContactReferralStatusAsync();
			return Mapper.Map<IEnumerable<LeadReferralStatus>>(results);
		}

		public async Task<IEnumerable<LeadReferralAgents>> GetLeadReferralAgentsAsync()
		{
			var results = await _leadReferralDAL.GetLeadReferralAgentsAsync();
			return Mapper.Map<IEnumerable<LeadReferralAgents>>(results);
		}

		public async Task<bool> DeleteLeadReferralAsync(int idReferral)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _leadReferralDAL.DeleteLeadReferralAsync(idReferral, user.IdAppUser) > 0;
		}

		public async Task<FilteredTableSearchResult> GetLeadReferralsAsync(int referralType, DateTime? start = null, DateTime? end = null, string service = null, int recordsFrom = 0,
			int? recordsTo = null, string searchTerm = null, string orderBy = "Date", bool orderAscending = true)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var results = await _leadReferralDAL.GetLeadReferralsAsync(user.IdAppUser, referralType, start, end, service, recordsFrom, 
				recordsTo, searchTerm, orderBy, orderAscending);
			var leadReferral = Mapper.Map<IEnumerable<LeadReferral>>(results).ToList();
			var totalResults = 0;

			foreach (var t in leadReferral)
			{
				t.Date = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(t.Date, user.UTCOffsetMinutes), "M/d/yyyy") ?? string.Empty;
				t.ClosingDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(t.Date, user.UTCOffsetMinutes), "M/d/yyyy") ?? string.Empty;
				t.CheckMailed = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(t.Date, user.UTCOffsetMinutes), "M/d/yyyy") ?? string.Empty;
				totalResults = t.TotalResults;
			}

			return new FilteredTableSearchResult
			{
				Data = leadReferral,
				TotalResults = totalResults
			};
		}

		public async Task<IEnumerable<LeadReferral>> GetLeadReferralInfoAsync(int idReferral)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var results = await _leadReferralDAL.GetLeadReferralInfoAsync(user.IdAppUser, idReferral);
			return Mapper.Map<IEnumerable<LeadReferral>>(results);
		}

		public async Task<bool> AddLeadReferralInfoAsync(string date, string referralSource, string referringAgent, string receivingBroker,
			string brokerContact, string phoneNo, string clientName, string clientPhoneNo, string service, string address, string category, decimal? agentFee,
			string followUp, decimal? referralDueOut, string notes, string status, decimal? contractPrice, string closingDate, decimal? salePrice, decimal? actionCommission,
			decimal? referralReceived, decimal? referralPaidOut, string property, decimal? paidToCartus, decimal? paidToAgent, string checkMailed, int? referralType,
			string idAgent, int? registered)
		{
			return await _leadReferralDAL.AddLeadReferralInfoAsync(date, referralSource,
				referringAgent, receivingBroker, brokerContact, phoneNo, clientName, clientPhoneNo, service,
				address, category, agentFee, followUp, referralDueOut, notes, status, contractPrice, closingDate,
				salePrice, actionCommission, referralReceived, referralPaidOut, property, paidToCartus,
				paidToAgent, checkMailed, referralType, idAgent, registered) > 0;
		}
	}
}

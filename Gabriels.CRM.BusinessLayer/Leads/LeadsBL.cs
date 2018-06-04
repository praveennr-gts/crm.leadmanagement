using System;
using System.Threading.Tasks;
using System.Transactions;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Leads;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Leads;
using Gabriels.CRM.DataAccessLayerContracts.Leads;

namespace Gabriels.CRM.BusinessLayer.Leads
{
	public class LeadsBL : BaseBL, ILeadsBL
	{
		private readonly ILeadsDAL _leadsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IContactsBL _contactsBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public LeadsBL(ILeadsDAL leadsDAL, ITimeZoneBL timeZoneBL, IContactsBL contactsBL, IApplicationUserProvider applicationUserProvider)
		{
			_leadsDAL = leadsDAL;
			_timeZoneBL = timeZoneBL;
			_contactsBL = contactsBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<Lead> GetLeadAsync(int idLead)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var leadInfo = await _leadsDAL.GetLeadAsync(idLead, user.Token);

			var lead =  Mapper.Map<Lead>(leadInfo);

			lead.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(lead.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
			lead.Birthday = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(lead.Birthday, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
			lead.Anniversary = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(lead.Anniversary, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
			lead.PurchaseDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(lead.PurchaseDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
			lead.LastActive = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(lead.LastActive, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

			if (lead.FamilyMembers != null)
			{
				lead.FamilyMembers.ForEach(familyMember =>
				{
					familyMember.Birthday = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(familyMember.Birthday, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
				});
			}

			return lead;
		}

		public async Task<LeadResult> CreateLeadAsync(Lead lead)
		{
			LeadResult result;
			var user = _applicationUserProvider.GetApplicationUser();

			using (var transaction = new TransactionScope())
			{
				var contactResult = await _contactsBL.CreateContactAsync(lead);

				var leadInfo = Mapper.Map<LeadInfo>(lead);

				var leadResult = await _leadsDAL.CreateLeadAsync(leadInfo, contactResult.Id, user.Token);

				result = Mapper.Map<LeadResult>(leadResult);

				transaction.Complete();
			}

			return result;
		}

		public async Task UpdateLeadAsync(Lead lead)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			using (var transaction = new TransactionScope())
			{
				await _contactsBL.UpdateContactAsync(lead);

				var leadInfo = Mapper.Map<LeadInfo>(lead);

				await _leadsDAL.UpdateLeadAsync(leadInfo, lead.IdContact, user.Token);

				transaction.Complete();
			}
		}
	}
}

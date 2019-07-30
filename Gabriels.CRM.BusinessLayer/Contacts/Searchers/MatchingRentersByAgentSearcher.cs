using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public class MatchingRentersByAgentSearcher : BaseBL, IMatchingRentersByAgentSearcher
	{

		private readonly IMatchingRentersByAgentResultsGetter _matchingRentersByAgentResultsGetter;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsByContactIdsResultGetter _contactsByContactIdsResultGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;

		public MatchingRentersByAgentSearcher(IMatchingRentersByAgentResultsGetter matchingRentersByAgentResultsGetter,
			IAccountDAL accountDAL,
			IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter)
		{

			_matchingRentersByAgentResultsGetter = matchingRentersByAgentResultsGetter;
			_accountDAL = accountDAL;
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
		}
		public async Task<IEnumerable<Contact>> GetAsync(int idAppUser, int idContact)
		{

			var appUserAgent = await _accountDAL.GetApplicationUserInfoByIdAppUserAsync(idAppUser);

			var results = await _contactsByContactIdsResultGetter.GetAsync(new List<int> { idContact }, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.Preference.Landlord });
			
			if(!results.ToList().Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();

			LandlordESInfo landlordESInfo = contactES?.Preference?.Landlord ?? new LandlordESInfo();

			return await getMatchedContacts(appUserAgent.IdAccountGroup, appUserAgent.IdAccount, appUserAgent.IdRecord, landlordESInfo);		

		}
		public async Task<IEnumerable<Contact>> GetAsync(int idContact)
		{

			var results = await _contactsByContactIdsResultGetter.GetAsync(new List<int> { idContact }, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.Preference.Landlord, contact => contact.IdAccount, contact => contact.IdAccountGroup, contact => contact.IdAgent });

			if (!results.ToList().Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();

			LandlordESInfo landlordESInfo = contactES?.Preference?.Landlord ?? new LandlordESInfo();

			return await getMatchedContacts(contactES.IdAccountGroup, contactES.IdAccount.HasValue ? contactES.IdAccount.Value : 0, contactES.IdAgent, landlordESInfo);

		}

		private async Task<IEnumerable<Contact>> getMatchedContacts(int idAccountGroup, int idAccount, string idAgent, LandlordESInfo landlordESInfo)		
		{
			var contacts = await _matchingRentersByAgentResultsGetter.GetAsync(idAccountGroup, idAccount, idAgent, landlordESInfo);

			var contactInfoCollection = await Task.WhenAll(contacts.ToList().ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));


			var result = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection);

			return result;
		}
	}
}

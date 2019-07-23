using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class MatchingRentersByAgentBL : BaseBL, IMatchingRentersByAgentBL
	{

		private readonly IMatchingRentersByAgentResultsGetter _matchingContactsResultGetter;
		private readonly IAccountBL _accountBL;
		private readonly IContactDetailsByIdContactResultGetter _contactDetailsByIdContactGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;

		public MatchingRentersByAgentBL(IMatchingRentersByAgentResultsGetter matchingContactsResultGetter,
			IAccountBL accountBL,
			IContactDetailsByIdContactResultGetter contactDetailsByIdContactGetter,
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter)
		{

			_matchingContactsResultGetter = matchingContactsResultGetter;
			_accountBL = accountBL;
			_contactDetailsByIdContactGetter = contactDetailsByIdContactGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
		}
		public async Task<IEnumerable<Contact>> GetMatchingRentersByAgentAsync(int idAppUser, int idContact)
		{

			var appUserAgent = await _accountBL.GetApplicationUserInfoByIdAppUserAsync(idAppUser);

			var contactES = await _contactDetailsByIdContactGetter.GetRecordAsync(idContact, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.Preference.Landlord });

			LandlordESInfo landlordESInfo = contactES?.Preference?.Landlord ?? new LandlordESInfo();

			var contacts = await _matchingContactsResultGetter.GetAsync(appUserAgent.IdAccountGroup, appUserAgent.IdAccount, appUserAgent.IdAgent, landlordESInfo);

			var contactInfoCollection = await Task.WhenAll(contacts.ToList().ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));

			var result = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection);

			return result;

		}
	}
}

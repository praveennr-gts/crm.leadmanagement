using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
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
	public class MatchingRentersSearcher : BaseBL, IMatchingRentersSearcher
	{
		private readonly IMatchingRentersByAgentSearcher _matchingRentersByAgentSearcher;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsByContactIdsResultGetter _contactsByContactIdsResultGetter;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public MatchingRentersSearcher(IMatchingRentersByAgentSearcher matchingRentersByAgentSearcher,
			IAccountDAL accountDAL,
			IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IApplicationUserProvider applicationUserProvider
			)
		{
			_matchingRentersByAgentSearcher = matchingRentersByAgentSearcher;
			_accountDAL = accountDAL;
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<IEnumerable<Contact>> GetAsync(int idAppUser, int idContact)
		{
			var appUserAgent = await _accountDAL.GetApplicationUserInfoByIdAppUserAsync(idAppUser);
			var results = (await _contactsByContactIdsResultGetter.GetAsync(new List<int> {idContact},
				new List<Expression<Func<ContactESInfo, object>>>
				{
					contact => contact.Id, 
					contact => contact.Preference.Landlords
				})).ToList();
			
			if(!results.Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();
			var landlordESInfo = contactES?.Preference?.Landlords.FirstOrDefault() ?? new LandlordESInfo();

			return await _matchingRentersByAgentSearcher.GetAsync(appUserAgent.AccountHierarchy, appUserAgent.IdRecord, landlordESInfo);		
		}

		public async Task<IEnumerable<Contact>> GetAsync(int idContact)
		{
			var results = (await _contactsByContactIdsResultGetter.GetAsync(new List<int> {idContact},
				new List<Expression<Func<ContactESInfo, object>>>
				{
					contact => contact.Id,
					contact => contact.IdAccountGroup,
					contact => contact.IdAccount,
					contact => contact.IdAgent,
					contact => contact.Preference.Landlords
				})).ToList();

			if (!results.Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();
			var landlordESInfo = contactES?.Preference?.Landlords.FirstOrDefault() ?? new LandlordESInfo();
			var user = _applicationUserProvider.GetApplicationUser();

			return await _matchingRentersByAgentSearcher.GetAsync(user.AccountHierarchy, user.IdAgent, landlordESInfo);
		}
	}
}

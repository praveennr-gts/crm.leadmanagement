using Gabriels.CRM.BusinessLayer.Base;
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
	public class AgentsWithMatchingRentersSearcher : BaseBL, IAgentsWithMatchingRentersSearcher
	{
		private readonly IAgentsWithMatchingRentersGetter _agentsWithMatchingRentersGetter;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsByContactIdsResultGetter _contactsByContactIdsResultGetter;

		public AgentsWithMatchingRentersSearcher(IAgentsWithMatchingRentersGetter agentsWithMatchingRentersGetter,
			IAccountDAL accountDAL,
			IContactsByContactIdsResultGetter contactsByContactIdsResultGetter)
		{

			_agentsWithMatchingRentersGetter = agentsWithMatchingRentersGetter;
			_accountDAL = accountDAL;
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
		}

		public async Task<IEnumerable<AgentMatchingRenters>> GetAsync(int idContact)
		{
			var agentMatchingRentersResult = new List<AgentMatchingRenters>();
			var results = (await _contactsByContactIdsResultGetter.GetAsync(new List<int> {idContact},
				new List<Expression<Func<ContactESInfo, object>>>
				{
					contact => contact.Id,
					contact => contact.IdAccountGroup,
					contact => contact.IdAccount,
					contact => contact.IdAgent,
                    contact => contact.Account,
                    contact => contact.Preference.Landlord
				})).ToList();

			if (!results.Any())
			{
				return agentMatchingRentersResult;
			}

			var contactES = results.FirstOrDefault();
			var landlordESInfo = contactES?.Preference?.Landlord ?? new LandlordESInfo();

			if(!landlordESInfo.ListingPreferences.Any())
			{
                return agentMatchingRentersResult;
            }

			var newRentersResult = await _agentsWithMatchingRentersGetter.GetAsync(contactES?.Account,
				contactES?.IdAgent, DateTime.Now.AddHours(-24), landlordESInfo);

			var allRentersResult = await _agentsWithMatchingRentersGetter.GetAsync(contactES?.Account,
				contactES?.IdAgent, null, landlordESInfo);
			var ids = allRentersResult.Keys.ToList();
			var agentInfos = (await _accountDAL.GetApplicationUsersByIdAgentsAsync(ids)).ToList();

			foreach (var kvp in allRentersResult)
			{
				var idAgent = kvp.Key;
				var agent = agentInfos.FirstOrDefault(rec => rec.IdAgent == idAgent);
				if (agent == null)
				{
					continue;
				}

				var numberOfNewRenters = newRentersResult.FirstOrDefault(r => r.Key == idAgent).Value ?? 0;

				agentMatchingRentersResult.Add(new AgentMatchingRenters
				{
					IdAppUser = agent.IdAppUser,
					AgentName = agent.AgentName.Trim(),
					NumberOfNewRenters = numberOfNewRenters,
					NumberOfRenters = kvp.Value ?? 0
				});
			}

			return agentMatchingRentersResult;
		}
	}
}

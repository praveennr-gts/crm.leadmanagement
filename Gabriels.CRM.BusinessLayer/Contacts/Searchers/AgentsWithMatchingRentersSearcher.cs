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
	public class AgentsWithMatchingRentersSearcher : BaseBL, IAgentsWithMatchingRentersSearcher
	{

		private readonly IMatchingRentersFromOtherAgentsResultsGetter _matchingRentersFromOtherAgentsResultsGetter;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsByContactIdsResultGetter _contactsByContactIdsResultGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;

		public AgentsWithMatchingRentersSearcher(IMatchingRentersFromOtherAgentsResultsGetter matchingRentersFromOtherAgentsResultsGetter,
			IAccountDAL accountDAL,
			IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter)
		{

			_matchingRentersFromOtherAgentsResultsGetter = matchingRentersFromOtherAgentsResultsGetter;
			_accountDAL = accountDAL;
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
		}
		public async Task<IEnumerable<AgentMatchingRenters>> GetAsync(int idContact)
		{

			List<AgentMatchingRenters> agentMatchingRentersResult = new List<AgentMatchingRenters>();

			var results = await _contactsByContactIdsResultGetter.GetAsync(new List<int> { idContact }, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.IdAccountGroup, contact => contact.IdAccount, contact => contact.IdAgent, contact => contact.Preference.Landlord });
			

			if (!results.ToList().Any())
			{
				return agentMatchingRentersResult;
			}

			var contactES = results.FirstOrDefault();

			LandlordESInfo landlordESInfo = contactES?.Preference?.Landlord ?? new LandlordESInfo();

			var allrentersresult = await _matchingRentersFromOtherAgentsResultsGetter.GetAsync(contactES.IdAccountGroup, contactES.IdAccount, contactES.IdAgent, null, landlordESInfo);

			var newrentersresult = await _matchingRentersFromOtherAgentsResultsGetter.GetAsync(contactES.IdAccountGroup, contactES.IdAccount, contactES.IdAgent, DateTime.Now.AddHours(-24), landlordESInfo);

			var ids = allrentersresult.Keys.ToList().Select(a => a.Split('/').Last()).ToList();
			var appUserLookup = await _accountDAL.GetApplicationUsersByIdAgentsAsync(ids);
						
			
			
			foreach (KeyValuePair<string, long?> kvp in allrentersresult)
			{
				var idagent = kvp.Key.Split('/').Last();

				var agent = appUserLookup.FirstOrDefault(rec => rec.IdRecord == idagent) ?? null;
				
				if (agent == null) continue; 

				long numberOfNewRenters = newrentersresult.FirstOrDefault(r => r.Key == idagent).Value ?? 0;

				agentMatchingRentersResult.Add(new AgentMatchingRenters { IdAppUser = agent.IdAppUser, 
														AgentName = String.Format("{0} {1}", agent.FirstName, agent.LastName), 
														NumberOfNewRenters = numberOfNewRenters, 
														NumberOfRenters = kvp.Value.HasValue ? kvp.Value.Value: 0 
													});
			}

			return agentMatchingRentersResult;			

		}
	}
}

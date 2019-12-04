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
	public class AgentsWithMatchingResidentialBuyersSearcher : BaseBL, IAgentsWithMatchingResidentialBuyersSearcher
	{

		private readonly IAccountDAL _accountDAL;
		private readonly IContactsByContactIdsResultGetter _contactsByContactIdsResultGetter;
		private readonly IAgentsWithMatchingResidentialBuyersGetter _agentsWithMatchingResidentialBuyersGetter;
		private readonly IMatchingResidentialBuyerIdsGetter _matchingResidentialBuyerIdsGetter; 

		public AgentsWithMatchingResidentialBuyersSearcher(IAgentsWithMatchingResidentialBuyersGetter agentsWithMatchingResidentialBuyersGetter,
			IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IMatchingResidentialBuyerIdsGetter matchingResidentialBuyerIdsGetter,
			IAccountDAL accountDAL)
		{

			_agentsWithMatchingResidentialBuyersGetter = agentsWithMatchingResidentialBuyersGetter;
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;
			_accountDAL = accountDAL;
		}

		public async Task<IEnumerable<AgentMatchingResidentialBuyers>> GetAsync(int idContact)
		{

			var results = await _contactsByContactIdsResultGetter.GetAsync(new List<int> { idContact }, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.Preference.Seller });

			if (!results.ToList().Any())
			{
				return new List<AgentMatchingResidentialBuyers>();
			}

			var contactES = results.FirstOrDefault();

			SellerESInfo sellerESInfo = contactES?.Preference?.Seller ?? new SellerESInfo();

			var matchingBuyersIds = await _matchingResidentialBuyerIdsGetter.GetMatchingResidentialBuyersIdsFromOtherAgentsAsync(idContact, sellerESInfo.Country, sellerESInfo.State, sellerESInfo.City, sellerESInfo.Zip);

			if (!matchingBuyersIds.ToList().Any())
			{
				return new List<AgentMatchingResidentialBuyers>();
			}

			List<AgentMatchingResidentialBuyers> agentMatchingResidentialBuyersResult = new List<AgentMatchingResidentialBuyers>();

			var allLeadsresult = await _agentsWithMatchingResidentialBuyersGetter.GetAsync(matchingBuyersIds, null, sellerESInfo);

			var newLeadsresult = await _agentsWithMatchingResidentialBuyersGetter.GetAsync(matchingBuyersIds, DateTime.Now.AddHours(-24), sellerESInfo);

			var ids = allLeadsresult.Keys.ToList();

			var appUserLookup = await _accountDAL.GetApplicationUsersByIdAgentsAsync(ids);

			foreach (KeyValuePair<string, int> kvp in allLeadsresult)
			{
				var idagent = kvp.Key.Split('/').Last();

				var agent = appUserLookup.FirstOrDefault(rec => string.Equals(rec.IdRecord, idagent, StringComparison.CurrentCultureIgnoreCase)) ?? null;

				if (agent == null) continue;

				int numberOfNewLeads = newLeadsresult.FirstOrDefault(r => string.Equals(r.Key, idagent, StringComparison.CurrentCultureIgnoreCase)).Value;

				agentMatchingResidentialBuyersResult.Add(new AgentMatchingResidentialBuyers
				{
					IdAppUser = agent.IdAppUser,
					AgentName = String.Format("{0} {1}", agent.FirstName, agent.LastName),
					NumberOfNewLeads = numberOfNewLeads,
					NumberOfLeads = kvp.Value
				});
			}

			return agentMatchingResidentialBuyersResult;

		}
	}
}


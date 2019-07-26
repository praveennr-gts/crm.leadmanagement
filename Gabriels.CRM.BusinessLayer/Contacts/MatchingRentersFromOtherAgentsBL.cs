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
	public class MatchingRentersFromOtherAgentsBL : BaseBL, IMatchingRentersFromOtherAgentsBL
	{

		private readonly IMatchingRentersFromOtherAgentsResultsGetter _matchingRentersFromOtherAgentsResultsGetter;
		private readonly IAccountBL _accountBL;
		private readonly IContactDetailsByIdContactResultGetter _contactDetailsByIdContactGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;

		public MatchingRentersFromOtherAgentsBL(IMatchingRentersFromOtherAgentsResultsGetter matchingRentersFromOtherAgentsResultsGetter,
			IAccountBL accountBL,
			IContactDetailsByIdContactResultGetter contactDetailsByIdContactGetter,
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter)
		{

			_matchingRentersFromOtherAgentsResultsGetter = matchingRentersFromOtherAgentsResultsGetter;
			_accountBL = accountBL;
			_contactDetailsByIdContactGetter = contactDetailsByIdContactGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
		}
		public async Task<IEnumerable<AgentMatchingRenters>> GetMatchingRentersResultsFromOtherAgentsAsync(int idContact)
		{
			
			var contactES = await _contactDetailsByIdContactGetter.GetAsync(idContact, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.IdAccountGroup, contact => contact.IdAccount, contact => contact.IdAgent, contact => contact.Preference.Landlord });

			LandlordESInfo landlordESInfo = contactES?.Preference?.Landlord ?? new LandlordESInfo();

			var allrentersresult = await _matchingRentersFromOtherAgentsResultsGetter.GetAsync(contactES.IdAccountGroup, contactES.IdAccount, contactES.IdAgent, null, landlordESInfo);

			var newrentersresult = await _matchingRentersFromOtherAgentsResultsGetter.GetAsync(contactES.IdAccountGroup, contactES.IdAccount, contactES.IdAgent, DateTime.Now.AddHours(-24), landlordESInfo);

			var appUserLookup = await _accountBL.GetApplicationUsersByIdAgentsAsync(allrentersresult.Keys.ToList());
						
			List<AgentMatchingRenters> result = new List<AgentMatchingRenters>();
			
			foreach (KeyValuePair<string, long?> kvp in allrentersresult)
			{
				var agent = appUserLookup.FirstOrDefault(rec => rec.IdAgent == kvp.Key) ?? null;
				
				if (agent == null) continue; 

				long numberOfNewRenters = newrentersresult.FirstOrDefault(r => r.Key == kvp.Key).Value ?? 0;
				
				result.Add(new AgentMatchingRenters { IdAppUser = agent.IdAppUser, 
														AgentName = String.Format("{0} {1}", agent.FirstName, agent.LastName), 
														NumberOfNewRenters = numberOfNewRenters, 
														NumberOfRenters = kvp.Value.HasValue ? kvp.Value.Value: 0 
													});
			}

			return result;

			

		}
	}
}

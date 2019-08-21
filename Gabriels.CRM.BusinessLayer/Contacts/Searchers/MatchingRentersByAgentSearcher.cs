using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public class MatchingRentersByAgentSearcher : BaseBL, IMatchingRentersByAgentSearcher
	{

		private readonly IMatchingRentersByAgentResultsGetter _matchingRentersByAgentResultsGetter;		
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;

		public MatchingRentersByAgentSearcher(IMatchingRentersByAgentResultsGetter matchingRentersByAgentResultsGetter,	
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter)
		{
			_matchingRentersByAgentResultsGetter = matchingRentersByAgentResultsGetter;			
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
		}
		public async Task<IEnumerable<Contact>> GetAsync(int idAccountGroup, int idAccount, string idAgent, LandlordESInfo landlordESInfo)
		{
			var contacts = await _matchingRentersByAgentResultsGetter.GetAsync(idAccountGroup, idAccount, idAgent, landlordESInfo);

			var contactInfoCollection = await Task.WhenAll(contacts.ToList().ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));

			var result = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection);

			return result;
		}

	}
}


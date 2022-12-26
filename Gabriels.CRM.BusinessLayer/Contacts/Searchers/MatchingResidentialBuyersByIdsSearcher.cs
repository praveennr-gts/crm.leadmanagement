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
	public class MatchingResidentialBuyersByIdsSearcher : BaseBL, IMatchingResidentialBuyersByIdsSearcher
	{
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;
		private readonly IMatchingResidentialBuyersResultsGetter _matchingResidentialBuyersResultsGetter;		

		public MatchingResidentialBuyersByIdsSearcher(
			IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter,			
			IMatchingResidentialBuyersResultsGetter matchingResidentialBuyersResultsGetter)
		{
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
			_matchingResidentialBuyersResultsGetter = matchingResidentialBuyersResultsGetter;
		}

		public async Task<IEnumerable<Contact>> GetAsync(IEnumerable<int> idContacts, SellerESInfo sellerESInfo, string[] propertyTypes = null)
		{
			var contacts = await _matchingResidentialBuyersResultsGetter.GetAsync(idContacts, sellerESInfo, propertyTypes);

			var contactInfoCollection = await Task.WhenAll(contacts.ToList()
				.ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));

			var result = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection);

			return result;
		}

	}
}

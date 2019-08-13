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

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public class MatchingResidentialBuyersSearcher : BaseBL, IMatchingResidentialBuyersSearcher
	{
		private readonly IMatchingResidentialBuyersByIdsSearcher _matchingResidentialBuyersByIdsSearcher;
		private readonly IContactsByContactIdsResultGetter _contactsByContactIdsResultGetter;
		private readonly IMatchingResidentialBuyerIdsGetter _matchingResidentialBuyerIdsGetter;		

		public MatchingResidentialBuyersSearcher(IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IMatchingResidentialBuyerIdsGetter matchingResidentialBuyerIdsGetter,			
			IMatchingResidentialBuyersByIdsSearcher matchingResidentialBuyersByIdsSearcher)
		{

			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;			
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;			
			_matchingResidentialBuyersByIdsSearcher = matchingResidentialBuyersByIdsSearcher;
		}
		public async Task<IEnumerable<Contact>> GetAsync(int idAppUser, int idContact)
		{

			var results = await _contactsByContactIdsResultGetter.GetAsync(new List<int> { idContact }, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.Preference.Seller });

			if (!results.ToList().Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();

			SellerESInfo sellerESInfo = contactES?.Preference?.Seller ?? new SellerESInfo();

			var matchingBuyersIds = await _matchingResidentialBuyerIdsGetter.GetMatchingResidentialBuyerIdsByAgentAsync(idAppUser, idContact, sellerESInfo.Country, sellerESInfo.State, sellerESInfo.City, sellerESInfo.Zip);

			if( !matchingBuyersIds.ToList().Any() )
			{
				return new List<Contact>();
			}
			
			return await _matchingResidentialBuyersByIdsSearcher.GetAsync(matchingBuyersIds, sellerESInfo);

		}

		public async Task<IEnumerable<Contact>> GetAsync(int idContact)
		{

			var results = await _contactsByContactIdsResultGetter.GetAsync(new List<int> { idContact }, new List<Expression<Func<ContactESInfo, object>>> { contact => contact.Id, contact => contact.Preference.Seller });

			if (!results.ToList().Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();

			SellerESInfo sellerESInfo = contactES?.Preference?.Seller ?? new SellerESInfo();

			var matchingBuyersIdsWithRank = await _matchingResidentialBuyerIdsGetter.GetOwnMatchingResidentialBuyerIdsWithRankAsync(idContact, sellerESInfo.Country, sellerESInfo.State, sellerESInfo.City, sellerESInfo.Zip);

			if (!matchingBuyersIdsWithRank.ToList().Any())
			{
				return new List<Contact>();
			}

			var matchingBuyersIds = matchingBuyersIdsWithRank.Select(c => c.IdContact).ToList();		
			

			var result = await _matchingResidentialBuyersByIdsSearcher.GetAsync(matchingBuyersIds, sellerESInfo);

			result.ToList().ForEach(contact => contact.Preference.Rank = matchingBuyersIdsWithRank.FirstOrDefault().Rank);
			
			return result;

		}
	}
}


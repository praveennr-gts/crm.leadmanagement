using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Authorization;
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
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IListingsBL _listingsBL;
		private readonly IRankByContactIdsGetter _rankByContactIdsGetter;

		public MatchingResidentialBuyersSearcher(IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IMatchingResidentialBuyerIdsGetter matchingResidentialBuyerIdsGetter,			
			IMatchingResidentialBuyersByIdsSearcher matchingResidentialBuyersByIdsSearcher)
		{

			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;			
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;			
			_matchingResidentialBuyersByIdsSearcher = matchingResidentialBuyersByIdsSearcher;
		}

		public MatchingResidentialBuyersSearcher(IMatchingResidentialBuyerIdsGetter matchingResidentialBuyerIdsGetter,
			IMatchingResidentialBuyersByIdsSearcher matchingResidentialBuyersByIdsSearcher,
			IApplicationUserProvider applicationUserProvider,
			IListingsBL listingsBL,
			IRankByContactIdsGetter rankByContactIdsGetter)
		{
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;
			_matchingResidentialBuyersByIdsSearcher = matchingResidentialBuyersByIdsSearcher;
			_applicationUserProvider = applicationUserProvider;
			_listingsBL = listingsBL;
			_rankByContactIdsGetter = rankByContactIdsGetter;
		}

		public MatchingResidentialBuyersSearcher(IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IMatchingResidentialBuyerIdsGetter matchingResidentialBuyerIdsGetter,
			IMatchingResidentialBuyersByIdsSearcher matchingResidentialBuyersByIdsSearcher,
			IApplicationUserProvider applicationUserProvider,
			IListingsBL listingsBL,
			IRankByContactIdsGetter rankByContactIdsGetter)
		{

			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;
			_matchingResidentialBuyersByIdsSearcher = matchingResidentialBuyersByIdsSearcher;
			_applicationUserProvider = applicationUserProvider;
			_listingsBL = listingsBL;
			_rankByContactIdsGetter = rankByContactIdsGetter;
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

		public async Task<IEnumerable<Contact>> GetAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var fields = new[] { "addresses.countryISO3", "addresses.city", "addresses.stateAbbreviation", "addresses.zip", "addresses.street", "price", "features.bedrooms", "features.baths" };

			var listingESList = await _listingsBL.GetRecordsByIdsAsync(null, new string[] { idListing }, fields, Common.Enums.ElasticSearchType.Listings);

			if (listingESList== null || !listingESList.Item1.ToList().Any())
			{
				return new List<Contact>();
			}

			var listing = listingESList.Item1.ToList().First();	

			var matchingBuyersIdsWithMatchType = await _matchingResidentialBuyerIdsGetter.GetListingOwnMatchingResidentialBuyersIdsAndMatchTypeAsync(user.CurrentContext.IdAppUserContext, listing.NameCountryISO3, listing.AddrStateAbbr, listing.AddrCity, listing.AddrZip, listing.Address);
			
			if (!matchingBuyersIdsWithMatchType.ToList().Any())
			{
				return new List<Contact>();
			}
			
			var sellerESInfo = new SellerESInfo();
	
			sellerESInfo.IdListing = idListing;

			sellerESInfo.Address1 = listing.Address;

			sellerESInfo.City = listing.AddrCity;

			sellerESInfo.State = listing.AddrStateAbbr;

			sellerESInfo.Country = listing.AddrCountry;

			sellerESInfo.Zip = listing.AddrZip;

			DecimalIntervalESInfo priceInterval = new DecimalIntervalESInfo();

			priceInterval.Min = null;

			priceInterval.Max = null;

			decimal max;

			if (decimal.TryParse(listing.Price, out max))
			{
				priceInterval.Max = max;
			}

			sellerESInfo.Price = priceInterval;
			
			short beds;

			if (short.TryParse(listing.Bedroom, out beds))
			{
				sellerESInfo.Bedrooms = beds;
			}

			short baths;

			if(short.TryParse(listing.BathsFull, out baths))
			{
				sellerESInfo.Bathrooms = baths;
			}

			var matchingBuyersIds = matchingBuyersIdsWithMatchType.Select(contactWithMatchType => contactWithMatchType.IdContact).ToList();
			
			var result = await _matchingResidentialBuyersByIdsSearcher.GetAsync(matchingBuyersIds, sellerESInfo);
			
			if (!result.ToList().Any())
			{
				return new List<Contact>();
			}

			var ids = result.Select(contact => contact.IdContact).ToList();
			var filteredMatchingBuyersIdsWithRankInfo = await _rankByContactIdsGetter.GetAsync(ids.ConvertAll(item => new DataAccessLayer.Entities.Common.IntValueInfo { Value = item }));

			filteredMatchingBuyersIdsWithRankInfo.ToList().ForEach(
				contactRankInfo =>
				contactRankInfo.MatchType = matchingBuyersIdsWithMatchType
					.ToList()
					.FirstOrDefault(contactWithMatchType => contactRankInfo.IdContact == contactWithMatchType.IdContact)
					.MatchType
			);

			var matchingBuyersIdsOrdered = filteredMatchingBuyersIdsWithRankInfo
				.ToList()
				.OrderBy(buyer => buyer.Rank)
				.ThenByDescending(buyer => buyer.MatchType)
				.Select(buyer => buyer.IdContact)
				.ToList();

			result
				.ToList()
				.ForEach(contact => contact.Preference.Rank = filteredMatchingBuyersIdsWithRankInfo.Where(c => c.IdContact == contact.IdContact).FirstOrDefault().Rank);
			
				return result
					.ToList()
					.OrderBy(contact => matchingBuyersIdsOrdered.IndexOf(contact.IdContact));

		}
	}
}


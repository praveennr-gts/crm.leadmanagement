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

		public async Task<IEnumerable<Contact>> GetAsync(int idAppUserContext, int idContact)
		{
			var results = (await _contactsByContactIdsResultGetter.GetAsync(new List<int> {idContact},
				new List<Expression<Func<ContactESInfo, object>>>
					{contact => contact.Id, contact => contact.Preference.Sellers})).ToList();

			if (!results.Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();
			var sellerESInfo = contactES?.Preference?.Sellers?.FirstOrDefault() ?? new SellerESInfo();

			var matchingBuyersIds = (await _matchingResidentialBuyerIdsGetter
				.GetMatchingResidentialBuyerIdsByAgentAsync(idAppUserContext, idContact, sellerESInfo.Country,
					sellerESInfo.State, sellerESInfo.City)).ToList();

			if (!matchingBuyersIds.Any())
			{
				return new List<Contact>();
			}

			return await _matchingResidentialBuyersByIdsSearcher.GetAsync(matchingBuyersIds, sellerESInfo);
		}

		public async Task<IEnumerable<Contact>> GetAsync(int idContact)
		{
			var results = (await _contactsByContactIdsResultGetter.GetAsync(new List<int> {idContact},
				new List<Expression<Func<ContactESInfo, object>>>
					{contact => contact.Id, contact => contact.Preference.Sellers})).ToList();

			if (!results.Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();
			var sellerESInfo = contactES?.Preference?.Sellers?.FirstOrDefault() ?? new SellerESInfo();

			var idAppUserContext = _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext;
			var matchingBuyersIdsWithRank = (await _matchingResidentialBuyerIdsGetter
				.GetOwnMatchingResidentialBuyerIdsWithRankAsync(idContact, sellerESInfo.Country, sellerESInfo.State,
					sellerESInfo.City, idAppUserContext)).ToList();

			if (!matchingBuyersIdsWithRank.Any())
			{
				return new List<Contact>();
			}

			var matchingBuyersIds = matchingBuyersIdsWithRank.Select(c => c.IdContact).ToList();			
			var result = (await _matchingResidentialBuyersByIdsSearcher.GetAsync(matchingBuyersIds, sellerESInfo)).ToList();

			result.ForEach(contact => contact.Preference.Rank = matchingBuyersIdsWithRank?.FirstOrDefault()?.Rank);
			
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

			var matchingBuyers = await _matchingResidentialBuyerIdsGetter
				.GetListingOwnMatchingResidentialBuyersIdsAsync(user.CurrentContext.IdAppUserContext,
					listing.NameCountryISO3, listing.AddrStateAbbr, listing.AddrCity);
			
			if (!matchingBuyers.ToList().Any())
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

			if (listing.PriceUnformatted > 0)
			{
				priceInterval.Min = priceInterval.Max = Convert.ToDecimal(listing.PriceUnformatted);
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

			var matchingBuyersIds = matchingBuyers.Select(contact => contact.IdContact).ToList();
			
			var result = await _matchingResidentialBuyersByIdsSearcher.GetAsync(matchingBuyersIds, sellerESInfo);
			
			if (!result.ToList().Any())
			{
				return new List<Contact>();
			}

			var ids = result.Select(contact => contact.IdContact).ToList();
			var filteredMatchingBuyersIdsWithRankInfo = await _rankByContactIdsGetter.GetAsync(ids.ConvertAll(item => new DataAccessLayer.Entities.Common.IntValueInfo { Value = item }));

			
			var matchingBuyersIdsOrdered = filteredMatchingBuyersIdsWithRankInfo
				.ToList()
				.OrderBy(buyer => buyer.Rank)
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


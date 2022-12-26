using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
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
		private readonly IConfigurationBL _configurationBL;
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
			IListingsBL listingsBL, IConfigurationBL configurationBL,
			IRankByContactIdsGetter rankByContactIdsGetter)
		{
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;
			_matchingResidentialBuyersByIdsSearcher = matchingResidentialBuyersByIdsSearcher;
			_applicationUserProvider = applicationUserProvider;
			_listingsBL = listingsBL;
			_configurationBL = configurationBL;
			_rankByContactIdsGetter = rankByContactIdsGetter;
		}

		public MatchingResidentialBuyersSearcher(IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IMatchingResidentialBuyerIdsGetter matchingResidentialBuyerIdsGetter,
			IMatchingResidentialBuyersByIdsSearcher matchingResidentialBuyersByIdsSearcher,
			IApplicationUserProvider applicationUserProvider,
			IListingsBL listingsBL, IConfigurationBL configurationBL,
			IRankByContactIdsGetter rankByContactIdsGetter)
		{
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;
			_matchingResidentialBuyersByIdsSearcher = matchingResidentialBuyersByIdsSearcher;
			_applicationUserProvider = applicationUserProvider;
			_listingsBL = listingsBL;
			_configurationBL = configurationBL;
			_rankByContactIdsGetter = rankByContactIdsGetter;
		}

		public async Task<IEnumerable<Contact>> GetAsync(int idAppUserContext, int idContact)
		{
			var results = (await _contactsByContactIdsResultGetter.GetAsync(new List<int> {idContact},
				new List<Expression<Func<ContactESInfo, object>>>
					{contact => contact.Id, contact => contact.Preference.Seller})).ToList();

			if (!results.Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();
			var sellerESInfo = contactES?.Preference?.Seller ?? new SellerESInfo();

			var matchingBuyersIds = new List<int>();
			foreach (var listingPreference in sellerESInfo.ListingPreferences)
			{
				var currentMatchingBuyersIds = (await _matchingResidentialBuyerIdsGetter
					.GetMatchingResidentialBuyerIdsByAgentAsync(idAppUserContext, idContact, listingPreference.Country,
						listingPreference.State, listingPreference.City)).ToList();
				if (currentMatchingBuyersIds.Any())
				{
					matchingBuyersIds.AddRange(currentMatchingBuyersIds);
				}
			}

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
					{contact => contact.Id, contact => contact.Preference.Seller})).ToList();

			if (!results.Any())
			{
				return new List<Contact>();
			}

			var contactES = results.FirstOrDefault();
			var sellerESInfo = contactES?.Preference?.Seller ?? new SellerESInfo();

			var idAppUserContext = _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext;

			var matchingBuyersIdsWithRank = new List<ContactPreferenceInfo>();
			foreach (var listingPreference in sellerESInfo.ListingPreferences)
			{
				var currentMatchingBuyersIds = (await _matchingResidentialBuyerIdsGetter
					.GetOwnMatchingResidentialBuyerIdsWithRankAsync(idContact, listingPreference.Country,
						listingPreference.State, listingPreference.City, idAppUserContext)).ToList();
				if (currentMatchingBuyersIds.Any())
				{
					matchingBuyersIdsWithRank.AddRange(currentMatchingBuyersIds);
				}
			}

			if (!matchingBuyersIdsWithRank.Any())
			{
				return new List<Contact>();
			}

			var matchingBuyersIds = matchingBuyersIdsWithRank.Select(c => c.IdContact).ToList();
			var result = (await _matchingResidentialBuyersByIdsSearcher.GetAsync(matchingBuyersIds, sellerESInfo))
				.ToList();

			result.ForEach(contact => contact.Preference.Rank = matchingBuyersIdsWithRank.FirstOrDefault()?.Rank);

			return result;
		}

		public async Task<IEnumerable<Contact>> GetAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var fields = new[]
			{
				"addresses.countryISO3", "addresses.city", "addresses.stateAbbreviation", "addresses.zip",
				"addresses.street", "price", "features.bedrooms", "features.baths", "features.propertyType"
			};

			var listingESList = await _listingsBL.GetESRecordsByIdsAsync(null, new[] {idListing}, fields);
			if (listingESList == null || !listingESList.Item1.ToList().Any())
			{
				return new List<Contact>();
			}

			var listing = listingESList.Item1.ToList().First();

			var matchingBuyers = (await _matchingResidentialBuyerIdsGetter
				.GetListingOwnMatchingResidentialBuyersIdsAsync(user.CurrentContext.IdAppUserContext,
					listing.NameCountryISO3, listing.AddrStateAbbr, listing.AddrCity)).ToList();

			if (!matchingBuyers.Any())
			{
				return new List<Contact>();
			}

			#region generate SellersESInfo object

			var priceInterval = new DecimalIntervalESInfo {Min = null, Max = null};
			if (listing.PriceUnformatted > 0)
			{
				priceInterval.Min = priceInterval.Max = Convert.ToDecimal(listing.PriceUnformatted);
			}

			int? bedrooms = null;
			short beds;
			if (short.TryParse(listing.Bedroom, out beds))
			{
				bedrooms = beds;
			}

			int? bathrooms = null;
			short baths;
			if (short.TryParse(listing.BathsFull, out baths))
			{
				bathrooms = baths;
			}

			string[] propertyTypes = null;
			if (!string.IsNullOrEmpty(listing.DecodePropertyType))
			{
				var pt = await _configurationBL.GetPropertyTypesAsync(listing.DecodePropertyType);
				if (pt.Any())
				{
					propertyTypes = pt.Select(i => i.Key).ToArray();
				}
			}

			var sellerESInfo = new SellerESInfo(idListing, listing.Address, listing.AddrCity, listing.AddrStateAbbr,
				listing.AddrCountry, listing.AddrZip, bedrooms, bathrooms, priceInterval);

			#endregion generate SellersESInfo object

			var matchingBuyersIds = matchingBuyers.Select(contact => contact.IdContact).ToList();

			var result = (await _matchingResidentialBuyersByIdsSearcher.GetAsync(matchingBuyersIds, sellerESInfo, propertyTypes))
				.ToList();

			if (!result.Any())
			{
				return new List<Contact>();
			}

			var ids = result.Select(contact => contact.IdContact).ToList();
			var filteredMatchingBuyersIdsWithRankInfo = (await _rankByContactIdsGetter.GetAsync(
				ids.ConvertAll(item => new DataAccessLayer.Entities.Common.IntValueInfo {Value = item}))).ToList();

			var matchingBuyersIdsOrdered = filteredMatchingBuyersIdsWithRankInfo
				.OrderBy(buyer => buyer.Rank).Select(buyer => buyer.IdContact).ToList();

			result.ToList().ForEach(contact => contact.Preference.Rank = filteredMatchingBuyersIdsWithRankInfo
				.FirstOrDefault(c => c.IdContact == contact.IdContact)?.Rank);

			return result.ToList().OrderBy(contact => matchingBuyersIdsOrdered.IndexOf(contact.IdContact));
		}
	}
}
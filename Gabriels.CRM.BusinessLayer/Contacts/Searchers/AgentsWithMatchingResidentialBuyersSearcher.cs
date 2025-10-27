using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.Common.Authorization;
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
		private readonly IListingsBL _listingsBL;
		private readonly IApplicationUserProvider _applicationUserProvider;


		public AgentsWithMatchingResidentialBuyersSearcher(
			IAgentsWithMatchingResidentialBuyersGetter agentsWithMatchingResidentialBuyersGetter,
			IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IMatchingResidentialBuyerIdsGetter matchingResidentialBuyerIdsGetter,
			IAccountDAL accountDAL)
		{

			_agentsWithMatchingResidentialBuyersGetter = agentsWithMatchingResidentialBuyersGetter;
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;
			_accountDAL = accountDAL;
		}

		public AgentsWithMatchingResidentialBuyersSearcher(
			IAgentsWithMatchingResidentialBuyersGetter agentsWithMatchingResidentialBuyersGetter,
			IContactsByContactIdsResultGetter contactsByContactIdsResultGetter,
			IMatchingResidentialBuyerIdsGetter matchingResidentialBuyerIdsGetter,
			IAccountDAL accountDAL, IListingsBL listingsBL, IApplicationUserProvider applicationUserProvider)
		{

			_agentsWithMatchingResidentialBuyersGetter = agentsWithMatchingResidentialBuyersGetter;
			_contactsByContactIdsResultGetter = contactsByContactIdsResultGetter;
			_matchingResidentialBuyerIdsGetter = matchingResidentialBuyerIdsGetter;
			_accountDAL = accountDAL;
			_listingsBL = listingsBL;
			_applicationUserProvider = applicationUserProvider;

		}

		public async Task<IEnumerable<AgentMatchingResidentialBuyers>> GetAsync(int idContact)
		{
			var results = (await _contactsByContactIdsResultGetter.GetAsync(new List<int> {idContact},
				new List<Expression<Func<ContactESInfo, object>>>
					{contact => contact.Id, contact => contact.Preference.Seller})).ToList();

			if (!results.Any())
			{
				return new List<AgentMatchingResidentialBuyers>();
			}

			var contactES = results.FirstOrDefault();
			var sellerESInfo = contactES?.Preference?.Seller ?? new SellerESInfo();
            if (!sellerESInfo.ListingPreferences.Any())
            {
                return new List<AgentMatchingResidentialBuyers>();
            }
            var matchingBuyersIds = new List<int>();
			foreach (var listingPreference in sellerESInfo.ListingPreferences)
			{
				var currentMatchingBuyersIds = (await _matchingResidentialBuyerIdsGetter
					.GetMatchingResidentialBuyersIdsFromOtherAgentsAsync(idContact, listingPreference.Country,
						listingPreference.State, listingPreference.City)).ToList();
				if (currentMatchingBuyersIds.Any())
				{
					matchingBuyersIds.AddRange(currentMatchingBuyersIds);
				}
			}

			if (!matchingBuyersIds.Any())
			{
				return new List<AgentMatchingResidentialBuyers>();
			}

			var agentMatchingResidentialBuyersResult = new List<AgentMatchingResidentialBuyers>();
			var allLeadsResult = await _agentsWithMatchingResidentialBuyersGetter.GetAsync(matchingBuyersIds,
				null, sellerESInfo);
			var newLeadsResult = await _agentsWithMatchingResidentialBuyersGetter.GetAsync(matchingBuyersIds,
				DateTime.Now.AddHours(-24), sellerESInfo);
			var ids = allLeadsResult.Keys.ToList();
			var agentInfos = (await _accountDAL.GetApplicationUsersByIdAgentsAsync(ids)).ToList();

			foreach (var kvp in allLeadsResult)
			{
				var idAgent = kvp.Key;
				var agent = agentInfos.FirstOrDefault(
					rec => string.Equals(rec.IdAgent, idAgent, StringComparison.CurrentCultureIgnoreCase));
				if (agent == null)
				{
					continue;
				}

				var numberOfNewLeads = newLeadsResult.FirstOrDefault(
					r => string.Equals(r.Key, idAgent, StringComparison.CurrentCultureIgnoreCase)).Value;

				agentMatchingResidentialBuyersResult.Add(new AgentMatchingResidentialBuyers
				{
					IdAppUser = agent.IdAppUser,
					AgentName = agent.AgentName.Trim(),
					NumberOfNewLeads = numberOfNewLeads,
					NumberOfLeads = kvp.Value
				});
			}

			return agentMatchingResidentialBuyersResult;
		}

		public async Task<IEnumerable<AgentMatchingResidentialBuyers>> GetAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var fields = new[]
			{
				"account", "agents.id", "addresses.countryISO3", "addresses.city", "addresses.stateAbbreviation",
				"addresses.zip", "price", "features.bedrooms", "features.baths"
			};

			var listingESList = await _listingsBL.GetESRecordsByIdsAsync(null, new[] {idListing}, fields);
			if (listingESList == null || !listingESList.Item1.ToList().Any())
			{
				return new List<AgentMatchingResidentialBuyers>();
			}

			var listing = listingESList.Item1.ToList().First();
			var listingIdAgents = (!string.IsNullOrEmpty(listing.IdAgents)
				? listing.IdAgents.Split('^')
				: new string[] { }).ToList();

			var matchingBuyersIds = (await _matchingResidentialBuyerIdsGetter
				.GetListingMatchingResidentialBuyersIdsFromOtherAgents(
					user.CurrentContext.IdAppUserContext,
					listingIdAgents.ConvertAll(item => new DataAccessLayer.Entities.Common.StringValueInfo
						{Value = item}),
					listing.NameCountryISO3, listing.AddrStateAbbr,
					listing.AddrCity)).ToList();

			if (!matchingBuyersIds.Any())
			{
				return new List<AgentMatchingResidentialBuyers>();
			}

			#region generate SellersESInfo object

			var priceInterval = new DecimalIntervalESInfo
			{
				Min = null, Max = null
			};
			decimal max;
			if (decimal.TryParse(listing.Price, out max))
			{
				priceInterval.Max = max;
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

			var sellerESInfo = new SellerESInfo(idListing, listing.Address, listing.AddrCity, listing.AddrStateAbbr,
				listing.AddrCountry, listing.AddrZip, bedrooms, bathrooms, priceInterval);

			#endregion generate SellersESInfo object

			var agentMatchingResidentialBuyersResult = new List<AgentMatchingResidentialBuyers>();
			var allLeadsResult = await _agentsWithMatchingResidentialBuyersGetter.GetAsync(matchingBuyersIds,
				null, sellerESInfo);
			var newLeadsResult = await _agentsWithMatchingResidentialBuyersGetter.GetAsync(matchingBuyersIds,
				DateTime.Now.AddHours(-24), sellerESInfo);
			var ids = allLeadsResult.Keys.ToList();
			var agentInfos = (await _accountDAL.GetApplicationUsersByIdAgentsAsync(ids)).ToList();

			foreach (var kvp in allLeadsResult)
			{
				// I wonder if we should use only kvp.Key (we used to aggregate by account that included idAgent as a last part, but not anymore..)
				var idAgent = kvp.Key;
				var agent = agentInfos.FirstOrDefault(
					rec => string.Equals(rec.IdAgent, idAgent, StringComparison.CurrentCultureIgnoreCase));
				if (agent == null)
				{
					continue;
				}

				var numberOfNewLeads = newLeadsResult.FirstOrDefault(
					r => string.Equals(r.Key, idAgent, StringComparison.CurrentCultureIgnoreCase)).Value;

				agentMatchingResidentialBuyersResult.Add(new AgentMatchingResidentialBuyers
				{
					IdAppUser = agent.IdAppUser,
					AgentName = agent.AgentName.Trim(),
					NumberOfNewLeads = numberOfNewLeads,
					NumberOfLeads = kvp.Value
				});
			}

			return agentMatchingResidentialBuyersResult;
		}
	}
}
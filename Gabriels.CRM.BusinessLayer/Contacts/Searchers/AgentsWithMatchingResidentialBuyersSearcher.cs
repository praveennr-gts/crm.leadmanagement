using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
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

		public AgentsWithMatchingResidentialBuyersSearcher(IAgentsWithMatchingResidentialBuyersGetter agentsWithMatchingResidentialBuyersGetter,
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

		public async Task<IEnumerable<AgentMatchingResidentialBuyers>> GetAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			if (!user.IsAgent)
			{
				return new List<AgentMatchingResidentialBuyers>();
			}
			
			var account = user.AccountHierarchy;		

			var fields = new[] { "account", "agents.id", "addresses.countryISO3", "addresses.city", "addresses.stateAbbreviation", "addresses.zip", "price", "features.bedrooms", "features.baths" };

			var listingESList = await _listingsBL.GetRecordsByIdsAsync(null, new string[] { idListing }, fields, Common.Enums.ElasticSearchType.Listings);

			if (listingESList == null || !listingESList.Item1.ToList().Any())
			{
				return new List<AgentMatchingResidentialBuyers>();
			}
			
			var listing = listingESList.Item1.ToList().First();

			var listingIdAgents = (!string.IsNullOrEmpty(listing.IdAgents) ? listing.IdAgents.Split('^') : new string[] { }).ToList();

			var matchingBuyersIds = await _matchingResidentialBuyerIdsGetter.GetListingMatchingResidentialBuyersIdsFromOtherAgents(user.CurrentContext.IdAppUserContext,
				listingIdAgents.ConvertAll(item => new DataAccessLayer.Entities.Common.StringValueInfo { Value = item }),
				listing.NameCountryISO3, listing.AddrStateAbbr,
				listing.AddrCity,
				listing.AddrZip);

			if (!matchingBuyersIds.ToList().Any())
			{
				return new List<AgentMatchingResidentialBuyers>();
			}

			SellerESInfo sellerESInfo = new SellerESInfo();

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

			if (short.TryParse(listing.BathsFull, out baths))
			{
				sellerESInfo.Bathrooms = baths;
			}

			List<AgentMatchingResidentialBuyers> agentMatchingResidentialBuyersResult = new List<AgentMatchingResidentialBuyers>();

			var allLeadsresult = await _agentsWithMatchingResidentialBuyersGetter.GetAsync(matchingBuyersIds, null, sellerESInfo);

			var newLeadsresult = await _agentsWithMatchingResidentialBuyersGetter.GetAsync(matchingBuyersIds, DateTime.Now.AddHours(-24), sellerESInfo);

			var ids = allLeadsresult.Keys.ToList();

			var appUserLookup = await _accountDAL.GetApplicationUsersByIdAgentsAsync(ids);

			foreach (KeyValuePair<string, int> kvp in allLeadsresult)
			{
				var idagent = kvp.Key; // I wonder if we should use only kvp.Key (we used to aggregate by account that included idagent as a last part, but not anymore..)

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


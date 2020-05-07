using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingResidentialBuyerIdsGetter
	{
		Task<IEnumerable<int>> GetMatchingResidentialBuyerIdsByAgentAsync(int idAppUser, int idContact, string country, string state, string city, string zip);

		Task<IEnumerable<ContactPreferenceInfo>> GetOwnMatchingResidentialBuyerIdsWithRankAsync(int idContact, string country, string state, string city, string zip);

		Task<IEnumerable<int>> GetMatchingResidentialBuyersIdsFromOtherAgentsAsync(int idContact, string country, string state, string city, string zip);

		Task<IEnumerable<ContactRankInfo>> GetListingOwnMatchingResidentialBuyersIdsAndMatchTypeAsync(int idAppUserContext, string country, string state, string city, string zip, string address = null);

		Task<IEnumerable<int>> GetListingMatchingResidentialBuyersIdsFromOtherAgents(int idAppUserContext, IEnumerable<StringValueInfo> listingIdAgents, string country, string state, string city, string zip);
	}
}

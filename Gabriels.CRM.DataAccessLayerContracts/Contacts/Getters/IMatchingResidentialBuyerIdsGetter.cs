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
		Task<IEnumerable<int>> GetMatchingResidentialBuyerIdsByAgentAsync(int idAppUserContext, int idContact, string country, string state, string city);

		Task<IEnumerable<ContactPreferenceInfo>> GetOwnMatchingResidentialBuyerIdsWithRankAsync(int idContact, string country, string state, string city, int idAppUserContext);

		Task<IEnumerable<int>> GetMatchingResidentialBuyersIdsFromOtherAgentsAsync(int idContact, string country, string state, string city);

		Task<IEnumerable<ContactRankInfo>> GetListingOwnMatchingResidentialBuyersIdsAsync(int idAppUserContext, string country, string state, string city);

		Task<IEnumerable<int>> GetListingMatchingResidentialBuyersIdsFromOtherAgents(int idAppUserContext, IEnumerable<StringValueInfo> listingIdAgents, string country, string state, string city);
	}
}

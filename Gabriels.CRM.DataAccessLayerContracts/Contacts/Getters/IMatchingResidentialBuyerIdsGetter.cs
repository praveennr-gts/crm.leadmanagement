using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingResidentialBuyerIdsGetter
	{
		Task<IEnumerable<int>> GetAsync(int idAppUser, int idContact);

		Task<IEnumerable<ContactPreferenceInfo>> GetAsync(int idContact);

		Task<IEnumerable<int>> GetMatchingResidentialBuyersIdsFromOtherAgentsAsync(int idContact);
	}
}

using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	[Intercept(InterceptorService.Security)]
	public interface IAgentsWithMatchingResidentialBuyersSearcher
	{
		Task<IEnumerable<AgentMatchingResidentialBuyers>> GetAsync(int idContact);

		Task<IEnumerable<AgentMatchingResidentialBuyers>> GetAsync(string idListing);
	}
}
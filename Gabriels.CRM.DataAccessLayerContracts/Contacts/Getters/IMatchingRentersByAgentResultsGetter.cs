using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingRentersByAgentResultsGetter
	{
		Task<IEnumerable<ContactESInfo>> GetAsync(string accountHierarchy, string idAgent,
			LandlordESInfo landlordESInfo);
	}
}
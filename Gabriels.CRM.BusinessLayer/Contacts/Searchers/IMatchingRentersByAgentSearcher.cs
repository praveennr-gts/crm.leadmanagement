using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingRentersByAgentSearcher
	{
		Task<IEnumerable<Contact>> GetAsync(string accountHierarchy, string idAgent, LandlordESInfo landlordESInfo);
	}
}

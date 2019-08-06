using System.Collections.Generic;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Autofac.Extras.DynamicProxy;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingRentersByAgentSearcher
	{
		Task<IEnumerable<Contact>> GetAsync(int idAccountGroup, int idAccount, string idAgent, LandlordESInfo landlordESInfo);
	}
}

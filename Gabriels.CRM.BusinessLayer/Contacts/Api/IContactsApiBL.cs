using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Api
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsApiBL
	{
		Task<Tuple<IEnumerable<ContactESInfo>, string, long>> GetContactsAsync(string accountHierarchy,
			string agentEmail, DateTime startDate, DateTime endDate, int from, int size);

		Task<Tuple<IEnumerable<ContactESInfo>, string, long>> GetContactsWithScrollAsync(string scrollId,
			string scrollTimeout = "120s");

		Task<Tuple<IEnumerable<int>, long>> GetDeletedContactsAsync(int idAppUserContext,
			string agentEmail, DateTime startDate, DateTime endDate, int from, int size);
	}
}

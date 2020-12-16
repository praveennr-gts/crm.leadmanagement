using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Api.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsToSyncGetter
	{
		Task<Tuple<IEnumerable<ContactESInfo>, string>> GetAsync(string accountHierarchy, string idAgent,
			DateTime startDate, DateTime endDate, string scrollTimeout = "30s", int pageStart = 0, int pageSize = 100);

		Task<Tuple<IEnumerable<ContactESInfo>, string>> GetWithScrollAsync(string scrollId,
			string scrollTimeout = "30s");
	}
}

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
		Task<IEnumerable<ContactESInfo>> GetAsync(string accountHierarchy, string idAgent, DateTime startDate,
			DateTime endDate);

		Task<IEnumerable<ContactESInfo>> GetWithScrollingAsync(string accountHierarchy, string idAgent,
			DateTime startDate, DateTime endDate);
	}
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface ICustomerDetailsQuickSearchResultsGetter
	{
		Task<IEnumerable<ContactESInfo>> GetAsync(int idAccountGroup, int idAccount, string idAgent, string searchTerm, int resultCount, CancellationToken cancellationToken);
	}
}
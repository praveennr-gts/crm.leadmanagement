using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface ITagsContactsCountForClearingCenterManagerGetter
	{
		Task<IDictionary<string, long?>> GetAsync(string accountHierarchy, IEnumerable<int> idAppUserManagers);
	}
}

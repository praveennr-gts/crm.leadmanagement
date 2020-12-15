using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Nest;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities
{
	[Intercept(InterceptorService.Security)]
	public interface IScrollAsyncUtility
	{
		Task<IEnumerable<T>> ScrollAsync<T>(SearchDescriptor<T> searchDescriptor,
			string scrollTimeout = "30s",
			int scrollPageStart = 0,
			int scrollPageSize = 1000)
			where T : class;
	}
}

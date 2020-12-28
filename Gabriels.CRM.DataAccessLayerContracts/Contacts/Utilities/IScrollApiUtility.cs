using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities
{
	[Intercept(InterceptorService.Security)]
	public interface IScrollApiUtility
	{
		Task<IEnumerable<T>> GetWithBufferScrollAsync<T>(SearchDescriptor<T> searchDescriptor,
			string scrollTimeout = "60s", 
			int scrollPageStart = 0, 
			int scrollPageSize = 1000)
			where T : class;

		Task<Tuple<IEnumerable<T>, string, long>> GetAsync<T>(SearchDescriptor<T> searchDescriptor,
			string scrollTimeout, 
			int scrollPageStart = 0, 
			int scrollPageSize = 100) 
			where T : class;

		Task<Tuple<IEnumerable<T>, string, long>> GetWithScrollAsync<T>(string scrollId,
			string scrollTimeout)
			where T : class;
	}
}

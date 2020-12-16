using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities
{
	[Intercept(InterceptorService.Security)]
	public interface IScrollAsyncUtility
	{
		Task<IEnumerable<T>> GetWithBufferScrollAsync<T>(SearchDescriptor<T> searchDescriptor,
			string scrollTimeout = "30s", 
			int scrollPageStart = 0, 
			int scrollPageSize = 1000)
			where T : class;

		Task<Tuple<IEnumerable<T>, string>> GetAsync<T>(SearchDescriptor<T> searchDescriptor,
			string scrollTimeout = "30s", 
			int scrollPageStart = 0, 
			int scrollPageSize = 100) 
			where T : class;

		Task<Tuple<IEnumerable<T>, string>> GetWithScrollAsync<T>(string scrollId,
			string scrollTimeout = "30s")
			where T : class;
	}
}

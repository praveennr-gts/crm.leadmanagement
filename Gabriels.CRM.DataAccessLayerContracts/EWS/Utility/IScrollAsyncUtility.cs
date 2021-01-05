using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.EWS.Utility
{
    [Intercept(InterceptorService.Security)]
    public interface IScrollAsyncUtility
    {
        Task<IEnumerable<T>> ScrollAsync<T>(
            SearchDescriptor<T> searchDescriptor,
            string scrollTimeout = "30s",
            int scrollPageSize = 1000
        ) where T : class;
    }
}

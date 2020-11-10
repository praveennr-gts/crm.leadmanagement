using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.EWS.Getters
{
    [Intercept(InterceptorService.Security)]
    public interface IContactsToSyncGetter
    {
        Task<IEnumerable<ContactESInfo>> GetAsync(string accountHierarchy, string idAgent);

        Task<bool> ShouldSyncXcelerateToExchange(string accountHierarchy,
                                                        string idAgent,
                                                        DateTime? startDateModified,
                                                        DateTime endDateModidified);
    }
}

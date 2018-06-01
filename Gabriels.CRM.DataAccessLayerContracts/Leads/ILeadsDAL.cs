﻿using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
﻿using Gabriels.CRM.DataAccessLayer.Entities.Leads;

namespace Gabriels.CRM.DataAccessLayerContracts.Leads
{
    [Intercept(InterceptorService.Security)]
    public interface ILeadsDAL
    {
		Task<LeadResultInfo> CreateLeadAsync(LeadInfo leadInfo, int idContact, string authenticationToken);

		Task<bool> UpdateLeadAsync(LeadInfo leadInfo, int idContact, string authenticationToken);
    }
}

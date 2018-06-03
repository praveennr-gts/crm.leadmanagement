﻿using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
﻿using Gabriels.CRM.DataAccessLayer.Entities.Leads;

namespace Gabriels.CRM.DataAccessLayerContracts.Leads
{
    [Intercept(InterceptorService.Security)]
    public interface ILeadsDAL
    {
		Task<LeadInfo> GetLeadAsync(int idLead, string authenticationToken);

		Task<LeadResultInfo> CreateLeadAsync(LeadInfo leadInfo, int idContact, string authenticationToken);

		Task UpdateLeadAsync(LeadInfo leadInfo, int idContact, string authenticationToken);
    }
}

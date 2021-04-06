using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Lead;

namespace Gabriels.CRM.DataAccessLayer.Lead
{
	public class LeadDAL : BaseDataAccessLayer, ILeadDAL
	{
		public LeadDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<CustomerInfo>> GetCustomerInfoAsync(int idLead)
		{
			return await QueryAsync<CustomerInfo>("usp_GTS_GetCustomerInfo", new
			{
				IdLead = idLead
			});
		}

		public async Task<int> UpdateCustomerInfoAsync(int idLead, string idAgentSales, string idAgentCsm,
			int idContractTerm, int idWebsite, int implementationCycle, int implementationType, int? monthlyAdvanceAgentWebsite = null,
			int? poweringAffinity = null, int? poweringXcelerate = null, int? implementationAffinity = null, int? implementationXcelerate = null, int? customerTier = null,
			string betaSiteUrl = null, string productionLaunchUrl = null,
			string estimatedLaunchDate = null)
		{
			return await ExecuteAsync("usp_GTS_UpdateCustomerInfo", new
			{
				IdLead = idLead,
				IdAgent_Sales = idAgentSales,
				IdAgent_CSM = idAgentCsm,
				IdContractTerm = idContractTerm,
				IdWebsite = idWebsite,
				ImplementationCycle = implementationCycle,
				ImplementationType = implementationType,
				Powering_Affinity = poweringAffinity,
				Powering_Xcelerate = poweringXcelerate,
				Implementation_Affinity = implementationAffinity,
				Implementation_Xcelerate = implementationXcelerate,
				CustomerTier = customerTier,
				BetaSiteUrl = betaSiteUrl,
				ProductionLaunchUrl = productionLaunchUrl,
				EstimatedLaunchDate  = estimatedLaunchDate,
				Monthly_AdvanceAgentWebsite  = monthlyAdvanceAgentWebsite
			});
		}
	}
}

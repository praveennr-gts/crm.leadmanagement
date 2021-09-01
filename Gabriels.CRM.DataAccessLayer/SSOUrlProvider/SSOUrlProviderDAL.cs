using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.SSOUrlProvider;

namespace Gabriels.CRM.DataAccessLayer.SSOUrlProvider
{
	public class SSOUrlProviderDAL : BaseDataAccessLayer, ISSOUrlProviderDAL
	{
		public SSOUrlProviderDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) : 
			base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		
		public async Task<string> GetAgentCmsWebsiteUrlAsync(string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_Kuper_GetAgentWebsite", new
			{
				AuthenticationToken = authenticationToken
			});
		}
	}
}

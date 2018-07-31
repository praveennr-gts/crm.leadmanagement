using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.Dotloop;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Saml.Dotloop;

namespace Gabriels.CRM.DataAccessLayer.Saml.Dotloop
{
	internal class DotloopServiceProviderDAL : BaseDataAccessLayer, IDotloopServiceProviderDAL
	{
		public DotloopServiceProviderDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<DotloopServiceProviderInfo> GetServiceProviderInfoByIssuerIdAsync(string issuerId)
		{
			return await QueryFirstOrDefaultAsync<DotloopServiceProviderInfo>("usp_CRM_SAML_GetDotloopServiceProviderByIssuerId", new { issuerId });
		}

		public async Task<DotloopServiceProviderInfo> GetServiceProviderInfoByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<DotloopServiceProviderInfo>("usp_CRM_SAML_GetDotloopServiceProviderByIdWebsite", new { idWebsite });
		}

		public async Task<DotloopServiceProviderUserInfo> GetServiceProviderUserInfoAsync(int idServiceProvider, int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<DotloopServiceProviderUserInfo>("usp_CRM_SAML_GetDotloopServiceProviderUser", new { idServiceProvider, idAppUserContext });
		}	
	}
}

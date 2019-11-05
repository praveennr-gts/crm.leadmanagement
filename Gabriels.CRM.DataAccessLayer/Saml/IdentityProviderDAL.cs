using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Saml;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Saml;

namespace Gabriels.CRM.DataAccessLayer.Saml
{
	internal class IdentityProviderDAL : BaseDataAccessLayer, IIdentityProviderDAL
	{
		public IdentityProviderDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IdentityProviderInfo> GetIdentityProviderInfoAsync(string issuerId)
		{
			return await QueryFirstOrDefaultAsync<IdentityProviderInfo>("usp_CRM_SAML_GetIdentityProvider", new { issuerId });
		}

		public async Task<IdentityProviderInfo> GetIdentityProviderInfoByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<IdentityProviderInfo>("usp_CRM_SAML_GetIdentityProviderByIdWebsite", new { idWebsite });
		}
	}
}

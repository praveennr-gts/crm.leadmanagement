using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Saml.XpressDocs;

namespace Gabriels.CRM.DataAccessLayer.Saml.XpressDocs
{
	internal class XpressDocsServiceProviderDAL : BaseDataAccessLayer, IXpressDocsServiceProviderDAL
	{
		public XpressDocsServiceProviderDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<XpressDocsServiceProviderInfo> GetServiceProviderInfoByIssuerIdAsync(string issuerId)
		{
			return await QueryFirstOrDefaultAsync<XpressDocsServiceProviderInfo>("usp_CRM_SAML_GetXpressDocsServiceProviderByIssuerId", new { issuerId });
		}

		public async Task<XpressDocsServiceProviderInfo> GetServiceProviderInfoByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<XpressDocsServiceProviderInfo>("usp_CRM_SAML_GetXpressDocsServiceProviderByIdWebsite", new { idWebsite });
		}

		public async Task<XpressDocsServiceProviderUserInfo> GetServiceProviderUserInfoAsync(int idServiceProvider, int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<XpressDocsServiceProviderUserInfo>("usp_CRM_SAML_GetXpressDocsServiceProviderUser", new { idServiceProvider, idAppUserContext });
		}
	}
}

using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.Saml.XpressDocs;

namespace Gabriels.CRM.DataAccessLayer.Saml.XpressDocs
{
	internal class XpressDocsServiceProviderDAL : BaseDataAccessLayer, IXpressDocsServiceProviderDAL
	{
		public async Task<XpressDocsServiceProviderInfo> GetServiceProviderInfoByIssuerIdAsync(string issuerId)
		{
			return await QueryAsync(async connection => await connection.QueryFirstOrDefaultAsync<XpressDocsServiceProviderInfo>("usp_CRM_SAML_GetXpressDocsServiceProviderByIssuerId", new { issuerId }, null, Configuration.SqlTimeout, CommandType.StoredProcedure));
		}

		public async Task<XpressDocsServiceProviderInfo> GetServiceProviderInfoByIdWebsiteAsync(int idWebsite)
		{
			return await QueryAsync(async connection => await connection.QueryFirstOrDefaultAsync<XpressDocsServiceProviderInfo>("usp_CRM_SAML_GetXpressDocsServiceProviderByIdWebsite", new { idWebsite }, null, Configuration.SqlTimeout, CommandType.StoredProcedure));
		}

		public async Task<XpressDocsServiceProviderUserInfo> GetServiceProviderUserInfoAsync(int idServiceProvider, int idAppUserContext)
		{
			return await QueryAsync(async connection => await connection.QueryFirstOrDefaultAsync<XpressDocsServiceProviderUserInfo>("usp_CRM_SAML_GetXpressDocsServiceProviderUser", new { idServiceProvider, idAppUserContext }, null, Configuration.SqlTimeout, CommandType.StoredProcedure));
		}
	}
}

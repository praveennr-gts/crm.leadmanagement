using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Saml;
using Gabriels.CRM.DataAccessLayerContracts.Saml;

namespace Gabriels.CRM.DataAccessLayer.Saml
{
	class IdentityProviderDAL : BaseDataAccessLayer, IIdentityProviderDAL
	{
		public async Task<IdentityProviderInfo> GetIdentityProviderInfoAsync(string issuerId)
		{
			return await QueryAsync(async connection =>
			{
				return await connection.QueryFirstOrDefaultAsync<IdentityProviderInfo>("usp_CRM_SAML_GetIdentityProvider", new { issuerId }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);
			});
		}
	}
}

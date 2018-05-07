using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Saml;

namespace Gabriels.CRM.DataAccessLayer.Saml
{
	class ServiceProviderDAL : BaseDataAccessLayer, IServiceProviderDAL
	{
		public async Task<int> GetIdAppUserByEmailAsync(string email, int idWebsite)
		{
			return await QueryAsync(async connection =>
			{
				return await connection.QueryFirstOrDefaultAsync<int>("usp_CRM_SSO_GetIdAppUserBySAMLIdentityProviderEmail", new { email, idWebsite }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);
			});
		}
	}
}

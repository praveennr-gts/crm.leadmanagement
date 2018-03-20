using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.Account;

namespace Gabriels.CRM.DataAccessLayer.Account
{
	class AccountDAL : BaseDataAccessLayer, IAccountDAL
	{
		public async Task<ApplicationUserInfo> GetApplicationUserInfoAsync(string email, string password, string token)
		{
			return await QueryAsync(connection =>
			{
				return connection.QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_GetAppUser", new { email, password, authenticationtoken = token }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);
			});
		}

		public async Task<WebsiteInfo> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount)
		{
			return await QueryAsync(connection =>
			{
				return connection.QueryFirstOrDefaultAsync<WebsiteInfo>("usp_CRM_GetAccountWebsite", new { idAccountGroup, idAccount }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);

			});
		}

		public async Task<AgentInfo> GetAgentInfoByAuthenticationTokenAsync(string token)
		{
			return await QueryAsync(connection =>
			{
				return connection.QueryFirstOrDefaultAsync<AgentInfo>("usp_Utility_GetAgentByAuthenticationToken", new { authenticationtoken = token }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);

			});
		}
	}
}

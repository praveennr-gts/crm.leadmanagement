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
		public async Task<ApplicationUserInfo> GetApplicationUserInfoByTokenAsync(string token)
		{
			return await QueryAsync(connection =>
			{
				return connection.QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_GetAppUser", new { authenticationtoken = token }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);
			});
		}

		public async Task<ApplicationUserInfo> GetApplicationUserInfoByUsernameAndPasswordAsync(string email, string password)
		{
			return await QueryAsync(connection =>
			{
				return connection.QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_GetAppUser", new { email, password }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);
			});
		}

		public async Task<ApplicationUserInfo> GetApplicationUserInfoByIdAppUserAsync(int idAppUser)
		{
			return await QueryAsync(connection =>
			{
				return connection.QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_GetAppUserDetails", new { idAppUser }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);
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

		public async Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext)
		{
			await ExecuteAsync(async connection =>
			{
				await connection.ExecuteAsync("usp_CRM_UpdateApplicationUserInfoContext", new { idAppUser, idAppUserContext }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);
			});
		}
	}
}

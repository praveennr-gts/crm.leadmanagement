using System;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayer.Account
{
	public class AccountDAL : BaseDataAccessLayer, IAccountDAL
	{
		public async Task<ApplicationUserInfo> GetApplicationUserInfo(string email, string password, string token)
		{
			return await QueryAsync(connection =>
			{
				return Task.FromResult(connection.QueryFirstOrDefault<ApplicationUserInfo>("usp_CRM_GetAppUser", new { email, password, authenticationtoken = token }, null, Configuration.SqlTimeout, CommandType.StoredProcedure));
			});
		}

		public async Task<WebsiteInfo> GetAccountWebsiteInfo(int idAccountGroup, int idAccount)
		{
			return await QueryAsync(connection =>
			{
				return Task.FromResult(connection.QueryFirstOrDefault<WebsiteInfo>("usp_CRM_GetAccountWebsite", new { idAccountGroup, idAccount }, null, Configuration.SqlTimeout, CommandType.StoredProcedure));

			});
		}

		public async Task<AgentInfo> GetAgentInfoByAuthenticationToken(string token)
		{
			return await QueryAsync(connection =>
			{
				return Task.FromResult(connection.QueryFirstOrDefault<AgentInfo>("usp_Utility_GetAgentByAuthenticationToken", new { authenticationtoken = token }, null, Configuration.SqlTimeout, CommandType.StoredProcedure));

			});
		}
	}
}

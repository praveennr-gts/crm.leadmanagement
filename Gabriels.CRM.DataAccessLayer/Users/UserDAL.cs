using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Teams;
using Gabriels.CRM.DataAccessLayer.Entities.Users;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Users;

namespace Gabriels.CRM.DataAccessLayer.Users
{
	public class UserDAL : BaseDataAccessLayer, IUserDAL
	{
		public UserDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) : 
			base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<string> GetTempAuthenticationTokenAsync(int idAppUserPassed, string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_Admin_GetTempAuthenticationToken", new
			{
				IdAppUser = idAppUserPassed,
				AuthenticationToken = authenticationToken
			});
		}

		public async Task<IDictionary<string, object>> GetRenderContextAsync(int idAppUserContext)
		{
			return await QueryDictionaryAsync("usp_Utility_GetAgentByIdAppUserContext", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<SsoCredentialsInfo> GetSsoLoginCredentialsAsync(int ssoProvider, string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<SsoCredentialsInfo>("usp_Utility_GetSSOMetaDataByAuthenticationToken", new
			{
				AuthenticationToken = authenticationToken,
				IdSSOProvider = ssoProvider
			});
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

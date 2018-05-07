using System;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class AccountBL : BaseBL, IAccountBL
	{
		private IAccountDAL accountDAL;
		private IAuthorizationBL authorizationBL;

		public AccountBL(IAccountDAL accountDAL, IAuthorizationBL authorizationBL)
		{
			this.accountDAL = accountDAL;
			this.authorizationBL = authorizationBL;
		}

		public async Task<ApplicationUser> GetApplicationUserInfoByTokenAsync(string token)
		{
			return await GetApplicationUserFromApplicationUserInfoAsync(await accountDAL.GetApplicationUserInfoByTokenAsync(token));
		}

		public async Task<ApplicationUser> GetApplicationUserInfoByUsernameAndPasswordAsync(string email, string password)
		{
			return await GetApplicationUserFromApplicationUserInfoAsync(await accountDAL.GetApplicationUserInfoByUsernameAndPasswordAsync(email, password));
		}

		public async Task<ApplicationUser> GetApplicationUserInfoByIdAppUserAsync(int idAppUser)
		{
			return await GetApplicationUserFromApplicationUserInfoAsync(await accountDAL.GetApplicationUserInfoByIdAppUserAsync(idAppUser));
		}	

		private async Task<ApplicationUser> GetApplicationUserFromApplicationUserInfoAsync(ApplicationUserInfo applicationUserInfo)
		{
			var applicationUser = mapper.Map<ApplicationUser>(applicationUserInfo);

			applicationUser.UnparsedConfiguration = GetFeatureConfiguration(applicationUser.IdAppUser, applicationUserInfo.FeatureConfiguration, applicationUserInfo.UserFeatures);

			applicationUser.Website = await GetAccountWebsiteInfoAsync(applicationUser.IdAccountGroup, applicationUser.IdAccount);

			if (applicationUser.Website == null) return null;

			var contextsTask = authorizationBL.GetApplicationUserContextsAsync(applicationUser.IdAppUser);

			var agentInfo = await accountDAL.GetAgentInfoByAuthenticationTokenAsync(applicationUser.Token);

			if (agentInfo != null)
			{
				applicationUser.Name = agentInfo.AgentName;
				applicationUser.Phone = agentInfo.AgentPhonePrimary;
				applicationUser.OfficePhone = agentInfo.AgentPhoneOffice;
				applicationUser.PhotoUrl = string.IsNullOrEmpty(agentInfo.AgentPhoto)
					? "http://npgimages.gabriels.net/CRM/emails/profile.png"
					: agentInfo.AgentPhoto;
				applicationUser.AgentDecodeSpokenLanguages = agentInfo.AgentDecodeSpokenLanguages ?? string.Empty;
				applicationUser.ProfileImageUrl = agentInfo.ProfileImageUrl;
			}

			applicationUser.Contexts = await contextsTask;

			var context = applicationUser.Contexts.FirstOrDefault(ctx => ctx.IdAppUser == applicationUser.IdAppUser && ctx.IdAccountGroup == applicationUser.IdAccountGroup
																		&& ctx.IdAccount == applicationUser.IdAccount && ctx.IdAgent == applicationUser.IdAgent);

			applicationUser.CurrentContext = context != null ? context.IdAppUserContext : 0;

			return applicationUser;
		}

		public async Task<Website> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount)
		{
			var accountWebsiteInfo = await accountDAL.GetAccountWebsiteInfoAsync(idAccountGroup, idAccount);

			return mapper.Map<Website>(accountWebsiteInfo);
		}

		private string GetFeatureConfiguration(int idAppUser, string accountFeatureConfigurationJson, string userFeatureConfigurationJson)
		{
			var mergedUserFeatureConfigurationJSON = "{}";

			if (string.IsNullOrEmpty(accountFeatureConfigurationJson))
				accountFeatureConfigurationJson = "{}";
			if (string.IsNullOrEmpty(userFeatureConfigurationJson))
				userFeatureConfigurationJson = "{}";

			JObject accountFeatureConfiguration;
			try
			{
				// deserialize account feature configuration JSON
				accountFeatureConfiguration = JObject.Parse(accountFeatureConfigurationJson);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("Could not deserialize JSON with account feature configuration for user {0}. JSON is: {1}", idAppUser, accountFeatureConfigurationJson), ex));
				return mergedUserFeatureConfigurationJSON;
			}

			JObject userFeatureConfiguration;
			try
			{
				// deserialize account feature configuration JSON
				userFeatureConfiguration = JObject.Parse(userFeatureConfigurationJson);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("Could not deserialize JSON with user feature configuration for user {0}. JSON is: {1}", idAppUser, userFeatureConfigurationJson), ex));
				return mergedUserFeatureConfigurationJSON;
			}

			var mergeSettings = new JsonMergeSettings
			{
				MergeArrayHandling = MergeArrayHandling.Union
			};

			// merge account features with user features
			accountFeatureConfiguration.Merge(userFeatureConfiguration, mergeSettings);

			return JsonConvert.SerializeObject(accountFeatureConfiguration);
		}
	}
}

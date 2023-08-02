using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Api
{
	public class ExternalAuthorizationBL : BaseBL, IExternalAuthorizationBL
	{
		private readonly IAccountDAL _accountDAL;
		private readonly IAuthorizationBL _authorizationBL;
		private readonly IDecryptor _decryptor;

		public ExternalAuthorizationBL(IAccountDAL accountDAL, IAuthorizationBL authorizationBL, IDecryptor decryptor)
		{
			_accountDAL = accountDAL;
			_authorizationBL = authorizationBL;
			_decryptor = decryptor;
		}

		public async Task<IEnumerable<Agent>> GetApplicationUsersByIdAgentsAsync(IList<string> idAgents)
		{
			var result = await _accountDAL.GetApplicationUsersByIdAgentsAsync(idAgents);
			return Mapper.Map<IEnumerable<Agent>>(result);
		}

		public async Task<ApplicationUser> GetApplicationUserInfoByExternalTokenAsync(string externalToken)
		{
			return !string.IsNullOrWhiteSpace(externalToken)
				? await GetApplicationUserFromApplicationUserInfoAsync(
					await _accountDAL.GetApplicationUserInfoByExternalTokenAsync(externalToken))
				: null;
		}

		private async Task<ApplicationUser> GetApplicationUserFromApplicationUserInfoAsync(
			ApplicationUserInfo applicationUserInfo)
		{
			var applicationUser = Mapper.Map<ApplicationUser>(applicationUserInfo);
			if (applicationUser == null)
			{
				return null;
			}

			var contextsTask = _authorizationBL.GetApplicationUserContextsAsync(applicationUser.IdAppUser);
			applicationUser.Contexts = await contextsTask;
			var activeContext = applicationUser.Contexts.FirstOrDefault(ctx => ctx.IsActive);
			await SetCurrentContextData(applicationUser, activeContext?.IdAppUserContext ?? 0);

			var accountWebsiteInfo =
				await _accountDAL.GetAccountWebsiteInfoAsync(applicationUser.CurrentContext.IdAccountGroup, applicationUser.CurrentContext.IdAccount);
			applicationUser.Website = Mapper.Map<Website>(accountWebsiteInfo);
			if (applicationUser.Website == null)
			{
				return null;
			}

			var agentInfo = await _accountDAL.GetAgentByIdAppUserContextAsync(
				applicationUser.CurrentContext.IdAppUserContext);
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
				applicationUser.AgentAddress = agentInfo.AgentAddress;
				applicationUser.BrokerName = agentInfo.BrokerName;
			}

			if (!string.IsNullOrEmpty(applicationUser.ExchangeServerPassword))
			{
				applicationUser.ExchangeServerPassword = _decryptor.DecryptString(
					applicationUser.ExchangeServerPassword);
			}

			return applicationUser;
		}

		private async Task SetCurrentContextData(ApplicationUser applicationUser, int idAppUserContext = 0)
		{
			applicationUser.CurrentContext = idAppUserContext == 0
				? applicationUser.Contexts.FirstOrDefault(ctx => ctx.IsDefault)
				: applicationUser.Contexts.FirstOrDefault(ctx => ctx.IdAppUserContext == idAppUserContext);
			applicationUser.Permissions =
				_authorizationBL.GetPermissionsFromSingleContext(applicationUser.CurrentContext);
			await _accountDAL.UpdateApplicationUserInfoContextAsync(applicationUser.IdAppUser,
				applicationUser.CurrentContext?.IdAppUserContext ?? 0);
		}
	}
}

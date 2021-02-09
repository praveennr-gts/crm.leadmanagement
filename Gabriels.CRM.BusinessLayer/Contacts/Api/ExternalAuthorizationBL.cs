using System.Collections.Generic;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;

namespace Gabriels.CRM.BusinessLayer.Contacts.Api
{
	public class ExternalAuthorizationBL : IExternalAuthorizationBL
	{
		private readonly IAccountDAL _accountDAL;
		private readonly IAuthorizationBL _authorizationBL;
		private readonly IDecryptor _decryptor;
		private readonly IMapper _mapper;

		public ExternalAuthorizationBL(IAccountDAL accountDAL, IAuthorizationBL authorizationBL, IDecryptor decryptor)
		{
			_accountDAL = accountDAL;
			_authorizationBL = authorizationBL;
			_decryptor = decryptor;

			var accountMapperProfile = new AccountMapperProfile();
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile(accountMapperProfile);
				cfg.ValidateInlineMaps = false;
			});
			_mapper = mapperConfiguration.CreateMapper();
		}
		
		public async Task<IEnumerable<ApplicationUser>> GetApplicationUsersByIdAgentsAsync(IEnumerable<string> idAgents)
		{
			var result = await _accountDAL.GetApplicationUsersByIdAgentsAsync(idAgents);
			return Mapper.Map<IEnumerable<ApplicationUser>>(result);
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
			var applicationUser = _mapper.Map<ApplicationUser>(applicationUserInfo);
			if (applicationUser == null)
			{
				return null;
			}

			var accountWebsiteInfo =
				await _accountDAL.GetAccountWebsiteInfoAsync(applicationUser.IdAccountGroup, applicationUser.IdAccount);
			applicationUser.Website = _mapper.Map<Website>(accountWebsiteInfo);
			if (applicationUser.Website == null)
			{
				return null;
			}

			var contextsTask = _authorizationBL.GetApplicationUserContextsAsync(applicationUser.IdAppUser);
			applicationUser.Contexts = await contextsTask;
			var activeContext = applicationUser.Contexts.FirstOrDefault(ctx => ctx.IsActive);
			await SetCurrentContextData(applicationUser, activeContext?.IdAppUserContext ?? 0);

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

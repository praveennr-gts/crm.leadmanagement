using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.SSOUrlProvider;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.BusinessLayer.WebsiteSettings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.EWS;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class AccountBL : BaseBL, IAccountBL
	{
		private readonly IAccountDAL _accountDAL;
		private readonly IAuthorizationBL _authorizationBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IMD5Hasher _md5Hasher;
		private readonly IEncryptor _encryptor;
		private readonly IDecryptor _decryptor;
		private readonly IEWSDAL _ewsDAL;
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IUserBL _userBL;
		private readonly IWebsiteSettingsBL _websiteSettingsBL;

		public AccountBL(IAccountDAL accountDAL, IAuthorizationBL authorizationBL,
			IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IMD5Hasher md5Hasher,
			IUserBL userBL)
		{
			_accountDAL = accountDAL;
			_authorizationBL = authorizationBL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_md5Hasher = md5Hasher;
			_userBL = userBL;
		}

		public AccountBL(IAccountDAL accountDAL, IAuthorizationBL authorizationBL,
			IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IMD5Hasher md5Hasher,
			IEncryptor encryptor, IDecryptor decryptor, IEWSDAL ewsDAL, IAuthorizationManager authorizationManager,
			IUserBL userBL)
		{
			_accountDAL = accountDAL;
			_authorizationBL = authorizationBL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_md5Hasher = md5Hasher;
			_encryptor = encryptor;
			_decryptor = decryptor;
			_ewsDAL = ewsDAL;
			_authorizationManager = authorizationManager;
			_userBL = userBL;
		}

		public AccountBL(IAccountDAL accountDAL, IApplicationUserProvider applicationUserProvider, IUserBL userBL)
		{
			_accountDAL = accountDAL;
			_applicationUserProvider = applicationUserProvider;
			_userBL = userBL;
		}

		public AccountBL(IAccountDAL accountDAL, IAuthorizationBL authorizationBL,
			IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IMD5Hasher md5Hasher,
			IEncryptor encryptor, IDecryptor decryptor, IEWSDAL ewsDAL, IAuthorizationManager authorizationManager,
			IUserBL userBL, IWebsiteSettingsBL websiteSettingsBL)
		{
			_accountDAL = accountDAL;
			_authorizationBL = authorizationBL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_md5Hasher = md5Hasher;
			_encryptor = encryptor;
			_decryptor = decryptor;
			_ewsDAL = ewsDAL;
			_authorizationManager = authorizationManager;
			_userBL = userBL;
			_websiteSettingsBL = websiteSettingsBL;
		}

		public async Task<ApplicationUser> GetApplicationUserInfoByTokenAsync(string token)
			=> await GetApplicationUserFromApplicationUserInfoAsync(
				await _accountDAL.GetApplicationUserInfoByTokenAsync(token));

		public async Task<ApplicationUser> GetApplicationUserInfoByEmailAsync(string email)
		{
			var appUserInfo = await _accountDAL.GetApplicationUserInfoByEmailAsync(email);
			return appUserInfo == null ? null : await GetApplicationUserFromApplicationUserInfoAsync(appUserInfo);
		}

		public async Task<ApplicationUser> GetApplicationUserInfoByUsernameAndPasswordAsync(
			string email, string password)
			=> await GetApplicationUserFromApplicationUserInfoAsync(
				await _accountDAL.GetApplicationUserInfoByUsernameAndPasswordAsync(email, password));

		public async Task<ApplicationUser> GetApplicationUserInfoByIdAppUserAsync(int idAppUser)
			=> await GetApplicationUserFromApplicationUserInfoAsync(
				await _accountDAL.GetApplicationUserInfoByIdAppUserAsync(idAppUser));

		private async Task<ApplicationUser> GetApplicationUserFromApplicationUserInfoAsync(
			ApplicationUserInfo applicationUserInfo)
		{
			var applicationUser = Mapper.Map<ApplicationUser>(applicationUserInfo);
			if (applicationUser == null)
			{
				return null;
			}

			applicationUser.UnparsedConfiguration = GetFeatureConfiguration(
				applicationUser.IdAppUser,
				applicationUserInfo.FeatureConfiguration, 
				applicationUserInfo.UserFeatures);

			var contextsTask = _authorizationBL.GetApplicationUserContextsAsync(applicationUser.IdAppUser);
			applicationUser.Contexts = await contextsTask;

			var activeContext = applicationUser.Contexts.FirstOrDefault(ctx => ctx.IsActive);
			await SetCurrentContextData(applicationUser, activeContext?.IdAppUserContext ?? 0);

			applicationUser.Website = await GetAccountWebsiteInfoAsync(
				applicationUser.CurrentContext.IdAccountGroup,
				applicationUser.CurrentContext.IdAccount);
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
				applicationUser.ProfileRoundelImageUrl = agentInfo.ProfileRoundelImageUrl;
				applicationUser.IdUser = applicationUser.RecordType == RecordType.Agent ||
				                         applicationUser.RecordType == RecordType.Broker
					? applicationUser.CurrentContext.IdAgent
					: string.Empty;
				applicationUser.CurrentContext.IdAgent = applicationUser.RecordType == RecordType.Agent
					? applicationUser.CurrentContext.IdAgent
					: null;
				applicationUser.AgentAddress = agentInfo.AgentAddress;
				applicationUser.BrokerName = agentInfo.BrokerName;
			}

			if (!string.IsNullOrEmpty(applicationUser.ExchangeServerPassword))
			{
				applicationUser.ExchangeServerPassword = _decryptor.DecryptString(
					applicationUser.ExchangeServerPassword);
			}

			foreach (var t in applicationUser.Testimonials)
			{
				t.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
					t.DateCreated, applicationUser.UTCOffsetMinutes), "yyyy-MM-dd") ?? string.Empty;
			}

			foreach (var p in applicationUser.Press)
			{
				p.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
					p.DateCreated, applicationUser.UTCOffsetMinutes), "yyyy-MM-dd") ?? string.Empty;
			}

			return applicationUser;
		}

		public async Task SetCurrentContextData(ApplicationUser applicationUser, int idAppUserContext = 0)
		{
			applicationUser.CurrentContext = idAppUserContext == 0
				? applicationUser.Contexts.FirstOrDefault(ctx => ctx.IsDefault)
				: applicationUser.Contexts.FirstOrDefault(ctx => ctx.IdAppUserContext == idAppUserContext);

			applicationUser.Permissions = _authorizationBL.GetPermissionsFromSingleContext(
				applicationUser.CurrentContext);

			await UpdateApplicationUserInfoContextAsync(applicationUser.IdAppUser,
				applicationUser.CurrentContext?.IdAppUserContext ?? 0);
		}

		public async Task<Website> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount)
		{
			var accountWebsiteInfo = await _accountDAL.GetAccountWebsiteInfoAsync(idAccountGroup, idAccount);
			return Mapper.Map<Website>(accountWebsiteInfo);
		}

		public async Task<Agent> GetAgentByIdAppUserContextAsync(int idAppUserContext)
		{
			var agentInfo = await _accountDAL.GetAgentByIdAppUserContextAsync(idAppUserContext);
			return Mapper.Map<Agent>(agentInfo);
		}

		public async Task<Agent> GetAgentInfoByIdListingAndIdAppUserAsync(string idListing)
		{
			var agentInfo = await _accountDAL.GetAgentInfoByIdListingAndIdAppUserAsync(
				idListing, _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext);
			return Mapper.Map<Agent>(agentInfo);
		}

		public bool IsAccountDataMatchedByCurrentContext(int idAccountGroup, int idAccount, string idAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var context = user?.Contexts.FirstOrDefault(
				ctx => ctx.IdAppUserContext == user.CurrentContext.IdAppUserContext);

			return context != null && context.ContextAccounts.Any(
				       c => c.IdAccountGroup == idAccountGroup && c.IdAccount == idAccount) &&
			       (string.IsNullOrEmpty(idAgents) || !string.IsNullOrEmpty(context.IdAgent) &&
				       idAgents.ToLower().Contains(context.IdAgent.ToLower()));
		}

		public async Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext)
			=> await _accountDAL.UpdateApplicationUserInfoContextAsync(idAppUser, idAppUserContext);

		public async Task<bool> CanLoginAsAsync(int idAppUser)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _accountDAL.CanLoginAsAsync(user.IdAppUser, idAppUser);
		}

		public async Task<bool> UpdateApplicationUserAsync(string email, string password = null,
			string facebookUrl = null, string twitterUrl = null, string idNotificationPreference = null,
			string linkedInUrl = null, string realtorProfileUrl = null, string authenticationToken = null,
			bool? googleSyncEnabled = null, bool? exchangeSyncEnabled = null, bool? exchangeServerSyncEnabled = null,
			string exchangeServerEmail = null, string exchangeServerLogin = null, string exchangeServerPassword = null,
			string exchangeServer = null, string leadRoutingEnabled = null, string instagramUrl = null,
			string primaryEmail = null, string primaryPhone = null, string secondaryPhone = null,
			int? primaryPhoneType = null, int? secondaryPhoneType = null, string websiteName = null,
			string profileImageUrl = null, string profileRoundelImageUrl = null, decimal? salesGoal = null,
			decimal? rentalsGoal = null, double? salesCommissionGoal = null, double? rentalsCommissionGoal = null,
			bool followUpSms = false, bool followUpEmail = false, bool followUpCalendar = false,
			bool includeMyListingInDailyQuickLook = false, bool authorizeLogInAs = false,
			bool? exchangeAutoSyncEnabled = null, string agentTitle = null, string agentLogo = null, string bio = null,
			string address1 = null, string address2 = null, string country = null, string state = null,
			string city = null, string neighborhood = null, string zip = null, string secondaryEmail = null,
			IList<ProfileVideo> videos = null, IList<ServiceArea> serviceAreas = null,
			IList<Testimonial> testimonials = null, IList<Press> press = null, string youtubeUrl = null,
			string vimeoUrl = null, string pinterestUrl = null, int? utcOffsetMinutes = null, bool isMainUpdate = false,
			string stripeCustomerId = null, string stripeDefaultPaymentMethodId = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var videosInfo = Mapper.Map<List<ProfileVideoInfo>>(videos);
			var serviceAreasInfo = Mapper.Map<List<ServiceAreaInfo>>(serviceAreas);
			var testimonialsInfo = Mapper.Map<List<TestimonialInfo>>(testimonials);
			var pressInfo = Mapper.Map<List<PressInfo>>(press);
			var isPrimaryEmailModified = !string.IsNullOrWhiteSpace(primaryEmail) &&
			                             !primaryEmail.Equals(user.PrimaryEmail,
				                             StringComparison.InvariantCultureIgnoreCase);

			var updatedUserInfo = await _accountDAL.UpdateApplicationUserAsync(email,
				string.IsNullOrEmpty(password) ? null : _md5Hasher.GetHash(password), facebookUrl, twitterUrl,
				idNotificationPreference, linkedInUrl, realtorProfileUrl, authenticationToken, googleSyncEnabled,
				exchangeSyncEnabled: exchangeSyncEnabled, exchangeServerSyncEnabled: exchangeServerSyncEnabled,
				exchangeServerEmail: exchangeServerEmail, exchangeServerLogin: exchangeServerLogin,
				exchangeServerPassword: string.IsNullOrEmpty(exchangeServerPassword)
					? null
					: _encryptor.EncryptString(exchangeServerPassword), exchangeServer: exchangeServer,
				leadRoutingEnabled: leadRoutingEnabled, instagramUrl: instagramUrl, primaryEmail: primaryEmail,
				primaryPhone: primaryPhone, secondaryPhone: secondaryPhone, primaryPhoneType: primaryPhoneType,
				secondaryPhoneType: secondaryPhoneType, websiteName: websiteName, profileImageUrl: profileImageUrl,
				profileRoundelImageUrl: profileRoundelImageUrl, salesGoal: salesGoal, rentalsGoal: rentalsGoal,
				salesCommissionGoal: salesCommissionGoal, rentalsCommissionGoal: rentalsCommissionGoal,
				followUpSMS: followUpSms, followUpEmail: followUpEmail, followUpCalendar: followUpCalendar,
				includeMyListingInDailyQuickLook: includeMyListingInDailyQuickLook, authorizeLogInAs: authorizeLogInAs,
				exchangeAutoSyncEnabled: exchangeAutoSyncEnabled, agentTitle: agentTitle, agentLogo: agentLogo,
				bio: bio, address1: address1, address2: address2, country: country, state: state, city: city,
				neighborhood: neighborhood, zip: zip, secondaryEmail: secondaryEmail, videosInfo: videosInfo,
				serviceAreasInfo: serviceAreasInfo, testimonialsInfo: testimonialsInfo, pressInfo: pressInfo,
				youtubeUrl: youtubeUrl, vimeoUrl: vimeoUrl, pinterestUrl: pinterestUrl,
				utcOffsetMinutes: utcOffsetMinutes, idWebsite: await _websiteSettingsBL.GetIdWebsiteByDomainAsync(),
				isMainUpdate: isMainUpdate, stripeCustomerId: stripeCustomerId,
				stripeDefaultPaymentMethodId: stripeDefaultPaymentMethodId) > 0;

			if (!isPrimaryEmailModified ||
			    !user.Configuration.Current.ContainsKey("enableSesVerification") ||
			    !Convert.ToBoolean(user.Configuration.Current["enableSesVerification"]))
			{
				return updatedUserInfo;
			}

			var myActiveSubscriptions = await _userBL.GetMyActiveSubscriptionsAsync();
			var fullVelocitySubscription = myActiveSubscriptions.Where(
					activeSubscription => activeSubscription.IdPaymentType == (int)PaymentType.FullVelocity)
				.ToList().Any();
			if (!fullVelocitySubscription)
			{
				await SendNewEmailConfirmationNotification(user, primaryEmail);
			}

			return updatedUserInfo;
		}

		public async Task<bool> UpdateExchangeSyncInfoAsync(ApplicationUser currentUser, OAuthSyncResponse obj,
			bool exchangeAutoSyncEnabled)
		{
			var exchangeSyncExpirationDate = DateTime.Now.AddSeconds(obj.expires_in).ToString(
				CultureInfo.InvariantCulture);
			var exchangeSyncRefreshToken = string.IsNullOrEmpty(obj.refresh_token) ? null : obj.refresh_token;

			var updatedUserInfo = await _accountDAL.UpdateApplicationUserAsync(
				authenticationToken: currentUser.Token,
				exchangeSyncEnabled: true,
				exchangeSyncAccessToken: obj.access_token,
				exchangeSyncExpirationDate: exchangeSyncExpirationDate,
				exchangeSyncRefreshToken: exchangeSyncRefreshToken,
				exchangeAutoSyncEnabled: exchangeAutoSyncEnabled);

			return updatedUserInfo > 0;
		}

		public async Task<bool> UpdateExchangeSyncInfoAsync(string authenticationToken, string exchangeSyncAccessToken,
			int expiresIn, string exchangeSyncRefreshToken = null)
		{
			var exchangeSyncExpirationDate = DateTime.Now.AddSeconds(expiresIn).ToString(CultureInfo.InvariantCulture);
			var syncRefreshToken = string.IsNullOrEmpty(exchangeSyncRefreshToken) ? null : exchangeSyncRefreshToken;

			var updatedUserInfo = await _accountDAL.UpdateApplicationUserAsync(
				authenticationToken: authenticationToken,
				exchangeSyncAccessToken: exchangeSyncAccessToken,
				exchangeSyncExpirationDate: exchangeSyncExpirationDate,
				exchangeSyncRefreshToken: syncRefreshToken);

			return updatedUserInfo > 0;
		}

		public async Task<bool> UpdateExchangeSyncInfoAsync(string authenticationToken, bool exchangeAutoSyncEnabled,
			bool exchangeSyncEnabled)
		{
			var updatedUserInfo = await _accountDAL.UpdateApplicationUserAsync(
				authenticationToken: authenticationToken,
				exchangeAutoSyncEnabled: exchangeAutoSyncEnabled,
				exchangeSyncEnabled: exchangeSyncEnabled);

			return updatedUserInfo > 0;
		}

		public async Task<bool> UpdateGoogleSyncInfoAsync(ApplicationUser currentUser, OAuthSyncResponse obj)
		{
			var googleSyncExpirationDate = DateTime.Now.AddSeconds(obj.expires_in).ToString(
				CultureInfo.InvariantCulture);
			var googleSyncRefreshToken = string.IsNullOrEmpty(obj.refresh_token) ? null : obj.refresh_token;

			var updatedUserInfo = await _accountDAL.UpdateApplicationUserAsync(
				authenticationToken: currentUser.Token,
				googleSyncEnabled: true,
				googleSyncAccessToken: obj.access_token,
				googleSyncExpirationDate: googleSyncExpirationDate,
				googleSyncRefreshToken: googleSyncRefreshToken,
				googleSyncEnabledStartDate: DateTime.Now.ToString(CultureInfo.InvariantCulture));

			return updatedUserInfo > 0;
		}

		public async Task<bool> SetHelpVisibility(bool confluenceHelpEnabled)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			await _accountDAL.SetHelpVisibility(user.IdAppUser, confluenceHelpEnabled);
			return true;
		}

		public async Task<SalesPipeline> GetSalesPipelineInfoAsync(DateTime startDate, DateTime endDate)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serverStartDate = _timeZoneBL.ConvertToServerTimeZone(startDate, user.UTCOffsetMinutes) ?? DateTime.Now;
			var serverEndDate = _timeZoneBL.ConvertToServerTimeZone(endDate, user.UTCOffsetMinutes) ?? DateTime.Now;
			var result = await _accountDAL.GetSalesPipelineInfoAsync(user.CurrentContext.IdAppUserContext,
				serverStartDate, serverEndDate);

			return Mapper.Map<SalesPipeline>(result);
		}

		public async Task<RentalsPipeline> GetRentalsPipelineInfoAsync(DateTime startDate, DateTime endDate)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serverStartDate = _timeZoneBL.ConvertToServerTimeZone(startDate, user.UTCOffsetMinutes) ?? DateTime.Now;
			var serverEndDate = _timeZoneBL.ConvertToServerTimeZone(endDate, user.UTCOffsetMinutes) ?? DateTime.Now;
			var result = await _accountDAL.GetRentalsPipelineInfoAsync(user.CurrentContext.IdAppUserContext,
				serverStartDate, serverEndDate);

			return Mapper.Map<RentalsPipeline>(result);
		}

		public async Task<IEnumerable<ApplicationUser>> GetApplicationUsersByIdsAsync(IEnumerable<int> idAppUsers)
		{
			if (idAppUsers.IsNullOrEmpty())
			{
				return Enumerable.Empty<ApplicationUser>();
			}

			var result = await _accountDAL.GetApplicationUsersByIdsAsync(
				(idAppUsers ?? new List<int>()).ToList().ConvertAll(item => new IntValueInfo { Value = item }));

			return Mapper.Map<IEnumerable<ApplicationUser>>(result);
		}

		public async Task<Tuple<IEnumerable<Agent>, int>> GetAgentsByTeamAsync(string idTeam, string searchTerm,
			int? maxNoOfAgents)
		{
			var result = await _accountDAL.GetAgentsByTeamAsync(idTeam, searchTerm, maxNoOfAgents);
			return new Tuple<IEnumerable<Agent>, int>(Mapper.Map<IEnumerable<Agent>>(result.Item1), result.Item2);
		}

		public async Task<IEnumerable<Agent>> GetAgentsByTeamLeaderAsync(string searchTerm, int maxNoOfAgents = 50)
		{
			var idAppUserContext = _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext;
			var result = await _accountDAL.GetAgentsByTeamLeaderAsync(idAppUserContext, searchTerm, maxNoOfAgents);

			return Mapper.Map<IEnumerable<Agent>>(result);
		}

		public async Task<Tuple<IEnumerable<Agent>, int>> GetAgentsByAccountDataAsync(int idAccount, string searchTerm,
			int? maxNoOfAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetAgentsByAccountDataAsync(idAccount, user.CurrentContext.IdAccountGroup,
				user.CurrentContext.IdAppUserContext, searchTerm, maxNoOfAgents);
			var agents = Mapper.Map<IEnumerable<Agent>>(result.Item1).OrderBy(a => a.AgentName);

			return new Tuple<IEnumerable<Agent>, int>(agents, result.Item2);
		}

		public async Task<Tuple<IEnumerable<Agent>, int>> GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(
			int idAccount, string idAgent, string searchTerm, int maxNoOfAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(idAccount, idAgent,
				user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAppUserContext, searchTerm, maxNoOfAgents);

			return new Tuple<IEnumerable<Agent>, int>(Mapper.Map<IEnumerable<Agent>>(result.Item1), result.Item2);
		}

		public async Task<Tuple<IEnumerable<Agent>, int>> GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(
			int idAccount, string searchTerm, int maxNoOfAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(idAccount,
				user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAppUserContext, searchTerm, maxNoOfAgents);

			return new Tuple<IEnumerable<Agent>, int>(Mapper.Map<IEnumerable<Agent>>(result.Item1), result.Item2);
		}

		public async Task<Tuple<IEnumerable<Agent>, int>> GetDEClearingCenterUsersAsync(string searchTerm,
			int? maxNoOfAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetDEClearingCenterUsersAsync(user.CurrentContext.IdAppUserContext,
				searchTerm, maxNoOfAgents);

			return new Tuple<IEnumerable<Agent>, int>(Mapper.Map<IEnumerable<Agent>>(result.Item1), result.Item2);
		}

		public async Task<Tuple<IEnumerable<Agent>, int>> GetDECityRealtyUsersAsync(string searchTerm,
			int? maxNoOfAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetDECityRealtyUsersAsync(user.CurrentContext.IdAppUserContext,
				searchTerm, maxNoOfAgents);

			return new Tuple<IEnumerable<Agent>, int>(Mapper.Map<IEnumerable<Agent>>(result.Item1), result.Item2);
		}

		public async Task<Tuple<IEnumerable<Agent>, int>> GetDECityRealtyAndClearingCenterUsersAsync(string searchTerm,
			int? maxNoOfAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetDECityRealtyAndClearingCenterUsersAsync(
				user.CurrentContext.IdAppUserContext, searchTerm, maxNoOfAgents);

			return new Tuple<IEnumerable<Agent>, int>(Mapper.Map<IEnumerable<Agent>>(result.Item1), result.Item2);
		}

		public async Task<IEnumerable<EnterListingsAgent>> GetAgentsBySearchTermAsync(string searchTerm, int count,
			bool includeAgentsWithoutUserAccounts)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetAgentsBySearchTermAsync(user.CurrentContext.IdAppUserContext, searchTerm,
				count, includeAgentsWithoutUserAccounts);

			return Mapper.Map<IEnumerable<EnterListingsAgent>>(result);
		}

		public async Task<IEnumerable<Agent>> GetCompanyAgentsBySearchTermAsync(string searchTerm, int count,
			bool includeAgentsWithoutUserAccounts)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetCompanyAgentsBySearchTermAsync(user.CurrentContext.IdAppUserContext,
				searchTerm, count, includeAgentsWithoutUserAccounts);

			return Mapper.Map<IEnumerable<Agent>>(result);
		}

		public async Task<IEnumerable<Agent>> GetAgentsByIdRegionAsync(int idRegion, string searchTerm, int count)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetAgentsByIdRegionAsync(user.CurrentContext.IdAppUserContext, idRegion,
				searchTerm, count);
			return Mapper.Map<IEnumerable<Agent>>(result);
		}

		public async Task<IEnumerable<Agent>> GetAgentsByIdRoleAsync(int idRole, string searchTerm, int count)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetAgentsByIdRoleAsync(user.CurrentContext.IdAppUserContext,
				idRole, searchTerm, count);

			return Mapper.Map<IEnumerable<Agent>>(result);
		}

		public async Task<IEnumerable<Agent>> GetAgentsDetailsByIdsAsync(IEnumerable<StringValue> idAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetAgentsDetailsByIdsAsync(user.Website.IdWebsite,
				Mapper.Map<IEnumerable<StringValueInfo>>(idAgents));
			var agents = Mapper.Map<IEnumerable<Agent>>(result);

			return agents;
		}

		public async Task<Dictionary<string, string>> GetBulkAgentEmailByIdAgentAsync(List<string> idAgents)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgentsInfo = idAgents.Select(idAgent => new StringValueInfo
				{
					Value = !string.IsNullOrWhiteSpace(idAgent) ? idAgent : user.CurrentContext.IdAgent
				}
			).ToList().Distinct().ToList();
			var result = await _accountDAL.GetAgentsDetailsByIdsAsync(user.Website.IdWebsite, idAgentsInfo);

			return Mapper.Map<IEnumerable<Agent>>(result).ToDictionary(item => item.IdAgent,
				item => item.AgentEmail ?? user.Email);
		}

		public async Task<string> GetAgentEmailByIdAgentAsync(string idAgent)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetAgentsDetailsByIdsAsync(user.Website.IdWebsite, new List<StringValueInfo>
			{
				new StringValueInfo
				{
					Value = !string.IsNullOrWhiteSpace(idAgent) ? idAgent : user.CurrentContext.IdAgent
				}
			});

			return Mapper.Map<IEnumerable<Agent>>(result).FirstOrDefault()?.AgentEmail ?? user.Email;
		}

		public async Task<IEnumerable<Agent>> GetAgentsForReportFilterAsync(string searchTerm, int count)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetAgentsForReportFilterAsync(user.CurrentContext.IdAppUserContext,
				searchTerm, count);

			return Mapper.Map<IEnumerable<Agent>>(result);
		}

		public async Task<IEnumerable<Agent>> GetTeamMembersByIdAppUserForListingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetTeamMembersByIdAppUserForListingsAsync(
				user.CurrentContext.IdAppUserContext);

			return Mapper.Map<IEnumerable<Agent>>(result);
		}

		public bool IsValidExchangeServerAccount(string server, string login, string password, string ewsDefaultUrl)
		{
			try
			{
				return _ewsDAL.ExistsInboxFolder(server, login, password, ewsDefaultUrl);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"Error validating exchange credentials: {server}/{login}", ex));
			}

			return false;
		}

		public async Task<IEnumerable<Region>> GetRegionsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetRegionsAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<Region>>(result);
		}

		public async Task<IEnumerable<Role>> GetUserRolesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetUserRolesAsync(user.CurrentContext.IdAppUserContext);

			return Mapper.Map<IEnumerable<Role>>(result);
		}

		public async Task<Tuple<IEnumerable<User>, int>> GetUsersAsync(int? recordsFrom, int? recordsTo,
			string searchTerm, int? idRole, int? idUserStatus, int? idCompany, int? idOffice, string orderBy,
			bool? orderAscending)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetUsersAsync(user.CurrentContext.IdAppUserContext, recordsFrom, recordsTo,
				searchTerm, idRole, idUserStatus, idCompany, idOffice, orderBy, orderAscending);

			return new Tuple<IEnumerable<User>, int>(Mapper.Map<IEnumerable<User>>(result.Item1), result.Item2);
		}

		public async Task<IEnumerable<Office>> GetOfficesForReassignAsync(int? idRegion = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetOfficesForReassignAsync(user.CurrentContext.IdAppUserContext, idRegion);

			return Mapper.Map<IEnumerable<Office>>(result);
		}

		private static string GetFeatureConfiguration(int idAppUser, string accountFeatureConfigurationJson,
			string userFeatureConfigurationJson)
		{
			const string mergedUserFeatureConfigurationJSON = "{}";

			if (string.IsNullOrEmpty(accountFeatureConfigurationJson))
			{
				accountFeatureConfigurationJson = "{}";
			}

			if (string.IsNullOrEmpty(userFeatureConfigurationJson))
			{
				userFeatureConfigurationJson = "{}";
			}

			JObject accountFeatureConfiguration;
			try
			{
				// deserialize account feature configuration JSON
				accountFeatureConfiguration = JObject.Parse(accountFeatureConfigurationJson);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"Could not deserialize JSON with account feature configuration for user {idAppUser}. JSON is: {accountFeatureConfigurationJson}",
					ex));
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
				ExceptionLogger.LogException(new CRMException(
					$"Could not deserialize JSON with user feature configuration for user {idAppUser}. JSON is: {userFeatureConfigurationJson}",
					ex));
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

		public async Task<AppUser> UpdateAppUserSync(int idAppUserPassed, bool active, string password,
			bool sendNotification)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var trimmedPassword = password?.Trim();
			var hashedPassword = trimmedPassword == null ? null : _md5Hasher.GetHash(trimmedPassword);

			try
			{
				var appUserInfo = await _accountDAL.UpdateAppUserSync(currentUser.CurrentContext.IdAppUserContext,
					idAppUserPassed, active, hashedPassword);
				if (appUserInfo != null)
				{
					var result = Mapper.Map<AppUser>(appUserInfo);
					if (!sendNotification)
					{
						return result;
					}

					var nameParts = new List<string>
					{
						result.FirstName, result.LastName
					};
					nameParts.RemoveAll(string.IsNullOrEmpty);

					var agentName = string.Join(" ", nameParts.ToArray());
					await SendUserConfirmationEmail(currentUser.CurrentContext.IdAppUserContext, agentName,
						appUserInfo.Email, trimmedPassword, false, appUserInfo.TemplateHeaderLogo);

					return result;
				}
			}
			catch (Exception ex)
			{
				var idAppUser = currentUser.IdAppUser; //used to log
				ExceptionLogger.LogException(new CRMException($"usp_Admin_UpdateUser {idAppUser}", ex));
			}

			return null;
		}

		public async Task<bool> UpdateBulkUserStatusAsync(IEnumerable<IntValue> idAppUsers, bool activate)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var intValueInfos = Mapper.Map<IEnumerable<IntValueInfo>>(idAppUsers?.ToList() ?? new List<IntValue>());

			return await _accountDAL.UpdateBulkUserStatusAsync(currentUser.CurrentContext.IdAppUserContext,
				intValueInfos, activate) > 0;
		}

		public async Task<bool> SendUserConfirmationEmail(int idAppUserContext, string username, string userEmail,
			string userPassword, bool isSignUp = true, string templateHeaderLogo = "", string hostName = "")
		{
			var userSignUpData = new
			{
				Name = username,
				Email = userEmail,
				Password = userPassword,
				HostName = hostName,
				isSignUpConfirmation = isSignUp
			};

			var renderData = new Dictionary<string, object>
			{
				{ "Message", userSignUpData },
				{ "TemplateHeaderLogo", templateHeaderLogo }
			};
			var notificationData = new JSSerializer().Serialize(renderData);

			return await AddEmailNotificationAsync(idAppUserContext, isSignUp ? 1 : 2, notificationData);
		}

		public async Task<bool> AddEmailNotificationAsync(int idAppUserContext, int idNotificationType,
			string notificationData, string comments = "")
		{
			try
			{
				return await _accountDAL.AddEmailNotification(idAppUserContext, idNotificationType,
					notificationData, comments) > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"NotificationController AddEmailNotification  Error adding notification record [NotificationData]  {notificationData} [IdAppUser] {idAppUserContext}",
					ex));
			}

			return false;
		}

		public string GetLoginFromEmailUrl(ApplicationUser appUser)
		{
			var token = _encryptor.EncryptString($"{appUser.Token}|{DateTime.UtcNow}");
			return $"https://{appUser.Website.VelocityWebsiteUrl}/login_with_email/{token}";
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="token"></param>
		/// <returns></returns>
		public string GetAuthTokenFromEncryptedToken(string token)
		{
			var decryptedParts = _decryptor.DecryptString(token).Split('|');
			return decryptedParts[0];
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="token"></param>
		/// <returns></returns>
		public int? GetIdAppUserFromEncryptedToken(string token)
		{
			var decryptedParts = _decryptor.DecryptString(token).Split('|');
			return decryptedParts.Length > 1 && int.TryParse(decryptedParts[1], out var idAppUser)
				? idAppUser
				: (int?)null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="token"></param>
		/// <returns></returns>
		public bool IsExpiredAuthTokenFromLoginEmail(string token)
		{
			var decryptedParts = _decryptor.DecryptString(token).Split('|');
			return DateTime.Parse(decryptedParts[1]).AddMinutes(30) >= DateTime.UtcNow;
		}

		public async Task<IEnumerable<Region>> GetRegionsBySearchTermAsync(string searchTerm, int resultCount)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetRegionsBySearchTermAsync(user.Website.IdWebsite, searchTerm, resultCount);

			return Mapper.Map<IEnumerable<Region>>(result);
		}

		public async Task<IEnumerable<Office>> GetOfficesBySearchTermAsync(string searchTerm, int resultCount,
			int? idRegion = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetOfficesBySearchTermAsync(user.Website.IdWebsite, searchTerm,
				resultCount, idRegion);

			return Mapper.Map<IEnumerable<Office>>(result);
		}

		public async Task<IEnumerable<Role>> GetRolesBySearchTermAsync(string searchTerm, int resultCount)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetRolesBySearchTermAsync(user.Website.IdWebsite, searchTerm, resultCount);

			return Mapper.Map<IEnumerable<Role>>(result);
		}

		#region Forgot Password Logic

		/// <summary>
		/// Returns the email address associated with reset password token (if token is valid and active).
		/// Otherwise, returns string.Empty.
		/// </summary>
		/// <param name="token">reset password token (appuser token, expiration datetime)</param>
		/// <returns></returns>
		public async Task<string> GetEmailFromResetTokenAsync(string token)
		{
			var result = await GetInfoFromResetTokenAsync(token);

			return result.Email;
		}

		/// <summary>
		/// Checks if the reset password token is still valid (it's active and returns a normal email address).
		/// </summary>
		/// <param name="token">reset password token (appuser token, expiration datetime)</param>
		/// <returns></returns>
		public async Task<ResetTokenStatus> IsValidLinkFromEmailResetTokenAsync(string token)
		{
			var result = await GetInfoFromResetTokenAsync(token);

			switch (result.TokenStatus)
			{
				case ResetTokenStatus.Active when (string.IsNullOrWhiteSpace(result.Email) || !result.Email.Contains("@")):
					return ResetTokenStatus.Invalid;
				case ResetTokenStatus.Active:
					return ResetTokenStatus.Active;
				case ResetTokenStatus.Expired:
				case ResetTokenStatus.Used:
				case ResetTokenStatus.Invalid:
					return result.TokenStatus;
				default:
					return ResetTokenStatus.Invalid;
			}
		}

		/// <summary>
		/// Gets the reset token status and email from DB, based on reset password token that the user gets in the email.
		/// </summary>
		/// <param name="token">reset password token (appuser token, expiration datetime)</param>
		/// <returns></returns>
		private async Task<ResetToken> GetInfoFromResetTokenAsync(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				return new ResetToken { Email = string.Empty, TokenStatus = ResetTokenStatus.Invalid };
			}

			var result = await _accountDAL.GetInfoFromResetTokenAsync(token);
			var resetToken = Mapper.Map<ResetToken>(result);

			return resetToken;
		}

		public async Task<KeyValuePair<bool, string>> SendForgotPasswordNotificationAsync(string requestHostUrl,
			string email)
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(email))
				{
					var appUser = await GetApplicationUserInfoByEmailAsync(email);
					if (appUser != null)
					{
						// generate reset password token and reset password url
						var resetPasswordToken = GetResetPasswordToken(appUser);
						var resetPasswordUrl = GetResetPasswordFromEmailUrl(string.IsNullOrWhiteSpace(requestHostUrl)
							? appUser.Website.VelocityWebsiteUrl
							: requestHostUrl, resetPasswordToken);

						// save reset password request
						await SaveResetPasswordRequestAsync(email, resetPasswordToken);

						// sent reset password notification email
						var applicationUserInfo = await GetApplicationUserInfoByIdAppUserAsync(appUser.IdAppUser);
						var wasEmailSend = await SendForgotPasswordEmailAsync(
							applicationUserInfo.CurrentContext.IdAppUserContext,
							$"{applicationUserInfo.FirstName} {applicationUserInfo.LastName}",
							applicationUserInfo.Email, resetPasswordUrl,
							appUser.Website?.WebsiteDisplayName ?? string.Empty);

						if (!wasEmailSend)
						{
							ExceptionLogger.LogException(new CRMException("The reset password email was not send."));

							return new KeyValuePair<bool, string>(false,
								"An error was thrown while sending the notification. Please try again. If the problem persists, contact support");
						}
					}
				}

				return new KeyValuePair<bool, string>(true,
					"If there is an account associated with the provided email address, an email with a reset password link will be sent to that email address.");
			}
			catch (Exception exception)
			{
				ExceptionLogger.LogException(new CRMException(
					"An error was thrown while sending a forgot password notification.", exception));
				return new KeyValuePair<bool, string>(false,
					"An error was thrown when generating a reset link. Please try again. If the problem persists, contact support");
			}
		}

		private async Task SaveResetPasswordRequestAsync(string email, string resetPasswordToken)
			=> await _accountDAL.AddTokenRequestAsync(email, resetPasswordToken, "Reset Password");

		private string GetResetPasswordToken(ApplicationUser appUser)
			=> _encryptor.EncryptString($"{appUser.Token}|{DateTime.UtcNow}");

		private string GetEncryptedLoginToken(ApplicationUser appUser)
			=> _encryptor.EncryptString($"{appUser.Token}|{appUser.IdAppUser}|{DateTime.UtcNow}");

		private static string GetResetPasswordFromEmailUrl(string websiteUrl, string resetPasswordToken)
			=> $"https://{websiteUrl}/reset_password_from_email/{resetPasswordToken}";

		private async Task<bool> SendForgotPasswordEmailAsync(int idAppUserContext, string username, string userEmail,
			string url, string websiteDisplayName)
		{
			const int idNotificationType = (int)NotificationType.ResetYourPasswordNotification;
			var userSignUpData = new
			{
				Name = username,
				Email = userEmail,
				ResetPasswordUrl = url,
				WebsiteDisplayName = websiteDisplayName,
				Subject = $"Reset your {websiteDisplayName} password"
			};
			var renderData = new Dictionary<string, object>
			{
				{ "Message", userSignUpData }
			};
			var notificationData = new JSSerializer().Serialize(renderData);

			return await AddEmailNotificationAsync(idAppUserContext, idNotificationType, notificationData);
		}

		#endregion Forgot Password Logic

		public async Task<string> GetTempAuthTokenFromDBAsync(int idAppUserPassed)
		{
			if (!_authorizationManager.IsUserAuthorized(PermissionKey.ManageUsers))
			{
				return null;
			}

			var user = _applicationUserProvider.GetApplicationUser();

			return await _accountDAL.GetTempAuthTokenFromDBAsync(idAppUserPassed, user.Token);
		}

		public async Task<Dictionary<string, object>> GetRenderContextAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _accountDAL.GetRenderContextAsync(user.CurrentContext.IdAppUserContext);

			return result == null ? new Dictionary<string, object>() : new Dictionary<string, object>(result);
		}

		public async Task<SSOCredentials> GetSSOLoginCredentialsAsync(SSOProvider ssoProvider)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			if (ssoProvider == SSOProvider.CloudCMA)
			{
				return new SSOCredentials
				{
					IsValid = true,
					EmailAddress = user.Email
				};
			}

			var result = await _accountDAL.GetSSOLoginCredentialsAsync((int)ssoProvider, user.Token);
			var ssoCredentials = Mapper.Map<SSOCredentials>(result);

			var loginData = new List<string>();
			switch (ssoProvider)
			{
				case SSOProvider.XpressDocs:
				{
					loginData.AddRange(new List<string>
					{
						ssoCredentials.CompanyID,
						ssoCredentials.OfficeID,
						ssoCredentials.UId,
						ssoCredentials.LastName,
						ssoCredentials.EmailAddress,
						ssoCredentials.OfficeName,
						ssoCredentials.OfficeAddress1,
						ssoCredentials.OfficeCity,
						ssoCredentials.OfficeState,
						ssoCredentials.OfficeZip,
						ssoCredentials.OfficeCountry
					});
					break;
				}

				case SSOProvider.ToolkitCMA:
				{

					loginData.AddRange(new List<string>
					{
						ssoCredentials.CompanyID,
						ssoCredentials.Login,
						ssoCredentials.UserID,
						ssoCredentials.FirstName,
						ssoCredentials.LastName,
						ssoCredentials.EmailAddress
					});
					break;
				}

				case SSOProvider.ListHub:
				{
					loginData.AddRange(new List<string> { ssoCredentials.UserID });
					break;
				}

				case SSOProvider.DotLoop:
				{
					loginData.AddRange(new List<string>
					{
						ssoCredentials.UserID,
						ssoCredentials.EmailAddress,
						ssoCredentials.FirstName,
						ssoCredentials.LastName
					});
					break;
				}

				case SSOProvider.CloudCMA:
				{
					loginData.AddRange(new List<string> { ssoCredentials.EmailAddress });
					break;
				}

				case SSOProvider.OLR:
				{
					//if null the credentials are invalid
					loginData.AddRange(new List<string> { ssoCredentials.OLRAgentId });
					break;
				}

				default:
				{
					throw new ArgumentOutOfRangeException(nameof(ssoProvider), ssoProvider, null);
				}

			}

			if (loginData.Count == 0 || loginData.Where(string.IsNullOrEmpty).ToList().Any())
			{
				ssoCredentials.IsValid = false;
			}

			return ssoCredentials;
		}

		public async Task<Agent> GetAgentByIdMLSOrEmailAsync(string idMLS, string email)
		{
			var result = await _accountDAL.GetAgentByIdMLSOrEmailAsync(idMLS, email);

			return Mapper.Map<Agent>(result);
		}

		public async Task<bool> SendEmailConfirmationNotification(ApplicationUser appUser,
			ConfigPaymentType paymentType = null)
		{
			var userToken = GetEncryptedLoginToken(appUser);
			await _accountDAL.AddTokenRequestAsync(appUser.Email, userToken, "Email Confirmation");

			appUser.Contexts = await _authorizationBL.GetApplicationUserContextsAsync(appUser.IdAppUser);
			appUser.CurrentContext = appUser.Contexts.FirstOrDefault(ctx => ctx.IsDefault);
			appUser.Website = await GetAccountWebsiteInfoAsync(appUser.CurrentContext?.IdAccountGroup ?? -1,
				appUser.CurrentContext?.IdAccount ?? -1);

			var renderData = new Dictionary<string, object>
			{
				{ "Message", new { appUser.Email } },
				{ "name", $"{appUser.FirstName} {appUser.LastName}" },
				{ "packageName", $"{paymentType?.DisplayName ?? "Agent Profile"}" },
				{
					"emailConfirmationUrl",
					$"https://{appUser.Website.VelocityWebsiteUrl}/email_confirmation/{paymentType?.PackageType ?? "Free"}/{userToken}"
				}
			};

			var notificationData = new JSSerializer().Serialize(renderData);

			var emailSent = await AddEmailNotificationAsync(appUser.CurrentContext?.IdAppUserContext ?? -1,
				(int)NotificationType.SignUpNotification, notificationData);

			if (!emailSent)
			{
				ExceptionLogger.LogException(new CRMException("The email confirmation was not sent."));
			}

			return emailSent;
		}

		private async Task<bool> SendNewEmailConfirmationNotification(ApplicationUser appUser, string primaryEmail)
		{
			if (string.IsNullOrWhiteSpace(primaryEmail))
			{
				ExceptionLogger.LogException(new CRMException("The new primaryEmail was empty!"));
				return false;
			}

			appUser.Contexts = await _authorizationBL.GetApplicationUserContextsAsync(appUser.IdAppUser);
			appUser.CurrentContext = appUser.Contexts.FirstOrDefault(ctx => ctx.IsDefault);
			appUser.Website = await GetAccountWebsiteInfoAsync(appUser.CurrentContext?.IdAccountGroup ?? -1,
				appUser.CurrentContext?.IdAccount ?? -1);

			var userToken = GetEncryptedLoginToken(appUser);
			var renderData = new Dictionary<string, object>
			{
				{ "Message", new { appUser.Email } },
				{ "name", $"{appUser.FirstName} {appUser.LastName}" },
				{ "primaryEmail", $"{primaryEmail}" },
				{
					"emailConfirmationUrl",
					$"https://{appUser.Website.VelocityWebsiteUrl}/new_email_confirmation/{userToken}"
				}
			};

			var notificationData = new JSSerializer().Serialize(renderData);

			var emailSent = await AddEmailNotificationAsync(appUser.CurrentContext?.IdAppUserContext ?? -1,
				(int)NotificationType.NewEmailConfirmationNotification, notificationData);

			if (!emailSent)
			{
				ExceptionLogger.LogException(new CRMException("The new email confirmation was not sent."));
			}

			return emailSent;
		}

		public async Task<bool> SendDataLinkNotCompletedNotification(ApplicationUser appUser)
		{
			appUser.Contexts = await _authorizationBL.GetApplicationUserContextsAsync(appUser.IdAppUser);
			appUser.CurrentContext = appUser.Contexts.FirstOrDefault(ctx => ctx.IsDefault);
			appUser.Website = await GetAccountWebsiteInfoAsync(appUser.CurrentContext?.IdAccountGroup ?? -1,
				appUser.CurrentContext?.IdAccount ?? -1);

			var userToken = GetEncryptedLoginToken(appUser);
			var renderData = new Dictionary<string, object>
			{
				{ "Message", new { appUser.Email } },
				{ "name", $"{appUser.FirstName} {appUser.LastName}" },
				{
					"dataLinkNotCompletedUrl",
					$"https://{appUser.Website.VelocityWebsiteUrl}/data_link_not_completed/{userToken}"
				}
			};

			var notificationData = new JSSerializer().Serialize(renderData);

			var emailSent = await AddEmailNotificationAsync(appUser.CurrentContext?.IdAppUserContext ?? -1,
				(int)NotificationType.DataLinkNotCompletedNotification, notificationData);

			if (!emailSent)
			{
				ExceptionLogger.LogException(new CRMException(
					"The email with the data link not completed url was not sent."));
			}

			return emailSent;
		}

		public async Task<bool> CloseDataLinkModal(int idAppUser, bool closeDataLinkModal = true)
			=> await _accountDAL.CloseDataLinkModal(idAppUser, closeDataLinkModal);

		public async Task<bool> UpdateDataLinkForRegisteredUser(int idAppUser, string idAgent, int idAccountGroup,
			int idAccount)
			=> await _accountDAL.UpdateDataLinkForRegisteredUser(idAppUser, idAgent, idAccountGroup, idAccount);

		public async Task<bool> IsDataLinkCompletedAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _accountDAL.IsDataLinkCompletedAsync(user.IdAppUser);
		}

		public async Task<bool> CheckIfUserEmailIsAvailableAsync(string email)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idWebsite = user?.Website?.IdWebsite ?? await _websiteSettingsBL.GetIdWebsiteByDomainAsync();

			return await _accountDAL.CheckIfUserEmailIsAvailableAsync(email, idWebsite);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="token"></param>
		/// <returns></returns>
		public async Task<string> GetAuthTokenFromEmailTokenAsync(string token)
			=> await _accountDAL.GetAuthTokenFromEmailTokenAsync(token);

		public async Task<bool> UpdatePasswordAsync(string password)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _accountDAL.UpdatePasswordAsync(user.IdAppUser, _md5Hasher.GetHash(password)) > 0;
		}

		public async Task<bool> AddUserSessionAsync(int idAppUser, string sessionId, 
			string sessionKey, string sessionValue)
			=> await _accountDAL.AddUserSessionAsync(idAppUser, sessionId, sessionKey, sessionValue) > 0;

		public async Task<string> GetUserSessionAsync(int idAppUser, string sessionId)
			=> await _accountDAL.GetUserSessionAsync(idAppUser, sessionId);

		public async Task<bool> IsValidLinkFromMarketingEmailAsync(string encodedKey)
		{
			if (string.IsNullOrWhiteSpace(encodedKey))
			{
				return false;
			}

			var email = await _accountDAL.GetEmailFromMarketingEmailLinkAsync(encodedKey);

			return !string.IsNullOrWhiteSpace(email) && email.Contains("@");
		}

		public async Task<string> GetNewAgentFromMarketingEmailLinkAsync(string emailFromMarketingEmail)
			=> string.IsNullOrWhiteSpace(emailFromMarketingEmail)
				? null
				: await _accountDAL.GetNewAgentFromMarketingEmailLinkAsync(emailFromMarketingEmail);

		public async Task<string> GetEmailFromMarketingEmailLinkAsync(string encodedKey)
			=> string.IsNullOrWhiteSpace(encodedKey)
				? string.Empty
				: await _accountDAL.GetEmailFromMarketingEmailLinkAsync(encodedKey);


		public async Task<bool> CreateNewAgentFromMarketingEmailLinkAsync(string email, string encodedKey)
			=> !string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(encodedKey) &&
			   await _accountDAL.CreateNewAgentFromMarketingEmailLinkAsync(email, encodedKey) > 0;
	}
}

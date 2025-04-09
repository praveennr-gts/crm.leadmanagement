using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.SSOUrlProvider;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.Common.Interceptors.Setup;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAccountBL
	{
		Task<ApplicationUser> GetApplicationUserInfoByTokenAsync(string token);

		Task<ApplicationUser> GetApplicationUserInfoByEmailAsync(string email);

		Task<ApplicationUser> GetApplicationUserInfoByUsernameAndPasswordAsync(string email, string password);

		Task<ApplicationUser> GetApplicationUserInfoByIdAppUserAsync(int idAppUserContext);

		Task SetCurrentContextData(ApplicationUser applicationUser, int idAppUserContext = 0);

		Task<Website> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);

		Task<Agent> GetAgentByIdAppUserContextAsync(int idAppUserContext);

		Task<Agent> GetAgentInfoByIdListingAndIdAppUserAsync(string idListing);

		bool IsAccountDataMatchedByCurrentContext(int idAccountGroup, int idAccount, string idAgents);

		Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext);

		Task<bool> CanLoginAsAsync(int idAppUser);

		Task<bool> UpdateApplicationUserAsync(string email = null, string password = null, string facebookUrl = null,
			string twitterUrl = null, string idNotificationPreference = null, string linkedInUrl = null,
			string realtorProfileUrl = null, string authenticationToken = null, bool? googleSyncEnabled = null,
			bool? exchangeSyncEnabled = null, bool? exchangeServerSyncEnabled = null, string exchangeServerEmail = null,
			string exchangeServerLogin = null, string exchangeServerPassword = null, string exchangeServer = null,
			string leadRoutingEnabled = null, string instagramUrl = null, string primaryEmail = null,
			string primaryPhone = null, string secondaryPhone = null, int? primaryPhoneType = null,
			int? secondaryPhoneType = null, string websiteName = null, string profileImageUrl = null,
			string profileRoundelImageUrl = null, decimal? salesGoal = null, decimal? rentalsGoal = null,
			double? salesCommissionGoal = null, double? rentalsCommissionGoal = null, bool followUpSMS = false,
			bool followUpEmail = false, bool followUpCalendar = false, bool includeMyListingInDailyQuickLook = false,
			bool authorizeLogInAs = false, bool? exchangeAutoSyncEnabled = null, string agentTitle = null,
			string agentLogo = null, string bio = null, string address1 = null, string address2 = null,
			string country = null, string state = null, string city = null, string neighborhood = null,
			string zip = null, string secondaryEmail = null, IList<ProfileVideo> videos = null,
			IList<ServiceArea> serviceAreas = null, IList<Testimonial> testimonials = null, IList<Press> press = null,
			string youtubeUrl = null, string vimeoUrl = null, string pinterestUrl = null, int? utcOffsetMinutes = null,
			bool isMainUpdate = false, string stripeCustomerId = null, string stripeDefaultPaymentMethodId = null);

		Task<bool> UpdateExchangeSyncInfoAsync(ApplicationUser currentUser, OAuthSyncResponse obj,
			bool exchangeAutoSyncEnabled);

		Task<bool> UpdateExchangeSyncInfoAsync(string authenticationToken, string exchangeSyncAccessToken,
			int expiresIn, string exchangeSyncRefreshToken = null);

		Task<bool> UpdateExchangeSyncInfoAsync(string authenticationToken, bool exchangeAutoSyncEnabled,
			bool exchangeSyncEnabled);

		Task<bool> UpdateGoogleSyncInfoAsync(ApplicationUser currentUser, OAuthSyncResponse obj);

		Task<bool> SetHelpVisibility(bool confluenceHelpEnabled);

		Task<SalesPipeline> GetSalesPipelineInfoAsync(DateTime startDate, DateTime endDate);

		Task<RentalsPipeline> GetRentalsPipelineInfoAsync(DateTime startDate, DateTime endDate);

		Task<IEnumerable<ApplicationUser>> GetApplicationUsersByIdsAsync(IEnumerable<int> idAppUsers);

		Task<Tuple<IEnumerable<Agent>, int>> GetAgentsByTeamAsync(string idTeam, string searchTerm, int? maxNoOfAgents);

		Task<IEnumerable<Agent>> GetAgentsByTeamLeaderAsync(string searchTerm, int maxNoOfAgents);

		Task<Tuple<IEnumerable<Agent>, int>> GetAgentsByAccountDataAsync(int idAccount, string searchTerm,
			int? maxNoOfAgents);

		Task<Tuple<IEnumerable<Agent>, int>> GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(int idAccount,
			string idAgent, string searchTerm, int maxNoOfAgents);

		Task<Tuple<IEnumerable<Agent>, int>> GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(int idAccount,
			string searchTerm, int maxNoOfAgents);

		Task<IEnumerable<EnterListingsAgent>> GetAgentsBySearchTermAsync(string searchTerm, int count,
			bool includeAgentsWithoutUserAccounts);

		Task<IEnumerable<Agent>> GetCompanyAgentsBySearchTermAsync(string searchTerm, int count,
			bool includeAgentsWithoutUserAccounts);

		Task<IEnumerable<Agent>> GetAgentsByIdRegionAsync(int idRegion, string searchTerm, int count);

		Task<IEnumerable<Agent>> GetAgentsByIdRoleAsync(int idRole, string searchTerm, int count);

		Task<IEnumerable<Agent>> GetAgentsDetailsByIdsAsync(IEnumerable<StringValue> idAgents);

		Task<Dictionary<string, string>> GetBulkAgentEmailByIdAgentAsync(List<string> idAgents);

		Task<string> GetAgentEmailByIdAgentAsync(string idAgent);

		Task<IEnumerable<Agent>> GetAgentsForReportFilterAsync(string searchTerm, int count);

		Task<Tuple<IEnumerable<Agent>, int>> GetDEClearingCenterUsersAsync(string searchTerm, int? maxNoOfAgents);

		Task<Tuple<IEnumerable<Agent>, int>> GetDECityRealtyUsersAsync(string searchTerm, int? maxNoOfAgents);

		Task<Tuple<IEnumerable<Agent>, int>> GetDECityRealtyAndClearingCenterUsersAsync(string searchTerm,
			int? maxNoOfAgents);

		Task<IEnumerable<Agent>> GetTeamMembersByIdAppUserForListingsAsync();

		bool IsValidExchangeServerAccount(string server, string login, string password, string ewsDefaultUrl);

		Task<IEnumerable<Region>> GetRegionsAsync();

		Task<IEnumerable<Role>> GetUserRolesAsync();

		Task<Tuple<IEnumerable<User>, int>> GetUsersAsync(int? recordsFrom, int? recordsTo, string searchTerm,
			int? idRole, int? idUserStatus, int? idCompany, int? idOffice, string orderBy, bool? orderAscending);

		Task<IEnumerable<Office>> GetOfficesForReassignAsync(int? idRegion = null);

		Task<AppUser> UpdateAppUserSync(int idAppUserPassed, bool active, string password, bool sendNotification);

		Task<bool> UpdateBulkUserStatusAsync(IEnumerable<IntValue> idAppUsers, bool activate);

		Task<bool> AddEmailNotificationAsync(int idAppUserContext, int idNotificationType, string notificationData,
			string comments = "");

		string GetLoginFromEmailUrl(ApplicationUser appUser);

		string GetAuthTokenFromEncryptedToken(string token);

		int? GetIdAppUserFromEncryptedToken(string token);

		bool IsExpiredAuthTokenFromLoginEmail(string token);

		Task<IEnumerable<Region>> GetRegionsBySearchTermAsync(string searchTerm, int resultCount);

		Task<IEnumerable<Office>> GetOfficesBySearchTermAsync(string searchTerm, int resultCount, int? idRegion);

		Task<IEnumerable<Role>> GetRolesBySearchTermAsync(string searchTerm, int resultCount);

		Task<string> GetEmailFromResetTokenAsync(string resetPasswordToken);

		Task<ResetTokenStatus> IsValidLinkFromEmailResetTokenAsync(string token);

		Task<KeyValuePair<bool, string>> SendForgotPasswordNotificationAsync(string requestHostUrl, string email);

		Task<string> GetTempAuthTokenFromDBAsync(int idAppUserPassed);

		Task<Dictionary<string, object>> GetRenderContextAsync();

		Task<SSOCredentials> GetSSOLoginCredentialsAsync(SSOProvider ssoProvider);

		Task<Agent> GetAgentByIdMLSOrEmailAsync(string idMLS, string email);

		Task<bool> SendEmailConfirmationNotification(ApplicationUser appUser, ConfigPaymentType idPaymentType = null);

		Task<bool> SendDataLinkNotCompletedNotification(ApplicationUser appUser);

		Task<bool> CloseDataLinkModal(int idAppUser, bool closeDataLinkModal = true);

		Task<bool> UpdateDataLinkForRegisteredUser(int idAppUser, string idAgent,
			int idAccountGroup, int idAccount);

		Task<bool> IsDataLinkCompletedAsync();

		Task<bool> CheckIfUserEmailIsAvailableAsync(string email);

		Task<string> GetAuthTokenFromEmailTokenAsync(string token);

		Task<bool> UpdatePasswordAsync(string password);

		Task<bool> AddUserSessionAsync(int idAppUser, string sessionId, string sessionKey, string sessionValue);

		Task<string> GetUserSessionAsync(int idAppUser, string sessionId);

		Task<bool> IsValidLinkFromMarketingEmailAsync(string encodedKey);

		Task<string> GetNewAgentFromMarketingEmailLinkAsync(string emailFromMarketingEmail);

		Task<string> GetEmailFromMarketingEmailLinkAsync(string encodedKey);

		Task<bool> CreateNewAgentFromMarketingEmailLinkAsync(string email, string encodedKey);

		Task<bool> SendUserConfirmationEmail(int idAppUserContext, string username, string userEmail,
			string userPassword, bool isSignUp = true, string templateHeaderLogo = "", string hostName = "");

	}
}

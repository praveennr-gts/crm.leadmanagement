using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.SSOUrlProvider;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;

namespace Gabriels.CRM.DataAccessLayerContracts.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAccountDAL
	{
		Task<ApplicationUserInfo> GetApplicationUserInfoByTokenAsync(string token);

		Task<ApplicationUserInfo> GetApplicationUserInfoByExternalTokenAsync(string externalToken);
		
		Task<ApplicationUserInfo> GetApplicationUserInfoByEmailAsync(string email, int? idWebsite = null);

		Task<ApplicationUserInfo> GetApplicationUserInfoByUsernameAndPasswordAsync(string email, string password);

		Task<ApplicationUserInfo> GetApplicationUserInfoByIdAppUserAsync(int idAppUser);

		Task<WebsiteInfo> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);

		Task<AgentInfo> GetAgentByIdAppUserContextAsync(int idAppUserContext);

		Task<AgentInfo> GetAgentInfoByIdListingAndIdAppUserAsync(string idListing, int idAppUser);

		Task<AgentInfo> GetAgentByAgentEmailAsync(string email);

		Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext);

		Task<bool> CanLoginAsAsync(int currentIdAppUser, int idAppUser);

		Task<int> UpdateApplicationUserAsync(string email = null, string password = null, string facebookUrl = null, string twitterUrl = null,
			string idNotificationPreference = null, string linkedInUrl = null, string realtorProfileUrl = null, string authenticationToken = null,
			bool? googleSyncEnabled = null, string googleSyncAccessToken = null, string googleSyncExpirationDate = null,
			string googleSyncRefreshToken = null, bool? exchangeSyncEnabled = null, string exchangeSyncAccessToken = null,
			string exchangeSyncExpirationDate = null, string exchangeSyncRefreshToken = null, bool? exchangeServerSyncEnabled = null,
			string exchangeServerEmail = null, string exchangeServerLogin = null, string exchangeServerPassword = null,
			string exchangeServer = null, string leadRoutingEnabled = null, string instagramUrl = null, 
			string primaryEmail = null, string primaryPhone = null, string secondaryPhone = null, int? primaryPhoneType = null, int? secondaryPhoneType = null, string websiteName = null,
			string profileImageUrl = null, string profileRoundelImageUrl = null, decimal? salesGoal = null, decimal? rentalsGoal = null,
			double? salesCommissionGoal = null, double? rentalsCommissionGoal = null, bool followUpSMS = false, bool followUpEmail = false,
			bool followUpCalendar = false, bool includeMyListingInDailyQuickLook = false, bool authorizeLogInAs = false,
			string googleSyncEnabledStartDate = null, bool? exchangeAutoSyncEnabled = null,
			string agentTitle = null, string agentLogo = null, string bio = null, string address1 = null, string address2 = null, string country = null,
			string state = null, string city = null, string neighborhood = null, string zip = null, string secondaryEmail = null, IList<ProfileVideoInfo> videosInfo = null,
			IList<ServiceAreaInfo> serviceAreasInfo = null, IList<TestimonialInfo> testimonialsInfo = null, IList<PressInfo> pressInfo = null,
			string youtubeUrl = null, string vimeoUrl = null, string pinterestUrl = null, int? utcOffsetMinutes = null, int? idWebsite = null, bool isMainUpdate = false,
			string stripeCustomerId = null, string stripeDefaultPaymentMethodId = null);

		Task SetHelpVisibility(int idAppUser, bool confluenceHelpEnabled);

		Task<SalesPipelineInfo> GetSalesPipelineInfoAsync(int idAppUserContext, DateTime startDate, DateTime endDate);

		Task<RentalsPipelineInfo> GetRentalsPipelineInfoAsync(int idAppUserContext, DateTime startDate, DateTime endDate);

		Task<IEnumerable<ApplicationUserInfo>> GetApplicationUsersByIdsAsync(IEnumerable<IntValueInfo> idAppUsers);

		Task<IEnumerable<AgentInfo>> GetApplicationUsersByIdAgentsAsync(IList<string> idAgents);

		Task<Tuple<IEnumerable<AgentInfo>, int>> GetAgentsByTeamAsync(string idTeam, string searchTerm, int? maxNoOfAgents);

		Task<IEnumerable<AgentInfo>> GetAgentsByTeamLeaderAsync(int idAppUserContext, string searchTerm, int maxNoOfAgents);

		Task<Tuple<IEnumerable<AgentInfo>, int>> GetAgentsByAccountDataAsync(int idAccount, int idAccountGroup, int idAppUserContext, string searchTerm, int? maxNoOfAgents);

		Task<Tuple<IEnumerable<AgentInfo>, int>> GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(int idAccount, string idAgent, int idAccountGroup, int idAppUserContext, string searchTerm, int maxNoOfAgents);

		Task<Tuple<IEnumerable<AgentInfo>, int>> GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(int idAccount, int idAccountGroup, int idAppUserContext, string searchTerm, int maxNoOfAgents);

		Task<IEnumerable<EnterListingsAgentInfo>> GetAgentsBySearchTermAsync(int idAppUserContext, string searchTerm, int count, bool includeAgentsWithoutUserAccounts);

		Task<IEnumerable<AgentInfo>> GetCompanyAgentsBySearchTermAsync(int idAppUserContext, string searchTerm, int count, bool includeAgentsWithoutUserAccounts);

		Task<IEnumerable<AgentInfo>> GetAgentsByIdRegionAsync(int idAppUserContext, int idRegion, string searchTerm, int count);

		Task<IEnumerable<AgentInfo>> GetAgentsByIdRoleAsync(int idAppUserContext, int idRole, string searchTerm, int count);

		Task<IEnumerable<AgentInfo>> GetAgentsForReportFilterAsync(int idAppUserContext, string searchTerm, int count);

		Task<IEnumerable<AgentInfo>> GetAgentsDetailsByIdsAsync(int idWebsite, IEnumerable<StringValueInfo> idAgents);

		Task<Tuple<IEnumerable<AgentInfo>, int>> GetDEClearingCenterUsersAsync(int idAppUserContext, string searchTerm, int? maxNoOfAgents);

		Task<Tuple<IEnumerable<AgentInfo>, int>> GetDECityRealtyUsersAsync(int idAppUserContext, string searchTerm, int? maxNoOfAgents);

		Task<Tuple<IEnumerable<AgentInfo>, int>> GetDECityRealtyAndClearingCenterUsersAsync(int idAppUserContext, string searchTerm, int? maxNoOfAgents);

		Task<IEnumerable<AgentInfo>> GetDEConsultants(int idAppUserContext);

		Task<IEnumerable<AgentInfo>> GetDECityRealtyConsultantsAndManagers(int idAppUserContext);

		Task<IEnumerable<AgentInfo>> GetTeamMembersThatAllowContactsByTeamLeadAsync(int idAppUserContext);

		Task<IEnumerable<AgentInfo>> GetTeamMembersByIdAppUserForListingsAsync(int idAppUserContext);

		Task<IEnumerable<RegionInfo>> GetRegionsAsync(int idWebsite);

		Task<IEnumerable<RoleInfo>> GetUserRolesAsync(int idAppUserContext);

		Task<Tuple<IEnumerable<UserInfo>, int>> GetUsersAsync(int idAppUserContext,
																int? recordsFrom,
																int? recordsTo,
																string searchTerm,
																int? idRole,
																int? idUserStatus,
																int? idCompany,
																int? idOffice,
																string orderBy,
																bool? orderAscending);

		Task<IEnumerable<OfficeInfo>> GetOfficesForReassignAsync(int idAppUserContext, int? idRegion);
		
		Task<AppUserInfo> UpdateAppUserSync(int loggedIdAppUserContext, int idAppUserPassed, bool active, string password);

		Task<int> UpdateBulkUserStatusAsync(int loggedIdAppUserContext, IEnumerable<IntValueInfo> idAppUsers, bool activate);

		Task<int> AddEmailNotification(int idAppUserContext, int idNotificationType, string notificationData, string comments);

		Task<IEnumerable<RegionInfo>> GetRegionsBySearchTermAsync(int idWebsite, string searchTerm, int resultCount);

		Task<IEnumerable<OfficeInfo>> GetOfficesBySearchTermAsync(int idWebsite, string searchTerm, int resultCount, int? idRegion, int? idAppUserContext);

		Task<IEnumerable<RoleInfo>> GetRolesBySearchTermAsync(int idWebsite, string searchTerm, int resultCount);

		Task<string> GetEmailFromLinkAsync(string token);

		Task AddTokenRequestAsync(string email, string token, string requestType);
		Task<string> GetTempAuthenticationTokenAsync(int idAppUserPassed, string authenticationToken);
		Task<IDictionary<string, object>> GetRenderContextAsync(int idAppUserContext);
		Task<SSOCredentialsInfo> GetSSOLoginCredentialsAsync(int ssoProvider, string authenticationToken);
		
		Task<AgentInfo> GetAgentByIdMLSOrEmailAsync(string idMLS, string email);

		Task<bool> CloseDataLinkModal(int idAppUser, bool closeDataLinkModal);

		Task<bool> UpdateDataLinkForRegisteredUser(int idAppUser, string idAgent, 
			int idAccountGroup, int idAccount);

		Task<bool> IsDataLinkCompletedAsync(int idAppUser);

		Task<bool> CheckIfUserEmailIsAvailableAsync(string email);

		Task<string> GetAuthTokenFromEmailTokenAsync(string token);

		Task<int> UpdatePasswordAsync(int idAppUser, string password);

        Task<int> AddUserSessionAsync(int idAppUser, string sessionId, string sessionKey, string sessionValue);

		Task<string> GetUserSessionAsync(int idAppUser, string sessionId);

		Task<IEnumerable<string>> GTSUserLoginAsync(string email, string password, string domain = null);
        Task<IEnumerable<string>> GTSUserForgotPasswordAsync(string email, string domain = null);
    }
}

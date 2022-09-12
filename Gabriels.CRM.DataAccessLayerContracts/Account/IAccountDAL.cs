using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.SSOUrlProvider;

namespace Gabriels.CRM.DataAccessLayerContracts.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAccountDAL
	{
		Task<ApplicationUserInfo> GetApplicationUserInfoByTokenAsync(string token);

		Task<ApplicationUserInfo> GetApplicationUserInfoByExternalTokenAsync(string externalToken);
		
		Task<ApplicationUserInfo> GetApplicationUserInfoByEmailAsync(string email);

		Task<ApplicationUserInfo> GetApplicationUserInfoByUsernameAndPasswordAsync(string email, string password);

		Task<ApplicationUserInfo> GetApplicationUserInfoByIdAppUserAsync(int idAppUser);

		Task<WebsiteInfo> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);

		Task<AgentInfo> GetAgentByIdAppUserContextAsync(int idAppUserContext);

		Task<AgentInfo> GetAgentInfoByIdListingAndIdAppUserAsync(string idListing, int idAppUser);

		Task<AgentInfo> GetAgentByAgentEmailAsync(string email);

		Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext);

		Task<bool> CanLoginAsAsync(int currentIdAppUser, int idAppUser);

		Task<int> UpdateApplicationUserAsync(string email, string password, string facebookUrl, string twitterUrl,
			string idNotificationPreference, string linkedInUrl, string realtorProfileUrl, string authenticationToken,
			bool? googleSyncEnabled, string googleSyncAccessToken, string googleSyncExpirationDate,
			string googleSyncRefreshToken, bool? exchangeSyncEnabled, string exchangeSyncAccessToken,
			string exchangeSyncExpirationDate, string exchangeSyncRefreshToken, bool? exchangeServerSyncEnabled,
			string exchangeServerEmail, string exchangeServerLogin, string exchangeServerPassword,
			string exchangeServer, string leadRoutingEnabled, string instagramUrl, 
			string primaryEmail, string primaryPhone, string secondaryPhone, int? primaryPhoneType, int? secondaryPhoneType, string websiteName,
			string profileImageUrl, string profileRoundelImageUrl, decimal? salesGoal, decimal? rentalsGoal,
			double? salesCommissionGoal, double? rentalsCommissionGoal, bool followUpSMS, bool followUpEmail,
			bool followUpCalendar, bool includeMyListingInDailyQuickLook, bool authorizeLogInAs,
			string googleSyncEnabledStartDate, bool? exchangeFolderEnabled,
			string agentTitle, string agentLogo, string bio, string address1, string address2, string country,
			string state, string city, string neighborhood, string zip, string secondaryEmail, IList<ProfileVideoInfo> videosInfo,
			IList<ServiceAreaInfo> serviceAreasInfo, IList<TestimonialInfo> testimonialsInfo, IList<PressInfo> pressInfo,
			string youtubeUrl, string vimeoUrl, string pinterestUrl, int? utcOffsetMinutes, int? idWebsite, bool isUpdateProfile);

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

		Task<IEnumerable<AgentInfo>> GetAgentsBySearchTermAsync(int idAppUserContext, string searchTerm, int count, bool includeAgentsWithoutUserAccounts);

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

		Task<IEnumerable<OfficeInfo>> GetOfficesBySearchTermAsync(int idWebsite, string searchTerm, int resultCount, int? idRegion);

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
	}
}

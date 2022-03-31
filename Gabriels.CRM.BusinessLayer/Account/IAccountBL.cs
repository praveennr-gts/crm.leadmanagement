using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.SSOUrlProvider;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.Common.Interceptors.Setup;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Agent = Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool.Agent;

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

		Task<Entities.Account.Agent> GetAgentByIdAppUserContextAsync(int idAppUserContext);

		Task<Entities.Account.Agent> GetAgentInfoByIdListingAndIdAppUserAsync(string idListing);

		bool IsAccountDataMatchedByCurrentContext(int idAccountGroup, int idAccount, string idAgents);

		Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext);

		Task<bool> CanLoginAsAsync(int idAppUser);

		Task<bool> UpdateApplicationUserAsync(string email = null, string password = null, string facebookUrl = null,
			string twitterUrl = null, string idNotificationPreference = null, string linkedInUrl = null,
			string realtorProfileUrl = null, string authenticationToken = null, bool? googleSyncEnabled = null,
			string googleSyncAccessToken = null, string googleSyncExpirationDate = null,
			string googleSyncRefreshToken = null, bool? exchangeSyncEnabled = null,
			string exchangeSyncAccessToken = null, string exchangeSyncExpirationDate = null,
			string exchangeSyncRefreshToken = null, bool? exchangeServerSyncEnabled = null,
			string exchangeServerEmail = null, string exchangeServerLogin = null, string exchangeServerPassword = null,
			string exchangeServer = null, string leadRoutingEnabled = null, string instagramUrl = null,
			string primaryEmail = null, string primaryPhone = null, string mobilePhone = null, string websiteName = null,
			string profileImageUrl = null, string profileRoundelImageUrl = null, decimal? salesGoal = null,
			decimal? rentalsGoal = null, double? salesCommissionGoal = null, double? rentalsCommissionGoal = null,
			bool followUpSMS = false, bool followUpEmail = false, bool followUpCalendar = false,
			bool includeMyListingInDailyQuickLook = false, bool authorizeLogInAs = false,
			string googleSyncEnabledStartDate = null, bool? exchangeAutoSyncEnabled = null,
			string agentTitle = "", string agentLogo = "", string bio = "", string address1 = "", string address2 = "",
			string country = "", string state = "", string city = "", string neighborhood = "", string zip = "",
			string officePhone = "", string homePhone = "", string fax = "", string secondaryEmail = "",
			IList<ProfileVideo> videos = null, string youtubeUrl = "", string vimeoUrl = "", string pinterestUrl = "", int? utcOffsetMinutes = null);

		Task<bool> SetHelpVisibility(bool confluenceHelpEnabled);

		Task<SalesPipeline> GetSalesPipelineInfoAsync(DateTime startDate, DateTime endDate);

		Task<RentalsPipeline> GetRentalsPipelineInfoAsync(DateTime startDate, DateTime endDate);

		Task<IEnumerable<ApplicationUser>> GetApplicationUsersByIdsAsync(IEnumerable<int> idAppUsers);

		Task<Tuple<IEnumerable<Entities.Account.Agent>, int>> GetAgentsByTeamAsync(string idTeam, string searchTerm, int? maxNoOfAgents);
		Task<IEnumerable<Entities.Account.Agent>> GetAgentsByTeamLeaderAsync(string searchTerm, int maxNoOfAgents);

		Task<Tuple<IEnumerable<Entities.Account.Agent>, int>> GetAgentsByAccountDataAsync(int idAccount, string searchTerm,
			int? maxNoOfAgents);

		Task<Tuple<IEnumerable<Entities.Account.Agent>, int>> GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(int idAccount,
			string idAgent, string searchTerm, int maxNoOfAgents);

		Task<Tuple<IEnumerable<Entities.Account.Agent>, int>> GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(int idAccount,
			string searchTerm, int maxNoOfAgents);

		Task<IEnumerable<Entities.Account.Agent>> GetAgentsBySearchTermAsync(string searchTerm, int count, bool includeAgentsWithoutUserAccounts);

		Task<IEnumerable<Entities.Account.Agent>> GetCompanyAgentsBySearchTermAsync(string searchTerm, int count, bool includeAgentsWithoutUserAccounts);

		Task<IEnumerable<Entities.Account.Agent>> GetAgentsByIdRegionAsync(int idRegion, string searchTerm, int count);

		Task<IEnumerable<Entities.Account.Agent>> GetAgentsByIdRoleAsync(int idRole, string searchTerm, int count);

		Task<IEnumerable<Entities.Account.Agent>> GetAgentsDetailsByIdsAsync(IEnumerable<StringValue> idAgents);

		Task<Dictionary<string, string>> GetBulkAgentEmailByIdAgentAsync(List<string> idAgents);

		Task<string> GetAgentEmailByIdAgentAsync(string idAgent);

		Task<IEnumerable<Entities.Account.Agent>> GetAgentsForReportFilterAsync(string searchTerm, int count);

		Task<Tuple<IEnumerable<Entities.Account.Agent>, int>> GetDEClearingCenterUsersAsync(string searchTerm, int? maxNoOfAgents);

		Task<Tuple<IEnumerable<Entities.Account.Agent>, int>> GetDECityRealtyUsersAsync(string searchTerm, int? maxNoOfAgents);

		Task<Tuple<IEnumerable<Entities.Account.Agent>, int>> GetDECityRealtyAndClearingCenterUsersAsync(string searchTerm,
			int? maxNoOfAgents);

		Task<IEnumerable<Entities.Account.Agent>> GetTeamMembersByIdAppUserForListingsAsync();

		bool IsValidExchangeServerAccount(string server, string login, string password, string ewsDefaultUrl);

		Task<IEnumerable<Region>> GetRegionsAsync();

		Task<IEnumerable<Role>> GetUserRolesAsync();

		Task<Tuple<IEnumerable<User>, int>> GetUsersAsync(int? recordsFrom,
			int? recordsTo,
			string searchTerm,
			int? idRole,
			int? idUserStatus,
			int? idCompany,
			int? idOffice,
			string orderBy,
			bool? orderAscending);

		Task<IEnumerable<Office>> GetOfficesForReassignAsync(int? idRegion = null);

		Task<AppUser> UpdateAppUserSync(int idAppUserPassed, bool active, string password, bool sendNotification);

		Task<bool> UpdateBulkUserStatusAsync(IEnumerable<IntValue> idAppUsers, bool activate);

		string GetLoginFromEmailUrl(ApplicationUser appUser);

		string GetAuthenticationTokenFromEncryptedToken(string token);

		int? GetIdAppUserFromEncryptedToken(string token);

		bool IsValidLoginFromEmailToken(string token);

		Task<IEnumerable<Region>> GetRegionsBySearchTermAsync(string searchTerm, int resultCount);

		Task<IEnumerable<Office>> GetOfficesBySearchTermAsync(string searchTerm, int resultCount, int? idRegion);

		Task<IEnumerable<Role>> GetRolesBySearchTermAsync(string searchTerm, int resultCount);

		Task<string> GetEmailFromResetLinkAsync(string resetPasswordToken);

		Task<bool> IsValidLinkFromEmailAsync(string token);

		Task<KeyValuePair<bool, string>> SendForgotPasswordNotificationAsync(string requestHostUrl, string email);
		Task<string> GetTempAuthenticationTokenAsync(int idAppUserPassed);
		Task<Dictionary<string, object>> GetRenderContextAsync();
		Task<SSOCredentials> GetSSOLoginCredentialsAsync(SSOProvider ssoProvider);
		
		Task<Entities.Account.Agent> GetAgentByIdMLSOrEmailAsync(string idMLS, string email);

		Task<bool> SendEmailConfirmationNotification(ApplicationUser appUser, ConfigPaymentType idPaymentType = null);

		Task<bool> SendDataLinkNotCompletedNotification(ApplicationUser appUser);

		Task<bool> CloseDataLinkModal(ApplicationUser appUser, bool closeDataLinkModal = true);

		Task<string> GetAppUserPrimaryServiceArea(ApplicationUser appUser);

		Task<bool> UpdateAppUserPrimaryServiceArea(ApplicationUser appUser, string primaryServiceArea);

		Task<bool> UpdateDataLinkForRegisteredUser(int idAppUser, string idAgent, 
			int idAccountGroup, int idAccount);

		Agent PopulateAdminToolAgent(ApplicationUser appUser);
	}
}
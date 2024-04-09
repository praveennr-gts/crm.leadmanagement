using Dapper;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.SSOUrlProvider;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;

namespace Gabriels.CRM.DataAccessLayer.Account
{
	class AccountDAL : BaseDataAccessLayer, IAccountDAL
	{
		private readonly IWebsiteSettingsDAL _websiteSettingsDAL;

		public AccountDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IWebsiteSettingsDAL websiteSettingsDAL)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
			_websiteSettingsDAL = websiteSettingsDAL;
		}

		public async Task<ApplicationUserInfo> GetApplicationUserInfoByTokenAsync(string token)
		{
			return await QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_GetAppUser",
				new {AuthenticationToken = token, IdWebsite = await _websiteSettingsDAL.GetIdWebsiteByDomainAsync()});
		}

		public async Task<ApplicationUserInfo> GetApplicationUserInfoByExternalTokenAsync(string externalToken)
		{
			return await QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_GetAppUserByExternalToken",
				new {AuthenticationToken = externalToken});
		}

		public async Task<ApplicationUserInfo> GetApplicationUserInfoByEmailAsync(string email, int? idWebsite = null)
		{
			return await QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_GetAppUserByEmail", new {email,
                IdWebsite = idWebsite == null ? await _websiteSettingsDAL.GetIdWebsiteByDomainAsync() : idWebsite});
		}

		public async Task<ApplicationUserInfo> GetApplicationUserInfoByUsernameAndPasswordAsync(string email, string password)
		{
			return await QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_GetAppUser", new { email, password, IdWebsite = await _websiteSettingsDAL.GetIdWebsiteByDomainAsync()});
		}

		public async Task<ApplicationUserInfo> GetApplicationUserInfoByIdAppUserAsync(int idAppUser)
		{
			ApplicationUserInfo result;

			const string sql = "usp_CRM_GetAppUserDetails";
			var parameters = new { idAppUser };

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;

				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, CommandType.StoredProcedure))
					{
						result = (await resultSets.ReadAsync<ApplicationUserInfo>()).FirstOrDefault();
						if (!resultSets.IsConsumed && result != null)
						{
							result.RegionalIdClientsForListings = await resultSets.ReadAsync<IntValueInfo>();
						}
						if (!resultSets.IsConsumed && result != null)
						{
							result.ProfileVideos = (await resultSets.ReadAsync<ProfileVideoInfo>()).ToList();
							result.Testimonials = (await resultSets.ReadAsync<TestimonialInfo>()).ToList();
							result.Press = (await resultSets.ReadAsync<PressInfo>()).ToList();
							result.ServiceAreas = (await resultSets.ReadAsync<ServiceAreaInfo>()).ToList();
						}
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
			}

			return result;
		}

		public async Task<WebsiteInfo> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount)
		{
			return await QueryFirstOrDefaultAsync<WebsiteInfo>("usp_CRM_GetAccountWebsite", new { idAccountGroup, idAccount });
		}

		public async Task<AgentInfo> GetAgentByIdAppUserContextAsync(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<AgentInfo>("usp_Utility_GetAgentByIdAppUserContext", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<AgentInfo> GetAgentInfoByIdListingAndIdAppUserAsync(string idListing, int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<AgentInfo>("usp_Utility_GetAgentInfoByIdListingAndIdAppUser", new { IdListing = idListing, IdAppUserContext = idAppUserContext });
		}

		public async Task<AgentInfo> GetAgentByAgentEmailAsync(string email)
		{
			return await QueryFirstOrDefaultAsync<AgentInfo>("usp_Utility_GetIdAgentbyAgentEmail",
				new {AgentEmail = email});
		}

		public async Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext)
		{
			await ExecuteAsync("usp_CRM_UpdateApplicationUserInfoContext", new { idAppUser, idAppUserContext });
		}

		public async Task<bool> CanLoginAsAsync(int currentIdAppUser, int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CanLoginAs", new { CurrentIdAppUser = currentIdAppUser, IdAppUser = idAppUser });
		}

		public async Task<int> UpdateApplicationUserAsync(string email = null, string password = null, string facebookUrl = null,
			string twitterUrl = null, string idNotificationPreference = null, string linkedInUrl = null, string realtorProfileUrl = null,
			string authenticationToken = null, bool? googleSyncEnabled = null, string googleSyncAccessToken = null,
			string googleSyncExpirationDate = null, string googleSyncRefreshToken = null, bool? exchangeSyncEnabled = null,
			string exchangeSyncAccessToken = null, string exchangeSyncExpirationDate = null, string exchangeSyncRefreshToken = null,
			bool? exchangeServerSyncEnabled = null, string exchangeServerEmail = null, string exchangeServerLogin = null,
			string exchangeServerPassword = null, string exchangeServer = null, string leadRoutingEnabled = null, string instagramUrl = null,
			string primaryEmail = null, string primaryPhone = null, string secondaryPhone = null, int? primaryPhoneType = null, int? secondaryPhoneType = null, string websiteName = null,
			string profileImageUrl = null, string profileRoundelImageUrl = null, decimal? salesGoal = null, decimal? rentalsGoal = null,
			double? salesCommissionGoal = null, double? rentalsCommissionGoal = null, bool followUpSMS = false, bool followUpEmail = false,
			bool followUpCalendar = false, bool includeMyListingInDailyQuickLook = false, bool authorizeLogInAs = false,
			string googleSyncEnabledStartDate = null, bool? exchangeAutoSyncEnabled = null,
			string agentTitle = null, string agentLogo = null, string bio = null, string address1 = null, string address2 = null, string country = null,
			string state = null, string city = null, string neighborhood = null, string zip = null, string secondaryEmail = null, IList<ProfileVideoInfo> videosInfo = null,
			IList<ServiceAreaInfo> serviceAreasInfo = null, IList<TestimonialInfo> testimonialsInfo = null, IList<PressInfo> pressInfo = null,
			string youtubeUrl = null, string vimeoUrl = null, string pinterestUrl = null, int? utcOffsetMinutes = null, int? idWebsite = null, bool isMainUpdate = false,
			string stripeCustomerId = null, string stripeDefaultPaymentMethodId = null)
		{
			try
			{
				return await ExecuteAsync("usp_CRM_UpdateAppUser", new
				{
					Email = email,
					Password = password,
					FacebookUrl = facebookUrl,
					TwitterUrl = twitterUrl,
					IdNotificationPreference = idNotificationPreference,
					LinkedInUrl = linkedInUrl,
					AuthenticationToken = authenticationToken,

					GoogleSyncEnabled = googleSyncEnabled,
					GoogleSyncAccessToken = googleSyncAccessToken,
					GoogleSyncExpirationDate = googleSyncExpirationDate,
					GoogleSyncRefreshToken = googleSyncRefreshToken,
					GoogleSyncEnabledStartDate = googleSyncEnabledStartDate,

					ExchangeSyncEnabled = exchangeSyncEnabled,
					ExchangeAutoSyncEnabled = exchangeAutoSyncEnabled,
					ExchangeSyncAccessToken = exchangeSyncAccessToken,
					ExchangeSyncExpirationDate = exchangeSyncExpirationDate,
					ExchangeSyncRefreshToken = exchangeSyncRefreshToken,

					ExchangeServerSyncEnabled = exchangeServerSyncEnabled,
					ExchangeServerEmail = exchangeServerEmail,
					ExchangeServerLogin = exchangeServerLogin,
					ExchangeServerPassword = exchangeServerPassword,
					ExchangeServer = exchangeServer,

					LeadRoutingEnabled = leadRoutingEnabled,
					InstagramUrl = instagramUrl,

					PrimaryEmail = primaryEmail,
					PrimaryPhone = primaryPhone,
					SecondaryPhone = secondaryPhone,
					PrimaryPhoneType = primaryPhoneType,
					SecondaryPhoneType = secondaryPhoneType,
					WebsiteName = websiteName,

					RealtorProfileUrl = realtorProfileUrl,
					ProfileImageUrl = profileImageUrl,
					ProfileRoundelImageUrl = profileRoundelImageUrl,
					SalesGoal = salesGoal,
					RentalsGoal = rentalsGoal,
					SalesCommissionGoal = salesCommissionGoal,
					RentalsCommissionGoal = rentalsCommissionGoal,
					FollowUpSMS = followUpSMS,
					FollowUpEmail = followUpEmail,
					FollowUpCalendar = followUpCalendar,
					IncludeMyListingInDailyQuickLook = includeMyListingInDailyQuickLook,
					AuthorizeLogInAs = authorizeLogInAs,

					AgentTitle = agentTitle,
					AgentLogo = agentLogo,
					Bio = bio,
					Address1 = address1,
					Address2 = address2,
					Country = country,
					State = state,
					City = city,
					Neighborhood = neighborhood,
					Zip = zip,

					SecondaryEmail = secondaryEmail,

					ProfileVideos = (videosInfo ?? new List<ProfileVideoInfo>()).AsTableValuedParameter(
						TVPType.ProfileVideo, TVPColumnDefinition.ProfileVideoType),
					ServiceAreas = (serviceAreasInfo ?? new List<ServiceAreaInfo>()).AsTableValuedParameter(
						TVPType.ServiceArea, TVPColumnDefinition.ServiceAreaType),
					Testimonials = (testimonialsInfo ?? new List<TestimonialInfo>()).AsTableValuedParameter(
						TVPType.Testimonial, TVPColumnDefinition.TestimonialType),
					Press = (pressInfo ?? new List<PressInfo>()).AsTableValuedParameter(
						TVPType.Press, TVPColumnDefinition.PressType),
					YoutubeUrl = youtubeUrl,
					VimeoUrl = vimeoUrl,
					PinterestUrl = pinterestUrl,

					UTCOffsetMinutes = utcOffsetMinutes,
					IdWebsite = idWebsite,
					IsMainUpdate = isMainUpdate,
					StripeCustomerId = stripeCustomerId,
                    StripeDefaultPaymentMethodId = stripeDefaultPaymentMethodId,
                });
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex);
				throw;
			}
		}

		public async Task SetHelpVisibility(int idAppUser, bool confluenceHelpEnabled)
		{
			await ExecuteAsync("usp_CRM_UpdateAppUserConfluenceHelp", new
			{
				IdAppUser = idAppUser,
				ConfluenceHelpEnabled = confluenceHelpEnabled
			});
		}


		public async Task<SalesPipelineInfo> GetSalesPipelineInfoAsync(int idAppUserContext, DateTime startDate, DateTime endDate)
		{
			return await QueryFirstOrDefaultAsync<SalesPipelineInfo>("usp_CRM_GetSalesPipelineInfo", new { IdAppUserContext = idAppUserContext, StartDate = startDate, EndDate = endDate });
		}

		public async Task<RentalsPipelineInfo> GetRentalsPipelineInfoAsync(int idAppUserContext, DateTime startDate, DateTime endDate)
		{
			return await QueryFirstOrDefaultAsync<RentalsPipelineInfo>("usp_CRM_GetRentalsPipelineInfo", new { IdAppUserContext = idAppUserContext, StartDate = startDate, EndDate = endDate });
		}

		public async Task<IEnumerable<ApplicationUserInfo>> GetApplicationUsersByIdsAsync(IEnumerable<IntValueInfo> idAppUsers)
		{
			return await QueryAsync<ApplicationUserInfo>("usp_CRM_GetAppUsersByIds",
				new { IdAppUsers = (idAppUsers ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType) });
		}

		public async Task<IEnumerable<AgentInfo>> GetApplicationUsersByIdAgentsAsync(IList<string> idAgents)
		{
			if (idAgents == null || !idAgents.Any())
			{
				return Enumerable.Empty<AgentInfo>();
			}

			var ids = idAgents.ToList().ConvertAll(item => new StringValueInfo {Value = item})
				.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType);

			return await QueryAsync<AgentInfo>("usp_CRM_GetAppUsersByIdAgents", new {IdAgents = ids});
		}

		public async Task<Tuple<IEnumerable<AgentInfo>, int>> GetAgentsByTeamAsync(string idTeam, string searchTerm, int? maxNoOfAgents)
		{
			var resultSets = await QueryMultipleAsync<AgentInfo, int>("usp_CRM_GetAgentsByTeam", new { IdTeam = idTeam, SearchTerm = searchTerm, MaxNoOfAgents = maxNoOfAgents });

			return new Tuple<IEnumerable<AgentInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		public async Task<IEnumerable<AgentInfo>> GetAgentsByTeamLeaderAsync(int idAppUserContext, string searchTerm, int  maxNoOfAgents = 50)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetAgentsByTeamLeader",
				new { IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, MaxNoOfAgents = maxNoOfAgents });
		}

		public async Task<Tuple<IEnumerable<AgentInfo>, int>> GetAgentsByAccountDataAsync(int idAccount, int idAccountGroup, int idAppUserContext, string searchTerm, int? maxNoOfAgents)
		{
			var resultSets = await QueryMultipleAsync<AgentInfo, int>("usp_CRM_GetAgentsByAccountData", new { IdAccount = idAccount, IdAccountGroup = idAccountGroup, IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, MaxNoOfAgents = maxNoOfAgents });

			return new Tuple<IEnumerable<AgentInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		public async Task<Tuple<IEnumerable<AgentInfo>, int>> GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(int idAccount, string idAgent, int idAccountGroup, int idAppUserContext, string searchTerm, int maxNoOfAgents)
		{
			var resultSets = await QueryMultipleAsync<AgentInfo, int>("usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData", new { IdAccount = idAccount, IdAgent = idAgent, IdAccountGroup = idAccountGroup, IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, MaxNoOfAgents = maxNoOfAgents });

			return new Tuple<IEnumerable<AgentInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		public async Task<Tuple<IEnumerable<AgentInfo>, int>> GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(int idAccount, int idAccountGroup, int idAppUserContext, string searchTerm, int maxNoOfAgents)
		{
			var resultSets = await QueryMultipleAsync<AgentInfo, int>("usp_CRM_GetBrokerAgentsWithOrWithoutUserAccountsByAccountData", new { IdAccount = idAccount, IdAccountGroup = idAccountGroup, IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, MaxNoOfAgents = maxNoOfAgents });

			return new Tuple<IEnumerable<AgentInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		public async Task<IEnumerable<EnterListingsAgentInfo>> GetAgentsBySearchTermAsync(int idAppUserContext, string searchTerm, int count, bool includeAgentsWithoutUserAccounts)
		{
			return await QueryAsync<EnterListingsAgentInfo>("usp_CRM_GetAgentsBySearchTerm", new { IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, Count = count, IncludeAgentsWithoutUserAccounts = includeAgentsWithoutUserAccounts });
		}

		public async Task<IEnumerable<AgentInfo>> GetCompanyAgentsBySearchTermAsync(int idAppUserContext, string searchTerm, int count, bool includeAgentsWithoutUserAccounts)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetCompanyAgentsBySearchTerm", new { IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, Count = count, IncludeAgentsWithoutUserAccounts = includeAgentsWithoutUserAccounts });
		}

		public async Task<IEnumerable<AgentInfo>> GetAgentsByIdRegionAsync(int idAppUserContext, int idRegion, string searchTerm, int count)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetAgentsByIdRegion", new { IdAppUserContext = idAppUserContext, IdRegion = idRegion, SearchTerm = searchTerm, Count = count });
		}

		public async Task<IEnumerable<AgentInfo>> GetAgentsByIdRoleAsync(int idAppUserContext, int idRole, string searchTerm, int count)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetAgentsByRole", new { IdAppUserContext = idAppUserContext, IdRole = idRole, SearchTerm = searchTerm, Count = count });
		}

		public async Task<IEnumerable<AgentInfo>> GetAgentsDetailsByIdsAsync(int idWebsite,
			IEnumerable<StringValueInfo> idAgents)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetAgentsDetailsByIds",
				new
				{
					IdWebsite = idWebsite,
					IdAgents = (idAgents ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String,
						TVPColumnDefinition.StringType)
				});
		}

		public async Task<IEnumerable<AgentInfo>> GetAgentsForReportFilterAsync(int idAppUserContext, string searchTerm, int count)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetAgentsByIdAppUserContext", new { IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, Count = count });
		}

		public async Task<Tuple<IEnumerable<AgentInfo>, int>> GetDEClearingCenterUsersAsync(int idAppUserContext,
			string searchTerm, int? maxNoOfAgents)
		{
			var resultSets = await QueryMultipleAsync<AgentInfo, int>("usp_CRM_GetDEClearingCenterUsers",
				new {IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, MaxNoOfAgents = maxNoOfAgents});

			return new Tuple<IEnumerable<AgentInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		public async Task<Tuple<IEnumerable<AgentInfo>, int>> GetDECityRealtyUsersAsync(int idAppUserContext,
			string searchTerm, int? maxNoOfAgents)
		{
			var resultSets = await QueryMultipleAsync<AgentInfo, int>("usp_CRM_GetDECityRealtyUsers",
				new {IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, MaxNoOfAgents = maxNoOfAgents});

			return new Tuple<IEnumerable<AgentInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		public async Task<Tuple<IEnumerable<AgentInfo>, int>> GetDECityRealtyAndClearingCenterUsersAsync(int idAppUserContext, string searchTerm, int? maxNoOfAgents)
		{
			var resultSets = await QueryMultipleAsync<AgentInfo, int>("usp_CRM_GetDECityRealtyAndClearingCenterUsers", new { IdAppUserContext = idAppUserContext, SearchTerm = searchTerm, MaxNoOfAgents = maxNoOfAgents });

			return new Tuple<IEnumerable<AgentInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		public async Task<IEnumerable<AgentInfo>> GetDEConsultants(int idAppUserContext)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetDEConsultants", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<IEnumerable<AgentInfo>> GetDECityRealtyConsultantsAndManagers(int idAppUserContext)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetDECityRealtyConsultantsAndManagers", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<IEnumerable<AgentInfo>> GetTeamMembersThatAllowContactsByTeamLeadAsync(int idAppUserContext)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetTeamMembersThatAllowContactsByTeamLead", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<IEnumerable<AgentInfo>> GetTeamMembersByIdAppUserForListingsAsync(int idAppUserContext)
		{
			return await QueryAsync<AgentInfo>("usp_CRM_GetTeamMembersByIdAppUserForListings", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<IEnumerable<RegionInfo>> GetRegionsAsync(int idWebsite)
		{
			return await QueryAsync<RegionInfo>("usp_CRM_GetRegions", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<RoleInfo>> GetUserRolesAsync(int idAppUserContext)
		{
			return await QueryAsync<RoleInfo>("usp_CRM_GetAppUserRoles", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<Tuple<IEnumerable<UserInfo>, int>> GetUsersAsync(int idAppUserContext,
																			int? recordsFrom,
																			int? recordsTo,
																			string searchTerm,
																			int? idRole,
																			int? idUserStatus,
																			int? idCompany,
																			int? idOffice,
																			string orderBy,
																			bool? orderAscending)
		{
			var result = await QueryMultipleAsync<UserInfo, int>("usp_Admin_GetUsers", new
			{
				IdAppUserContext = idAppUserContext,
				RecordsFrom = recordsFrom ?? 1,
				RecordsTo = recordsTo ?? 10,
				SearchTerm = searchTerm,
				IdRole = idRole,
				IdUserStatus = idUserStatus,
				IdCompany = idCompany,
				IdOffice = idOffice,
				OrderBy = orderBy,
				OrderAscending = orderAscending
			});

			return new Tuple<IEnumerable<UserInfo>, int>(result.Item1, result.Item2.FirstOrDefault());
		}

		public async Task<IEnumerable<OfficeInfo>> GetOfficesForReassignAsync(int idAppUserContext, int? idRegion)
		{
			return await QueryAsync<OfficeInfo>("usp_CRM_GetClientOfficeForReassign", new { IdAppUserContext = idAppUserContext, IdRegion = idRegion });
		}

		public async Task<AppUserInfo> UpdateAppUserSync(int loggedIdAppUserContext, int idAppUserPassed, bool active,
			string password)
		{
			return await QueryFirstOrDefaultAsync<AppUserInfo>("usp_Admin_UpdateUser", new
			{
				LoggedIdAppUserContext = loggedIdAppUserContext,
				IdAppUser = idAppUserPassed,
				Password = password,
				Active = active ? "Y" : "N"
			});
		}

		public async Task<int> UpdateBulkUserStatusAsync(int loggedIdAppUserContext, IEnumerable<IntValueInfo> idAppUsers, bool activate)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_UpdateBulkUserStatus", new
			{
				LoggedIdAppUserContext = loggedIdAppUserContext,
				IdAppUsers = (idAppUsers ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int,
					TVPColumnDefinition.IntType),
				Activate = activate
			});
		}

		public async Task<int> AddEmailNotification(int idAppUserContext, int idNotificationType, string notificationData,
			string comments)
		{
			return await ExecuteAsync("usp_CRM_AddEmailNotification", new
			{
				IdNotificationType = idNotificationType,
				Comments = comments,
				IdAppUserContext = idAppUserContext,
				NotificationData = notificationData
			});
		}

		public async Task<IEnumerable<RegionInfo>> GetRegionsBySearchTermAsync(int idWebsite, string searchTerm, int resultCount)
		{
			return await QueryAsync<RegionInfo>("usp_CRM_GetRegionsBySearchTerm",
				new { IdWebsite = idWebsite, SearchTerm = searchTerm, ResultCount = resultCount});
		}

		public async Task<IEnumerable<OfficeInfo>> GetOfficesBySearchTermAsync(int idWebsite, string searchTerm, int resultCount, int? idRegion, int? idAppUserContext)
		{
			return await QueryAsync<OfficeInfo>("usp_CRM_GetOfficesBySearchTerm",
				new { IdWebsite = idWebsite, IdRegion = idRegion, SearchTerm = searchTerm, ResultCount = resultCount, IdAppUserContext = idAppUserContext });
		}

		public async Task<IEnumerable<RoleInfo>> GetRolesBySearchTermAsync(int idWebsite, string searchTerm, int resultCount)
		{
			return await QueryAsync<RoleInfo>("usp_CRM_GetUserRolesBySearchTerm",
				new { IdWebsite = idWebsite, SearchTerm = searchTerm, ResultCount = resultCount });
		}

		public async Task<string> GetEmailFromLinkAsync(string token)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetEmailFromTokenRequest", new {token});
		}

		public async Task AddTokenRequestAsync(string email, string token, string requestType)
		{
			await ExecuteAsync("usp_CRM_AddTokenRequest", new {email, token, requestType });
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

		public async Task<SSOCredentialsInfo> GetSSOLoginCredentialsAsync(int ssoProvider, string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<SSOCredentialsInfo>("usp_Utility_GetSSOMetaDataByAuthenticationToken", new
			{
				AuthenticationToken = authenticationToken,
				IdSSOProvider = ssoProvider
			});
		}

		public async Task<AgentInfo> GetAgentByIdMLSOrEmailAsync(string idMLS, string email)
		{
			return await QueryFirstOrDefaultAsync<AgentInfo>("usp_CRM_GetAgentByIdMLSOrEmail", new { IdMLS = idMLS, Email = email });
		}

		public async Task<bool> CloseDataLinkModal(int idAppUser, bool closeDataLinkModal)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_UpdateAppUser_CloseDataLinkModal", new
			{
				IdAppUser = idAppUser,
				CloseDataLinkModal = closeDataLinkModal
			});
		}

		public async Task<bool> UpdateDataLinkForRegisteredUser(int idAppUser, string idAgent, 
			int idAccountGroup, int idAccount)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_DataLinkForRegisteredUser", new
			{
				IdAppUser = idAppUser,
				IdAgent = idAgent,
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount
			});
		}

		public async Task<bool> IsDataLinkCompletedAsync(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_Check_DataLinkCompleted", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<bool> CheckIfUserEmailIsAvailableAsync(string email)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckIfEmailIsAvailable", new { email, IdWebsite = await _websiteSettingsDAL.GetIdWebsiteByDomainAsync() });
		}

		public async Task<string> GetAuthTokenFromEmailTokenAsync(string token)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetAppUserDetails_ByTemporaryLoginToken", new
			{
				Token = token
			});
		}

		public async Task<int> UpdatePasswordAsync(int idAppUser, string password)
		{
			return await ExecuteAsync("usp_CRM_UpdateAppUserPassword", new
			{
				IdAppUser = idAppUser,
				Password = password
			});
		}
        public async Task<int> AddUserSessionAsync(int idAppUser, string sessionId, string sessionKey, string sessionValue)
        {
            return await ExecuteAsync("usp_CRM_AddUserSession", new 
			{ 
				IdAppUser = idAppUser,
				SessionId = sessionId,
				SessionKey = sessionKey,
				SessionValue = sessionValue
			});
        }

        public async Task<string> GetUserSessionAsync(int idAppUser, string sessionId)
        {
            return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetUserSession ", new
            {
                IdAppUser = idAppUser,
                SessionId = sessionId,
            });
        }

        public async Task<IEnumerable<string>> GTSUserLoginAsync(string email, string password, string domain = null)
        {
            return await QueryAsync<string>("usp_CRM_GTSUser_Login", new
            {
                Email = email,
                Password = password,
				Domain = domain
            });
        }

        public async Task<IEnumerable<string>> GTSUserForgotPasswordAsync(string email, string domain = null)
        {
            return await QueryAsync<string>("usp_CRM_GTSUser_ForgotPassword", new
            {
                Email = email,                
                Domain = domain
            });
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class AccountBL : BaseBL, IAccountBL
	{
		private IAccountDAL accountDAL;

		static AccountBL()
		{
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.CreateMap<WebsiteInfo, Website>()
					.ForMember(dst => dst.WebsiteName, map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.WebsiteUrl)
																							? src.WebsiteUrl.Replace("www.", "").Replace(".com", "")
																							: null))
					.ForMember(dst => dst.WebsiteDisplayName, map => map.MapFrom(src => src.WebsiteName));


				cfg.CreateMap<ApplicationUserInfo, ApplicationUser>()
					.ForMember(dst => dst.GoogleSyncEnabled, map => map.MapFrom(src => src.GoogleSyncEnabled == "Y"))
					.ForMember(dst => dst.RecordType, map => map.MapFrom(src => (RecordType)src.RecordType))
					.ForMember(dst => dst.AppUserName, map => map.MapFrom(src => src.FirstName + " " + src.LastName))
					.ForMember(dst => dst.RestrictedViews, map => map.ResolveUsing(src => string.IsNullOrEmpty(src.RestrictedViews) ? new List<string>() : src.RestrictedViews.Split(',').ToList()))
					.ForMember(dst => dst.HeaderLogo, map => map.MapFrom(src => src.TemplateHeaderLogo))
					.ForMember(dst => dst.Token, map => map.MapFrom(src => src.AuthenticationToken))
					.ForMember(dst => dst.IdUser, map => map.ResolveUsing(src =>
					{
						switch ((RecordType)src.RecordType)
						{
							case RecordType.Agent:
								return src.IdRecord;
							case RecordType.Broker:
								return string.Format("{0}-{1}", src.IdAccount, "admin");
						}
						return string.Empty;
					}));

			});

			mapper = mapperConfiguration.CreateMapper();
		}
		public AccountBL(IAccountDAL accountDAL)
		{
			this.accountDAL = accountDAL;
		}

		public async Task<ApplicationUser> GetApplicationUserInfoAsync(string email, string password, string token)
		{
			var applicationUserInfo = await accountDAL.GetApplicationUserInfoAsync(email, password, token);

			var applicationUser = mapper.Map<ApplicationUser>(applicationUserInfo);

			applicationUser.UnparsedConfiguration = GetFeatureConfiguration(applicationUserInfo.IdAppUser, applicationUserInfo.FeatureConfiguration, applicationUserInfo.UserFeatures);

			applicationUser.Website = await GetAccountWebsiteInfoAsync(applicationUser.IdAccountGroup, applicationUser.IdAccount);

			if (applicationUser.Website == null) return null;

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

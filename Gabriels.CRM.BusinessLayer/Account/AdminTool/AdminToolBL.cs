using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.WebsiteSettings;
using Gabriels.CRM.Common.Web;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Agent = Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool.Agent;

namespace Gabriels.CRM.BusinessLayer.Account.AdminTool
{
	public class AdminToolBL : BaseBL, IAdminToolBL
	{
		public IWebRequester WebRequester { get; set; }

		public IWebsiteSettingsBL WebsiteSettingsBL { get; set; }

		public AdminToolBL(IWebRequester webRequester, IWebsiteSettingsBL websiteSettingsBL)
		{
			WebRequester = webRequester;
			WebsiteSettingsBL = websiteSettingsBL;
		}

		private static Agent PopulateAdminToolAgent(ApplicationUser appUser)
		{
			var atAgent = new Agent
			{
				IdAppUser = appUser.IdAppUser,
				IdAgent = appUser.CurrentContext.IdAgent,
				IdAccountGroup = appUser.CurrentContext.IdAccountGroup,
				IdAccount = appUser.CurrentContext.IdAccount,
				FirstName = appUser.FirstName,
				LastName = appUser.LastName,
				AgentTitle = appUser.AgentTitle,
				AgentProfile = appUser.AgentLogo,
				ProfilePhoto = appUser.ProfileImageUrl,
				AgentLogo = appUser.AgentLogo,
				ContactInfo = new ContactInfo
				{
					PrimaryEmail = appUser.PrimaryEmail,
					SecondaryEmail = appUser.SecondaryEmail,
					PrimaryPhone = appUser.PrimaryPhone,
					MobilePhone = appUser.MobilePhone,
					OfficePhone = appUser.OfficePhone
				},
				SocialMedia = new SocialMedia
				{
					Website = appUser.WebsiteName,
					Facebook = appUser.FacebookUrl,
					Twitter = appUser.TwitterUrl,
					LinkedIn = appUser.LinkedInUrl,
					Instagram = appUser.InstagramUrl,
					Youtube = appUser.YoutubeUrl,
					Vimeo = appUser.VimeoUrl,
					Pinterest = appUser.PinterestUrl,
					Realtor = appUser.RealtorProfileUrl
				},
				Address = new Address
				{
					Address1 = appUser.Address1,
					Address2 = appUser.Address2,
					City = appUser.City,
					Country = appUser.Country,
					Neighborhood = appUser.Neighborhood,
					PostalCode = appUser.Zip,
					State = appUser.State
				},
				SupercedeFlags = new SupercedeFlags
				{
					SupercedeAgentContact = false,
					SupercedeAgentInfo = false,
					SupercedeAgentProfile = false,
					SupercedeAgentVideos = false
				},
				Videos = new Video[appUser.ProfileVideos.Count]
			};

			var index = 0;
			foreach (var profileVideo in appUser.ProfileVideos)
			{
				atAgent.Videos[index++] = new Video
				{
					Language = profileVideo.IdLanguage == 1 ? "EN" : string.Empty,
					PreviewImage = profileVideo.PreviewImage,
					Title = profileVideo.Title,
					VideoUrl = profileVideo.VideoUrl
				};
			}

			return atAgent;
		}

		public async Task<Agent> CreateUserInAffinityAsync(string adminApiUrl, ApplicationUser appUser)
		{
			if (appUser == null)
			{
				return null;
			}

			var url = $"{adminApiUrl}/api/Agent?";
			var queryString = $"idAccountGroup={appUser.CurrentContext.IdAccountGroup}&idAccount={appUser.CurrentContext.IdAccount}&createAgentAccount=true";

			var adminToolAgent = PopulateAdminToolAgent(appUser);
			var postData = JsonConvert.SerializeObject(adminToolAgent);

			// bypass certificate errors since GTS is in control of the Admin API services
			ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

			var result = await WebRequester.PostAsync(url, queryString, postData);
			return string.IsNullOrWhiteSpace(result) ? null : JsonConvert.DeserializeObject<Agent>(result);
		}

		public async Task<Agent> TryGetUserFromAffinityAsync(string adminApiUrl, string email)
		{
			if (string.IsNullOrWhiteSpace(email))
			{
				return null;
			}

			var websiteInfo = await WebsiteSettingsBL.GetWebsiteSettingsAsync();

			var url = $"{adminApiUrl}/api/Agent/AgentByEmail?";
			var queryString = $"idAccountGroup={websiteInfo.IdAccountGroup}&agentEmail={email}";

			// bypass certificate errors since GTS is in control of the Admin API services
			ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

			var result = await WebRequester.GetAsync(url, queryString);
			return string.IsNullOrWhiteSpace(result) ? null : JsonConvert.DeserializeObject<Agent>(result);
		}

		public async Task<PremiumAgentWebsite> GetPremiumAgentWebsiteFromAffinityAsync(string adminApiUrl,
			int idAccountGroup, string idAgent)
		{
			if (idAccountGroup <= 0 || string.IsNullOrWhiteSpace(idAgent))
			{
				return null;
			}

			var websiteInfo = await WebsiteSettingsBL.GetWebsiteSettingsAsync();

			var url = $"{adminApiUrl}/api/PremiumAgentWebsite?";
			var queryString = $"idAccountGroup={websiteInfo.IdAccountGroup}&idDataAgent={idAgent}&target=slides&returnDefaultData=true";

			// bypass certificate errors since GTS is in control of the Admin API services
			ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

			var result = await WebRequester.GetAsync(url, queryString);
			return string.IsNullOrWhiteSpace(result)
				? null
				: JsonConvert.DeserializeObject<PremiumAgentWebsite>(result);
		}

		public async Task<NavigationLinks[]> GetDefaultNavigationDataLinksFromAffinityAsync(string adminApiUrl,
			int idAccountGroup, string idAgent)
		{
			if (idAccountGroup <= 0 || string.IsNullOrWhiteSpace(idAgent))
			{
				return null;
			}

			var websiteInfo = await WebsiteSettingsBL.GetWebsiteSettingsAsync();

			var url = $"{adminApiUrl}/api/PremiumAgentWebsite?";
			var queryString = $"idAccountGroup={websiteInfo.IdAccountGroup}&idDataAgent={idAgent}&target=links&returnDefaultData=true";

			// bypass certificate errors since GTS is in control of the Admin API services
			ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

			var result = await WebRequester.GetAsync(url, queryString);
			var premiumWebsiteAgent = !string.IsNullOrWhiteSpace(result)
				? JsonConvert.DeserializeObject<PremiumAgentWebsite>(result)
				: null;

			return premiumWebsiteAgent?.links ?? Array.Empty<NavigationLinks>();
		}

		public async Task<List<Country>> GetCountriesFromAffinityAsync(string adminApiUrl)
		{
			var websiteInfo = await WebsiteSettingsBL.GetWebsiteSettingsAsync();

			var url = $"{adminApiUrl}/api/Location?";
			var queryString = $"idAccountGroup={websiteInfo.IdAccountGroup}";

			// bypass certificate errors since GTS is in control of the Admin API services
			ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

			var result = await WebRequester.GetAsync(url, queryString);
			return string.IsNullOrWhiteSpace(result) ? null : JsonConvert.DeserializeObject<List<Country>>(result);
		}

		public async Task<string> GetMlsApprovalStatusAsync(string adminApiUrl, int idWebsite, int idMls)
		{
			var websiteInfo = await WebsiteSettingsBL.GetWebsiteSettingsAsync();

			var url = $"{adminApiUrl}/api/MLS/GetMLSByWebsiteId?";
			var queryString = $"idWebsite={idWebsite}&idMLS={idMls}";

			// bypass certificate errors since GTS is in control of the Admin API services
			ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

			var result = await WebRequester.GetAsync(url, queryString);

			var mlsResult = !string.IsNullOrWhiteSpace(result)
				? JsonConvert.DeserializeObject<List<MLSResult>>(result)
				: new List<MLSResult>();

			if (!mlsResult.Any())
			{
				return string.Empty;
			}

			var firstMls = mlsResult.FirstOrDefault();
			return !string.IsNullOrWhiteSpace(firstMls?.MLSApproval)
				? firstMls.MLSApproval
				: string.Empty;
		}
	}
}

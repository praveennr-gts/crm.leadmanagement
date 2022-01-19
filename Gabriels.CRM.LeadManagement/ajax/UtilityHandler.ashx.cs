using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using Gabriels.CRM.BusinessLayer.Templates;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for StatsHandler
	/// </summary>
	public class UtilityHandler : AjaxHandler
	{
		private const string CompleteBetaSiteCMSSetup = "CompleteBetaSiteCMSSetup";
		private const string CompleteBetaSiteSetup = "CompleteBetaSiteSetup";
		private const string ConfigureAdminSetup = "ConfigureAdminSetup";
		private const string GenerateIdWebsite = "GenerateIdWebsite";
		private const string EmailPdfBrochure = "EmailPdfBrochure";
		private const string ProcessPdfBrochure = "ProcessPdfBrochure";
		private const string SharePdfBrochure = "SharePdfBrochure";
		private const string TempStorePdfBrochure = "TempStorePdfBrochure";
		private const string PreviewEmailTemplate = "PreviewEmailTemplate";
		private const string ConvertToImageAndUpload = "ConvertToImageAndUpload";
		private const string PreviewGeneratedTemplate = "PreviewGeneratedTemplate";
		internal const string GenerateTemplate = "GenerateTemplate";
		private const string SendTestEmail = "SendTestEmail";
		private const string GetCampaignEmailById = "GetCampaignEmailById";
		private const string CheckDomainNames = "CheckDomainNames";
		internal const string PreviewListingAlertResults = "PreviewListingAlertResults";
		private const string GetCampaignSocialCounts = "GetCampaignSocialCounts";
		private const string SubmitMarketingRequest = "SubmitMarketingRequest";

		//TODO Mihai - finish this context
		private const string AffinityApiRequest = "AffinityApiRequest";

		public IContactsBL ContactsBL { get; set; }
		public IListingsBL ListingsBL { get; set; }
		public ITemplatesBL TemplatesBL { get; set; }

		/// <inheritdoc />
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			string postData;
			string url;

			switch (action)
			{

				//CompleteBetaSiteCMSSetup

				case CompleteBetaSiteCMSSetup:
				{
					postData = "idlead=" + ActionParameters.GetString("idlead");
					postData += "&siteUrl=" + ActionParameters.GetString("siteUrl");
					postData += "&idWebsite=" + ActionParameters.GetString("idWebsite");
					url = LeadManagementHelper.FileServiceUrl + "/completeBetaSiteCMSSetup";
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case CompleteBetaSiteSetup:
				{
					postData = "siteName=" + ActionParameters.GetString("siteName");
					postData += "&siteUrl=" + ActionParameters.GetString("siteUrl");
					postData += "&idlead=" + ActionParameters.GetString("idLead");
					postData += "&adminToolUrl=" + ActionParameters.GetString("AdminToolUrl");
					url = LeadManagementHelper.FileServiceUrl + "/completeBetaSiteSetup";
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case ConfigureAdminSetup:
				{
					postData = "idAccountGroup=" + ActionParameters.GetString("IdAccountGroup");
					postData += "&idWebsite=" + ActionParameters.GetString("idWebsite");
					postData += "&siteUrl=" + ActionParameters.GetString("siteUrl");
					postData += "&siteName=" + ActionParameters.GetString("siteName");
					postData += "&idlead=" + ActionParameters.GetString("IdLead");
					postData += "&adminGroupId=" + ActionParameters.GetString("AdminGroupId");
					postData += "&adminToolUrl=" + ActionParameters.GetString("AdminToolUrl");
					url = LeadManagementHelper.FileServiceUrl + "/configureAdminSetup";
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case GenerateIdWebsite:
				{
					postData = "websiteName=" + ActionParameters.GetString("siteName");
					postData += "&pipelineGroup=" + ActionParameters.GetString("pipelineGroup");
					postData += "&idlead=" + ActionParameters.GetString("idlead");
					url = LeadManagementHelper.FileServiceUrl + "/generateIdWebsite";
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case EmailPdfBrochure:
				{
					postData = "content=" + ActionParameters.GetString("content");
					postData += "&title=" + ActionParameters.GetString("title");
					postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
					postData += "&to=" + ActionParameters.GetString("to");
					postData += "&cc=" + ActionParameters.GetString("cc");
					postData += "&body=" + ActionParameters.GetString("body");
					postData += "&subject=" +
								(!string.IsNullOrEmpty(ActionParameters.GetString("subject"))
									? HttpUtility.UrlEncode(ActionParameters.GetString("subject"))
									: string.Empty);
					url = LeadManagementHelper.FileServiceUrl + "/emailPdfBrochure";
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case ProcessPdfBrochure:
				{
					postData = "content=" + ActionParameters.GetString("content");
					postData += "&title=" + ActionParameters.GetString("title");
					postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
					url = LeadManagementHelper.FileServiceUrl + "/processPdfBrochure";
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case SharePdfBrochure:
				{
					postData = "content=" + ActionParameters.GetString("content");
					postData += "&title=" + ActionParameters.GetString("title");
					postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
					url = LeadManagementHelper.FileServiceUrl + "/sharePdfBrochure";
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case TempStorePdfBrochure:
				{
					postData = "content=" + ActionParameters.GetString("content");
					postData += "&title=" + ActionParameters.GetString("title");
					postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
					url = LeadManagementHelper.FileServiceUrl + "/tempStorePdfBrochure";
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case PreviewEmailTemplate:
				{
					var idContacts = ActionParameters.GetString("idcontacts");
					var idLead = ActionParameters.GetString("idlead");
					var idStatusGroups = ActionParameters.GetString("idstatusgroups");
					var idTagGroups = !string.IsNullOrEmpty(ActionParameters.GetString("idtaggroups"))
						? HttpUtility.UrlEncode(ActionParameters.GetString("idtaggroups"))
						: string.Empty;
					var idGroups = ActionParameters.GetString("idgroups");
					var idLeadTypeGroups = ActionParameters.GetString("idleadtypegroups");
					string idAgent = null;

					var idAgents = (List<StringValue>) LeadManagementHelper.Deserialize(
										ActionParameters.GetString("idagent", "[]"), typeof(List<StringValue>))
									?? new List<StringValue>();
					if (idAgents.Count > 0)
					{
						idAgent = string.Join(",", idAgents.Select(a => a.Value).ToArray());
					}

					var childContactsOnly = ActionParameters.Exists("childContactsOnly") &&
											ActionParameters.GetBool("childContactsOnly")
						? "Y"
						: "N";

					url = LeadManagementHelper.FileServiceUrl + "/previewDripTemplate";

					var idTemplate = ActionParameters.GetInt("idtemplate");
					var listingType = ActionParameters.GetInt("listingtype") == 0
						? 1
						: ActionParameters.GetInt("listingtype");
					var type = ActionParameters.GetInt("type");
					var bcc = ActionParameters.GetString("DefaultBCC");
					var cc = ActionParameters.GetString("DefaultCC");
					var from = ActionParameters.GetString("DefaultFrom");
					var subject = !string.IsNullOrEmpty(ActionParameters.GetString("subject"))
						? HttpUtility.UrlEncode(ActionParameters.GetString("subject"))
						: string.Empty;
					var body = !string.IsNullOrEmpty(ActionParameters.GetString("body"))
						? HttpUtility.UrlEncode(ActionParameters.GetString("body"))
						: string.Empty;
					var idListings = ActionParameters.GetString("idlistings");
					postData = "idcontacts=" + idContacts;
					if (!string.IsNullOrEmpty(idLead))
					{
						postData += "&idlead=" + idLead;
					}

					postData += "&idstatusgroups=" + idStatusGroups;
					postData += "&idgroups=" + idGroups;
					postData += "&idtaggroups=" + idTagGroups;
					postData += "&idleadtypegroups=" + idLeadTypeGroups;
					postData += "&idagent=" + idAgent;
					postData += "&childContactsOnly=" + childContactsOnly;
					postData += "&idtemplate=" + idTemplate;
					postData += "&type=" + type;
					postData += "&DefaultBCC=" + bcc;
					postData += "&DefaultCC=" + cc;
					postData += "&DefaultFrom=" + from;
					postData += "&Subject=" + subject;
					postData += "&idlistings=" + idListings;
					postData += "&listingtype=" + listingType;
					postData += "&body=" + body;

					return GetUtilityActionResult(currentUser, url, postData);
				}

				case ConvertToImageAndUpload:
				{
					Thread.Sleep(200000);
					url = LeadManagementHelper.FileServiceUrl + "/htmlToImage";

					var data = !string.IsNullOrEmpty(ActionParameters.GetString("data"))
						? HttpUtility.UrlEncode(ActionParameters.GetString("data"))
						: string.Empty;
					var width = !string.IsNullOrEmpty(ActionParameters.GetString("width"))
						? ActionParameters.GetString("width")
						: "600";

					postData = "width=" + width;
					postData += "&data=" + data;

					return GetUtilityActionResult(currentUser, url, postData);
				}

				case PreviewGeneratedTemplate:
				{
					var idListings = ActionParameters.GetString("idlistings");
					if (string.IsNullOrEmpty(idListings))
					{
						var listing = await ListingsBL.GetRandomListingAsync(currentUser.WebsiteAccountHierarchy);
						if (listing != null)
						{
							idListings = listing.IdListing;
						}
					}

					var sections = await TemplatesBL.GetEmailTemplateListingSectionAsync();
					var sectionData = sections.Select(
							section => section.Value + "=" + ActionParameters.GetString(section.Value))
						.ToArray();
					url = LeadManagementHelper.FileServiceUrl + "/previewGeneratedTemplate";
					//postData += "&OpenHouse=" + ActionParameters.GetString("OpenHouse"); - for each template section we create something like that...

					postData = "Template=" + ActionParameters.GetInt("Template");
					postData += "&idlistings=" + idListings;
					postData += "&" + string.Join("&", sectionData);

					return GetUtilityActionResult(currentUser, url, postData);
				}

				case GenerateTemplate:
				{
					var sections = await TemplatesBL.GetEmailTemplateListingSectionAsync();
					var sectionData = sections.Select(
							section => section.Value + "=" + ActionParameters.GetString(section.Value))
						.ToArray();
					url = LeadManagementHelper.FileServiceUrl + "/generateTemplate";
					postData = "Template=" + ActionParameters.GetInt("Template");
					postData += "&Name=" + ActionParameters.GetString("Name");
					postData += "&idlistings=" + ActionParameters.GetString("idlistings");
					postData += "&" + string.Join("&", sectionData);
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case SendTestEmail:
				{
					url = LeadManagementHelper.FileServiceUrl + "/sendTestEmail";
					var defaultFrom = !string.IsNullOrEmpty(ActionParameters.GetString("defaultFrom"))
						? ActionParameters.GetString("defaultFrom")
						: string.Empty;
					var body = !string.IsNullOrEmpty(ActionParameters.GetString("body"))
						? HttpUtility.UrlEncode(ActionParameters.GetString("body"))
						: string.Empty;
					var subject = !string.IsNullOrEmpty(ActionParameters.GetString("subject"))
						? HttpUtility.UrlEncode(ActionParameters.GetString("subject"))
						: string.Empty;

					postData = "&to=" + ActionParameters.GetString("to");
					postData += "&subject=" + subject;
					postData += "&defaultFrom=" + defaultFrom;
					postData += "&body=" + body;

					return GetUtilityActionResult(currentUser, url, postData);
				}

				case GetCampaignEmailById:
				{
					url = LeadManagementHelper.FileServiceUrl + "/viewCampaignEmailById";
					postData = "&IdCampaignEmail=" + ActionParameters.GetInt("IdCampaignEmail");
					postData += "&IdContact=" + ActionParameters.GetInt("IdContact");
					if (!string.IsNullOrEmpty(ActionParameters.GetString("IdLead")))
					{
						postData += "&idlead=" + ActionParameters.GetString("idlead");
					}

					return GetUtilityActionResult(currentUser, url, postData);
				}

				case CheckDomainNames:
				{
					url = LeadManagementHelper.FileServiceUrl + "/checkDomainNames";
					postData = "domainlist=" + ActionParameters.GetString("domainname");
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case PreviewListingAlertResults:
				{
					var filters = ActionParameters.GetString("filters");
					var idLead = ActionParameters.GetInt("idlead");
					var lead = await ContactsBL.GetContactByIdLeadAsync(idLead);
					var idContact = (lead != null) ? lead.IdContact.ToString() : string.Empty;
					//url = LeadManagementHelper.FileServiceUrl + "/previewListingAlertResults";
					url = "http://localhost:9441" + "/previewListingAlertResults";

					postData = "filters=" + HttpUtility.UrlEncode(filters);
					postData += "&idcontact=" + idContact;
					postData += "&idaccount=" + currentUser.CurrentContext.IdAccount.ToString();
					postData += "&idaccountgroup=" + currentUser.CurrentContext.IdAccountGroup.ToString();
					postData += "&idwebsite=" + currentUser.Website.IdWebsite.ToString();
					postData += "&websiteurl=" + currentUser.Website.WebsiteUrl;
					postData += "&idagent=" + currentUser.CurrentContext.IdAgent;

					return GetUtilityActionResult(currentUser, url, postData);
				}

				case GetCampaignSocialCounts:
				{
					var campaignPublicAccessToken = ActionParameters.GetString("campaignPublicAccessToken");
					url = LeadManagementHelper.FileServiceUrl + "/getCampaignSocialCounts";
					postData = "campaignPublicAccessToken=" + campaignPublicAccessToken;
					return GetUtilityActionResult(currentUser, url, postData);
				}

				case SubmitMarketingRequest:
				{
					var campaignPublicAccessToken = ActionParameters.GetString("campaignPublicAccessToken");
					url = LeadManagementHelper.FileServiceUrl + "/submitMarketingRequest";
					postData = "campaignPublicAccessToken=" + campaignPublicAccessToken;
					return GetUtilityActionResult(currentUser, url, postData);
				}

				//TODO Mihai - finish this context
				//case AffinityApiRequestGetAgentEmail:
				//{
				//	var agentEmail = ActionParameters.GetString("agentEmail");
				//	url = $"{LeadManagementHelper.AdminAPIUrl}/api/agent?";
				//	postData = "agentEmail=" + agentEmail;
				//	return GetUtilityActionResult(currentUser, url, postData);
				//}


				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}

		//TODO: remove it after confirming it's not used anymore
		//private string GetUtilityActionResultString(ApplicationUser currentUser, string url, string postData)
		//{
		//	var result = GetUtilityActionResult(currentUser, url, postData);
		//	return LeadManagementHelper.Serialize(result);
		//}

		private ProcessActionResult GetUtilityActionResult(ApplicationUser currentUser, string url, string postData)
		{
			var token = currentUser.Token;
			var idAppUser = currentUser.IdAppUser;
			postData += "&token=" + token;
			postData += "&IdAppUser=" + idAppUser;
			postData += "&IdAppUserContext=" + currentUser.CurrentContext.IdAppUserContext;

			var httpWReq = (HttpWebRequest) WebRequest.Create(url);
			httpWReq.Timeout = 300000;

			var data = Encoding.UTF8.GetBytes(postData);
			httpWReq.Method = "POST";
			httpWReq.ContentType = "application/x-www-form-urlencoded";
			httpWReq.ContentLength = data.Length;

			//bypass certificate errors as GTS is in control of the services
			httpWReq.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;

			try
			{
				using (var stream = httpWReq.GetRequestStream())
				{
					stream.Write(data, 0, data.Length);
				}

				var response = (HttpWebResponse) httpWReq.GetResponse();
				var streamTxt = response.GetResponseStream();

				if (streamTxt != null)
				{
					var responseString = new StreamReader(streamTxt).ReadToEnd();
					var result = (ProcessActionResult) LeadManagementHelper.Deserialize(
						responseString, typeof(ProcessActionResult));
					if (!result.Equals(default(ProcessActionResult)))
					{
						return result;
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"{url} for {postData}", ex));
				return new ProcessActionResult
				{
					Status = false,
					Message = "Error",
					Data = null
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "NoData",
				Data = null
			};
		}
	}
}
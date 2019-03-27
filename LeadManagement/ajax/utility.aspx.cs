using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using Gabriels.CRM.LeadManagement;
using System.Linq;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
	public class Utility : BaseAjaxPage
	{
		public IContactsBL ContactsBL { get; set; }

		protected override void OnLoad(EventArgs e)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				var currentUser = AuthenticationManager.CurrentUser;

				base.OnLoad(e);
				String returnValue = "";
				ProcessActionResult actionResult;
				string postData = "";
				string url = "";
				switch (Action)
				{
					//CompleteBetaSiteCMSSetup

					#region CompleteBetaSiteCMSSetup

					case PageAction.CompleteBetaSiteCMSSetup:
						postData = "idlead=" + ActionParameters.GetString("idlead");
						postData += "&siteUrl=" + ActionParameters.GetString("siteUrl");
						postData += "&idWebsite=" + ActionParameters.GetString("idWebsite");
						url = LeadManagementHelper.FileServiceUrl + "/completeBetaSiteCMSSetup";
						returnValue = GetUtilityActionResultString(currentUser, url, postData);
						break;

					#endregion

					#region CompleteBetaSiteSetup

					case PageAction.CompleteBetaSiteSetup:
						postData = "siteName=" + ActionParameters.GetString("siteName");
						postData += "&siteUrl=" + ActionParameters.GetString("siteUrl");
						postData += "&idlead=" + ActionParameters.GetString("idLead");
						postData += "&adminToolUrl=" + ActionParameters.GetString("AdminToolUrl");
						url = LeadManagementHelper.FileServiceUrl + "/completeBetaSiteSetup";
						returnValue = GetUtilityActionResultString(currentUser, url, postData);
						break;

					#endregion

					#region ConfigureAdminSetup

					case PageAction.ConfigureAdminSetup:
						postData = "idAccountGroup=" + ActionParameters.GetString("IdAccountGroup");
						postData += "&idWebsite=" + ActionParameters.GetString("idWebsite");
						postData += "&siteUrl=" + ActionParameters.GetString("siteUrl");
						postData += "&siteName=" + ActionParameters.GetString("siteName");
						postData += "&idlead=" + ActionParameters.GetString("IdLead");
						postData += "&adminGroupId=" + ActionParameters.GetString("AdminGroupId");
						postData += "&adminToolUrl=" + ActionParameters.GetString("AdminToolUrl");
						url = LeadManagementHelper.FileServiceUrl + "/configureAdminSetup";
						returnValue = GetUtilityActionResultString(currentUser, url, postData);
						break;

					#endregion

					#region GenerateIdWebsite

					case PageAction.GenerateIdWebsite:
						postData = "websiteName=" + ActionParameters.GetString("siteName");
						postData += "&pipelineGroup=" + ActionParameters.GetString("pipelineGroup");
						postData += "&idlead=" + ActionParameters.GetString("idlead");
						url = LeadManagementHelper.FileServiceUrl + "/generateIdWebsite";

						returnValue = GetUtilityActionResultString(currentUser, url, postData);
						break;

					#endregion

					#region emailPdfBrochure

					case PageAction.EmailPdfBrochure:
						postData = "content=" + ActionParameters.GetString("content");
						postData += "&title=" + ActionParameters.GetString("title");
						postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
						postData += "&to=" + ActionParameters.GetString("to");
						postData += "&cc=" + ActionParameters.GetString("cc");
						postData += "&body=" + ActionParameters.GetString("body");
						postData += "&subject=" +
									(!String.IsNullOrEmpty(ActionParameters.GetString("subject"))
										? HttpUtility.UrlEncode(ActionParameters.GetString("subject"))
										: "");
						url = LeadManagementHelper.FileServiceUrl + "/emailPdfBrochure";
						returnValue = GetUtilityActionResultString(currentUser, url, postData);
						break;

					#endregion

					#region processPdfBrochure

					case PageAction.ProcessPdfBrochure:
						postData = "content=" + ActionParameters.GetString("content");
						postData += "&title=" + ActionParameters.GetString("title");
						postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
						url = LeadManagementHelper.FileServiceUrl + "/processPdfBrochure";
						returnValue = GetUtilityActionResultString(currentUser, url, postData);
						break;

					#endregion

					#region sharePdfBrochure

					case PageAction.SharePdfBrochure:

						postData = "content=" + ActionParameters.GetString("content");
						postData += "&title=" + ActionParameters.GetString("title");
						postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
						url = LeadManagementHelper.FileServiceUrl + "/sharePdfBrochure";
						returnValue = GetUtilityActionResultString(currentUser, url, postData);
						break;

					#endregion

					#region sharePdfBrochure

					case PageAction.TempStorePdfBrochure:
						postData = "content=" + ActionParameters.GetString("content");
						postData += "&title=" + ActionParameters.GetString("title");
						postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
						url = LeadManagementHelper.FileServiceUrl + "/tempStorePdfBrochure";
						returnValue = GetUtilityActionResultString(currentUser, url, postData);
						break;

					#endregion

				
					#region PreviewEmailTemplate

					case PageAction.PreviewEmailTemplate:
						{
							String idcontacts = ActionParameters.GetString("idcontacts");
							String idlead = ActionParameters.GetString("idlead");
							String idstatusgroups = ActionParameters.GetString("idstatusgroups");
							String idtaggroups = !String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups"))
								? HttpUtility.UrlEncode(ActionParameters.GetString("idtaggroups"))
								: "";
							String idgroups = ActionParameters.GetString("idgroups");
							String idleadtypegroups = ActionParameters.GetString("idleadtypegroups");
							String idagent = null;

							var idagents =
								(List<StringValue>)
									LeadManagementHelper.Deserialize(ActionParameters.GetString("idagent", "[]"),
										typeof(List<StringValue>)) ?? new List<StringValue>();
							if (idagents.Count > 0)
							{
								idagent = String.Join(",", idagents.Select(a => a.Value).ToArray());
							}
							String childContactsOnly = ActionParameters.Exists("childContactsOnly") &&
														ActionParameters.GetBool("childContactsOnly")
								? "Y"
								: "N";

							url = LeadManagementHelper.FileServiceUrl + "/previewDripTemplate";

							int idtemplate = ActionParameters.GetInt("idtemplate");
							int listingtype = ActionParameters.GetInt("listingtype") == 0 ? 1 : ActionParameters.GetInt("listingtype");
							int type = ActionParameters.GetInt("type");
							string bcc = ActionParameters.GetString("DefaultBCC");
							string cc = ActionParameters.GetString("DefaultCC");
							string from = ActionParameters.GetString("DefaultFrom");
							string subject = !String.IsNullOrEmpty(ActionParameters.GetString("subject"))
								? HttpUtility.UrlEncode(ActionParameters.GetString("subject"))
								: "";
							string body = !String.IsNullOrEmpty(ActionParameters.GetString("body"))
								? HttpUtility.UrlEncode(ActionParameters.GetString("body"))
								: "";
							string idlistings = ActionParameters.GetString("idlistings");
							postData = "idcontacts=" + idcontacts;
							if (!String.IsNullOrEmpty(idlead))
							{
								postData += "&idlead=" + idlead;
							}
							postData += "&idstatusgroups=" + idstatusgroups;
							postData += "&idgroups=" + idgroups;
							postData += "&idtaggroups=" + idtaggroups;
							postData += "&idleadtypegroups=" + idleadtypegroups;
							postData += "&idagent=" + idagent;
							postData += "&childContactsOnly=" + childContactsOnly;
							postData += "&idtemplate=" + idtemplate;
							postData += "&type=" + type;
							postData += "&DefaultBCC=" + bcc;
							postData += "&DefaultCC=" + cc;
							postData += "&DefaultFrom=" + from;
							postData += "&Subject=" + subject;
							postData += "&idlistings=" + idlistings;
							postData += "&listingtype=" + listingtype;
							postData += "&body=" + body;

							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region ConvertToImageAndUpload - temp test remove after testing...

					case PageAction.ConvertToImageAndUpload:
						{
							Thread.Sleep(200000);
							url = LeadManagementHelper.FileServiceUrl + "/htmlToImage";


							string data = !String.IsNullOrEmpty(ActionParameters.GetString("data"))
								? HttpUtility.UrlEncode(ActionParameters.GetString("data"))
								: "";
							string width = !String.IsNullOrEmpty(ActionParameters.GetString("width"))
								? ActionParameters.GetString("width")
								: "600";

							postData = "width=" + width;
							postData += "&data=" + data;
							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region PreviewGeneratedTemplate

					case PageAction.PreviewGeneratedTemplate:
						{
							var idListings = ActionParameters.GetString("idlistings");
							if (string.IsNullOrEmpty(idListings))
							{
								var listing = Gabriels.CRM.LeadCore.Utilities.EndecaUtility.GetRandomRecord(PipelineType.ActiveListings, currentUser.Website.IdWebsite, RecordType.Listing, new List<string> { "IdListing" });
								if (listing != null && listing.Any())
								{
									idListings = listing.First().Value;
								}
							}

							List<TemplateListingSection> sections = TemplateController.GetEmailTemplateListingSection();
							string[] sectionData = sections.Select(S => S.Value + "=" + (S.Value.Equals("Listings") ? idListings : ActionParameters.GetString(S.Value))).ToArray();

							url = LeadManagementHelper.FileServiceUrl + "/previewGeneratedTemplate";

							postData = "Template=" + ActionParameters.GetInt("Template");
							postData += "&idlistings=" + idListings;
							postData += "&" + string.Join("&", sectionData);

							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region GenerateTemplate

					case PageAction.GenerateTemplate:
						{
							List<TemplateListingSection> sections = TemplateController.GetEmailTemplateListingSection();
							string[] sectionData =
								sections.Select(S => S.Value + "=" + ActionParameters.GetString(S.Value)).ToArray();

							url = LeadManagementHelper.FileServiceUrl + "/generateTemplate";
							postData = "Template=" + ActionParameters.GetInt("Template");
							postData += "&Name=" + ActionParameters.GetString("Name");
							postData += "&idlistings=" + ActionParameters.GetString("idlistings");
							postData += "&" + String.Join("&", sectionData);
							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region SendTestEmail

					case PageAction.SendTestEmail:
						{
							url = LeadManagementHelper.FileServiceUrl + "/sendTestEmail";
							string defaultFrom = !String.IsNullOrEmpty(ActionParameters.GetString("defaultFrom"))
								? ActionParameters.GetString("defaultFrom")
								: "";
							string body = !String.IsNullOrEmpty(ActionParameters.GetString("body"))
								? HttpUtility.UrlEncode(ActionParameters.GetString("body"))
								: "";
							string subject = !String.IsNullOrEmpty(ActionParameters.GetString("subject"))
								? HttpUtility.UrlEncode(ActionParameters.GetString("subject"))
								: "";
							postData = "&to=" + ActionParameters.GetString("to");
							postData += "&subject=" + subject;
							postData += "&defaultFrom=" + defaultFrom;
							postData += "&body=" + body;

							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region GetCampaignEmailById

					case PageAction.GetCampaignEmailById:
						{
							url = LeadManagementHelper.FileServiceUrl + "/viewCampaignEmailById";
							postData = "&IdCampaignEmail=" + ActionParameters.GetInt("IdCampaignEmail");
							postData += "&IdContact=" + ActionParameters.GetInt("IdContact");
							if (!String.IsNullOrEmpty(ActionParameters.GetString("IdLead")))
							{
								postData += "&idlead=" + ActionParameters.GetString("idlead");
							}
							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region CheckDomainNames

					case PageAction.CheckDomainNames:
						{
							url = LeadManagementHelper.FileServiceUrl + "/checkDomainNames";
							postData = "domainlist=" + ActionParameters.GetString("domainname");
							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region  PreviewListingAlertResults

					case PageAction.PreviewListingAlertResults:
						{
							String filters = ActionParameters.GetString("filters");
							int idlead = ActionParameters.GetInt("idlead");
							var lead = await ContactsBL.GetContactByIdLeadAsync(idlead);
							string idcontact = (lead != null) ? lead.IdContact.ToString() : "";
							//url = LeadManagementHelper.FileServiceUrl + "/previewListingAlertResults";
							url = "http://localhost:9441" + "/previewListingAlertResults";

							postData = "filters=" + HttpUtility.UrlEncode(filters);
							postData += "&idcontact=" + idcontact;
							postData += "&idaccount=" + currentUser.IdAccount.ToString();
							postData += "&idaccountgroup=" + currentUser.IdAccountGroup.ToString();
							postData += "&idwebsite=" + currentUser.Website.IdWebsite.ToString();
							postData += "&websiteurl=" + currentUser.Website.WebsiteUrl;
							postData += "&idagent=" + currentUser.IdAgent;

							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region  GetCampaignSocialCounts

					case PageAction.GetCampaignSocialCounts:
						{
							String campaignPublicAccessToken = ActionParameters.GetString("campaignPublicAccessToken");
							url = LeadManagementHelper.FileServiceUrl + "/getCampaignSocialCounts";
							postData = "campaignPublicAccessToken=" + campaignPublicAccessToken;
							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

					#endregion

					#region  SubmitMarketingRequest

					case PageAction.SubmitMarketingRequest:
						{
							String campaignPublicAccessToken = ActionParameters.GetString("campaignPublicAccessToken");
							url = LeadManagementHelper.FileServiceUrl + "/submitMarketingRequest";
							postData = "campaignPublicAccessToken=" + campaignPublicAccessToken;
							returnValue = GetUtilityActionResultString(currentUser, url, postData);
							break;
						}

						#endregion
				}

				if (!Response.IsClientConnected) return;
				// TODO: enable for loader testing and then remove it!
				// Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
				returnValue = returnValue.Trim();

				Response.Write(returnValue);
			}));
		}

		private ProcessActionResult GetUtilityActionResult(ApplicationUser currentUser, string URL, string PostData)
		{
			string token = currentUser.Token;
			int idAppUser = currentUser.IdAppUser;
			PostData += "&token=" + token;
			PostData += "&IdAppUser=" + idAppUser;

			HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(URL);
			httpWReq.Timeout = 300000;

			byte[] data = Encoding.UTF8.GetBytes(PostData);
			httpWReq.Method = "POST";
			httpWReq.ContentType = "application/x-www-form-urlencoded";
			httpWReq.ContentLength = data.Length;

			try
			{
				using (Stream stream = httpWReq.GetRequestStream())
				{
					stream.Write(data, 0, data.Length);
				}
				HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
				Stream streamTxt = response.GetResponseStream();

				if (streamTxt != null)
				{
					string responseString = new StreamReader(streamTxt).ReadToEnd();

					ProcessActionResult result =
						(ProcessActionResult)LeadManagementHelper.Deserialize(responseString, typeof(ProcessActionResult));
					if (!result.Equals(default(ProcessActionResult)))
					{
						return result;
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("{0} for {1}", URL, PostData), ex));
				return new ProcessActionResult { Status = false, Message = "Error", Data = null };
			}
			return new ProcessActionResult { Status = false, Message = "NoData", Data = null };
		}

		private string GetUtilityActionResultString(ApplicationUser currentUser, string URL, string PostData)
		{
			ProcessActionResult result = GetUtilityActionResult(currentUser, URL, PostData);
			return LeadManagementHelper.Serialize(result);
		}
	}
}
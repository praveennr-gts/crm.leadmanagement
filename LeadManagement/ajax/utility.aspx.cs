using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using Gabriels.CRM.LeadManagement;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
    public class utility : BaseAjaxPage
    {
        protected override void OnLoad(EventArgs e)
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
                    postData += "&subject=" + (!String.IsNullOrEmpty(ActionParameters.GetString("subject")) ? HttpUtility.UrlEncode(ActionParameters.GetString("subject")) : "");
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
                #region GetEmailRecipientsCount
                case PageAction.GetEmailRecipientsCount:
                    {
                        String contactType = ActionParameters.GetString("contactType");
                        String idcontacts = ActionParameters.GetString("idcontacts");
                        String idstatusgroups = ActionParameters.GetString("idstatusgroups");
                        String idtaggroups = !String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) ? HttpUtility.UrlEncode(ActionParameters.GetString("idtaggroups")) : "";
                        String idgroups = ActionParameters.GetString("idgroups");
                        String idleadtypegroups = ActionParameters.GetString("idleadtypegroups");
                        String idagent = ActionParameters.GetString("idagent");
                        String idlead = ActionParameters.GetString("idlead");
                        String childContactsOnly = ActionParameters.Exists("childContactsOnly") &&
                            ActionParameters.GetBool("childContactsOnly")? "Y" : "N" ;
                        url = LeadManagementHelper.FileServiceUrl + "/getEmailRecipientsCount";
                        
                            postData = "idcontacts=" + idcontacts;
                            postData += "&idstatusgroups=" + idstatusgroups;
                            postData += "&idgroups=" + idgroups;
                            postData += "&idtaggroups=" + idtaggroups;
                            postData += "&idleadtypegroups=" + idleadtypegroups;
                            postData += "&idagent=" + idagent;
                            postData += "&childContactsOnly=" + childContactsOnly;
                            if (!String.IsNullOrEmpty(idlead))
                            {
                                postData += "&idlead=" + idlead;
                            }

                        returnValue = GetUtilityActionResultString(currentUser, url, postData);
                        break;
                    }
                #endregion
                #region PreviewEmailTemplate
                case PageAction.PreviewEmailTemplate:
                    {

                        String idcontacts = ActionParameters.GetString("idcontacts");
                        String idlead = ActionParameters.GetString("idlead");
                        String idstatusgroups = ActionParameters.GetString("idstatusgroups");
                        String idtaggroups = !String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) ? HttpUtility.UrlEncode(ActionParameters.GetString("idtaggroups")) : "";
                        String idgroups = ActionParameters.GetString("idgroups");
                        String idleadtypegroups = ActionParameters.GetString("idleadtypegroups");
                        String idagent = ActionParameters.GetString("idagent");
                        String childContactsOnly = ActionParameters.Exists("childContactsOnly") &&
                            ActionParameters.GetBool("childContactsOnly") ? "Y" : "N";

                        url = LeadManagementHelper.FileServiceUrl + "/previewDripTemplate";

                        int idtemplate = ActionParameters.GetInt("idtemplate");
                        int listingtype = ActionParameters.GetInt("listingtype") == 0 ? 1 : ActionParameters.GetInt("listingtype");
                        int type = ActionParameters.GetInt("type");
                        string bcc = ActionParameters.GetString("DefaultBCC");
                        string cc = ActionParameters.GetString("DefaultCC");
                        string from = ActionParameters.GetString("DefaultFrom");
                        string subject = !String.IsNullOrEmpty(ActionParameters.GetString("subject")) ? HttpUtility.UrlEncode(ActionParameters.GetString("subject")) : "";
                        string body =!String.IsNullOrEmpty(ActionParameters.GetString("body")) ? HttpUtility.UrlEncode (ActionParameters.GetString("body")):"";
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

                        
                        string data = !String.IsNullOrEmpty(ActionParameters.GetString("data")) ? HttpUtility.UrlEncode(ActionParameters.GetString("data")) : "";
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

                        List<TemplateListingSection> sections = TemplateController.GetEmailTemplateListingSection();
                        string[] sectionData =
                            sections.Select(S => S.Value + "=" + ActionParameters.GetString(S.Value)).ToArray();
                        url = LeadManagementHelper.FileServiceUrl + "/previewGeneratedTemplate";
                        //postData += "&OpenHouse=" + ActionParameters.GetString("OpenHouse"); - for each template section we create something like that...
                        postData = "Template=" + ActionParameters.GetInt("Template");
                        postData += "&idlistings=" + ActionParameters.GetString("idlistings");
                        postData += "&" + String.Join("&", sectionData);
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
                        string body = !String.IsNullOrEmpty(ActionParameters.GetString("body")) ? HttpUtility.UrlEncode(ActionParameters.GetString("body")) : "";
                        string subject = !String.IsNullOrEmpty(ActionParameters.GetString("subject")) ? HttpUtility.UrlEncode(ActionParameters.GetString("subject")) : "";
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
                #region CreatePropertyDomain
                case PageAction.CreatePropertyDomain:
                    {
                        string idListing = ActionParameters.GetString("idlisting");
                        string domainName = ActionParameters.GetString("domainName");
                        string websiteUrl = currentUser.Website.WebsiteUrl + "/id/" + idListing;
                        if (!String.IsNullOrEmpty(idListing))
                        {
                            int idPropertyWebsite = ActionParameters.GetInt("IdPropertyWebsite") > 0 ?
                                ActionParameters.GetInt("IdPropertyWebsite") :
								ListingController.CreatePropertyWebsite(idListing, null);

                            if (idPropertyWebsite > 0)
                            {

                                try
                                {
                                    
                                    url = LeadManagementHelper.FileServiceUrl + "/createDomainName";
                                    postData = "domain=" + domainName;
                                    postData += "&url=" + websiteUrl;
                                    postData += "&redirectRecordType=URL301"; 
                                    postData += "&idpropertywebsite=" + idPropertyWebsite;

                                    ProcessActionResult result = GetUtilityActionResult(currentUser, url, postData);

									bool status = ListingController.UpdatePropertyWebsite(idPropertyWebsite, result.Status ? 1 : -1, "", result.Status? websiteUrl:"", null, "", "");

                                    string messageCreateDomain = "";
                                    if (result.Status)
                                    {
										ListingController.UpdatePropertyWebsite(idPropertyWebsite, 1, DomainName: domainName);
                                            
                                        messageCreateDomain = "CreateDedicatedDomainSuccess";
                                        returnValue =
                                            LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = ListingController.GetPropertyWebsite(idListing), Message = messageCreateDomain, Status = true } });
                                    }
                                    else
                                    {
                                        messageCreateDomain = String.Format("CreateDedicatedDomainError[{0}]",
                                                                            result.Message);
                                        returnValue =
                                            LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1), Message = messageCreateDomain, Status = false } });
                                    }

                                    

                                }
                                catch (Exception ex)
                                {
                                    ExceptionLogger.LogException(
                                        new CRMException(
                                            String.Format(
                                                "CRM GetHTTPResponse to generate Property Domain  IdListing[ {0} ] Error ",
                                                idListing), ex));
                                    returnValue =
                                        LeadManagementHelper.Serialize(new ProcessActionResult
                                        {
                                            Data = new { propertyWebsite = new PropertyWebsite(-1), Message = "Service Error Setting Up Website", Status = false }
                                        });
                                }
                            }

                        }
                        else
                            returnValue =
                                       LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1), Message = "IdListing is expected", Status = false } });

                        break;
                    }
                #endregion
    
                #region CreatePropertyWebsite
                case PageAction.CreatePropertyWebsite:
                    {

                        //create webrequest http://.../GeneratePropertyWebsite?IdListing=[IdListing]&recreate=1
                        //TODO: get the url base on a client
                        //----------------------------------------------------------------------------------------------------
                        // 1. call internal service to create property website url(gabriels domain)
                        // 2. if gabriels url is created -> if custom domain WAS requested call utility to CREATE (setDefault, setHosts)
                        // 3. RETURN Status=true if gabriels url is created
                        //    return Message="" if NO custom domain was requested
                        //    return custom domain create status in Message ... ="CreateDedicatedDomainSuccess" or ... ="CreateDedicatedDomainError[ErrorDetailsFromUtility]"
                        //    if custom domain WAS requested
                        //----------------------------------------------------------------------------------------------------

                        string idListing = ActionParameters.GetString("idlisting");
                        if (String.IsNullOrEmpty(idListing))
                        {
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = "IdListing is expected", Status = false });
                            break;
                        }
                        int listingType = ActionParameters.GetInt("listingtype"); //var ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
                        if (listingType == 4) //offline listing
                        {
                            idListing = idListing + "-offline";
                        }
                        else if (listingType == 3)
                        {
                            idListing = idListing + "-pocket";
                        }
                        else if (listingType == 2) //do we support the expired listings property website?
                        {
                            idListing = idListing + "-expired";
                        }
                        string propertyWebsiteUrl = UserController.GetPropertyWebsiteURL();
                        if (String.IsNullOrEmpty(propertyWebsiteUrl))
                        {
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = "Error retriving Property Website api url ", Status = false });
                            break;
                        }

                        PropertyWebsite siteData = ListingController.GetPropertyWebsite(idListing);
                        int idTemplate = ActionParameters.Exists("IdTemplate")
                                           ? ActionParameters.GetInt("IdTemplate")
                                           : -1;

                        int idPropertyWebsite = siteData.IdPropertyWebsite > 0 ?
                            siteData.IdPropertyWebsite :
							ListingController.CreatePropertyWebsite(idListing, idTemplate);

                        if (idPropertyWebsite <= 0)
                        {
                            returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = "Service Error Setting Up Website", Status = false });
                            break;
                        }
                       
                        string serviceurl = propertyWebsiteUrl + idListing;
                        int processStatus = siteData.ProcessStatus; 
                       
                        if (idTemplate > 0)
                        {
                            serviceurl += "&IdTemplate=" + idTemplate;
                        }

                        bool createDedicatedDomain = ActionParameters.GetBool("createDedicatedDomain");
                        string domainName = ActionParameters.GetString("domainName");
                       
                        bool createOrResetCustomDomain = ! (String.IsNullOrEmpty(domainName) && String.IsNullOrEmpty(siteData.DedicatedDomain));

                       
                        if (processStatus == 1) //already exists and no error status allow recreate...
                        {
                            serviceurl += "&recreate=1";
                        }
                       
                        HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(serviceurl);
                        httpWReq.Timeout = 300000;
                        httpWReq.Method = "GET";
                        try
                        {

                            HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
                            Stream streamTxt = response.GetResponseStream();

                            if (streamTxt != null)
                            {
                                string responseString = new StreamReader(streamTxt).ReadToEnd();
                                GenerateWebsiteStatusResponse obj = (GenerateWebsiteStatusResponse)LeadManagementHelper.Deserialize(responseString, typeof(GenerateWebsiteStatusResponse));
                                if (!obj.Equals(default(GenerateWebsiteStatusResponse)))
                                {
                                    bool status = ListingController.UpdatePropertyWebsite(idPropertyWebsite, obj.Status ? 1 : -1, responseString, obj.WebsiteUrl, null, obj.Username, obj.Password);
                                    bool createPropertyWebsiteStatus = status && obj.Status;
                                    string messageCreateDomain = "";

                                    //1. create property website with custom domain
                                    //2. create property webiste without custom domain

                                    //2. recreate property website with and without custom domain
                                    //3. recreate property webisite with new custom domain
                                                                        
                                    if (createPropertyWebsiteStatus && createOrResetCustomDomain)
                                    {
                                        //we will create when we dont have siteData.DedicatedDomain
                                        //or when we have domainName that is different from  siteData.DedicatedDomain  
                                        if (processStatus == 1 && String.IsNullOrEmpty(domainName))
                                        {
                                            url = LeadManagementHelper.FileServiceUrl + "/resetDomain";
                                            domainName = siteData.DedicatedDomain;
                                        }                                            
                                        else
                                            url = LeadManagementHelper.FileServiceUrl + "/createDomainName";

                                        postData = "domain=" + domainName;
                                        postData += "&url=" + obj.WebsiteUrl;

                                        postData += "&redirectRecordType=FRAME";
                                        postData += "&idpropertywebsite=" + idPropertyWebsite;

                                        ProcessActionResult result = GetUtilityActionResult(currentUser, url, postData);
                                        if (result.Status)
                                        {
											ListingController.UpdatePropertyWebsite(idPropertyWebsite, 1, DomainName: domainName);
                                            messageCreateDomain = "CreateDedicatedDomainSuccess";
                                        }
                                        else
                                        {
                                            messageCreateDomain = String.Format("CreateDedicatedDomainError[{0}]", result.Message);
                                        }

                                    }
                                    returnValue = LeadManagementHelper.Serialize(createPropertyWebsiteStatus ?
                                        new ProcessActionResult { Data = new { propertyWebsite = ListingController.GetPropertyWebsite(idListing) }, Message = messageCreateDomain, Status = true } :
                                        new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = obj.Message + "[" + obj.TimeStamp + "]", Status = false });
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            ExceptionLogger.LogException(new CRMException(String.Format("CRM GetHTTPResponse to generate PropertyWebsite  IdListing[ {0} ] Error ", idListing), ex));
                            returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = "Service Error Setting Up Website", Status = false });
                        }
                            
                        break;
                    }
                #endregion
                #region  PreviewListingAlertResults
                case PageAction.PreviewListingAlertResults:
                    {

                        String filters = ActionParameters.GetString("filters");
                        int idlead = ActionParameters.GetInt("idlead");
                        Lead lead = LeadController.GetLead(idlead);
                        string idcontact = (lead!=null)? lead.IdContact.ToString():"";
                        //url = LeadManagementHelper.FileServiceUrl + "/previewListingAlertResults";
                        url = "http://localhost:9441" + "/previewListingAlertResults";
                       
                        postData = "filters=" + HttpUtility.UrlEncode(filters);
                        postData += "&idcontact=" + idcontact;
                        postData += "&idaccount=" + currentUser.IdAccount.ToString();
                        postData += "&idaccountgroup=" + currentUser.IdAccountGroup.ToString();
                        postData += "&idwebsite=" + currentUser.Website.IdWebsite.ToString();
                        postData += "&websiteurl=" + currentUser.Website.WebsiteUrl;
                        postData += "&idagent=" + (currentUser.RecordType == RecordType.Agent
                                        ? currentUser.IdUser.ToString()
                                        : null);
                        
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

                    ProcessActionResult result = (ProcessActionResult)LeadManagementHelper.Deserialize(responseString, typeof(ProcessActionResult));
                    if (!result.Equals(default(ProcessActionResult)))
                    {
                        return result;
                    }

                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("{0} for {1}", URL, PostData), ex));
                return new ProcessActionResult {Status = false, Message = "Error", Data = null};
            }
            return new ProcessActionResult {Status = false, Message = "NoData", Data = null};
        }
        private string GetUtilityActionResultString (ApplicationUser currentUser, string URL, string PostData )
        {
            ProcessActionResult result = GetUtilityActionResult(currentUser, URL, PostData);
            return LeadManagementHelper.Serialize(result);
        }


    }



}
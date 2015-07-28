using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;
using System.Linq;


namespace LeadManagement.Includes.ajax
{
    public class utility : BaseAjaxPage
    {
        protected override void OnLoad(EventArgs e)
        {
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
                    returnValue = GetUtilityActionResult(url, postData);
                    break;
                #endregion
                #region CompleteBetaSiteSetup
                case PageAction.CompleteBetaSiteSetup:
                    postData = "siteName=" + ActionParameters.GetString("siteName");
                    postData += "&siteUrl=" + ActionParameters.GetString("siteUrl");
                    postData += "&idlead=" + ActionParameters.GetString("idLead");
                    postData += "&adminToolUrl=" + ActionParameters.GetString("AdminToolUrl");
                    url = LeadManagementHelper.FileServiceUrl + "/completeBetaSiteSetup";
                    returnValue = GetUtilityActionResult(url, postData);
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
                    returnValue = GetUtilityActionResult(url, postData);
                    break;
                #endregion     
                #region GenerateIdWebsite
                    
                case PageAction.GenerateIdWebsite:
                    postData = "websiteName=" + ActionParameters.GetString("siteName");
                    postData += "&pipelineGroup=" + ActionParameters.GetString("pipelineGroup");
                    postData += "&idlead=" + ActionParameters.GetString("idlead");
                    url = LeadManagementHelper.FileServiceUrl + "/generateIdWebsite";
                    
                    returnValue = GetUtilityActionResult(url, postData);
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
                    postData += "&subject=" + ActionParameters.GetString("subject");
                    url = LeadManagementHelper.FileServiceUrl + "/emailPdfBrochure";
                    returnValue = GetUtilityActionResult(url, postData);
                    break;
                #endregion
                #region processPdfBrochure
                case PageAction.ProcessPdfBrochure:
                        postData = "content=" + ActionParameters.GetString("content");
                        postData += "&title=" + ActionParameters.GetString("title");
                        postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
                        url = LeadManagementHelper.FileServiceUrl + "/processPdfBrochure"; 
                        returnValue = GetUtilityActionResult(url, postData);
                    break;
                #endregion
                #region sharePdfBrochure
                case PageAction.SharePdfBrochure:
                    postData = "content=" + ActionParameters.GetString("content");
                    postData += "&title=" + ActionParameters.GetString("title");
                    postData += "&pdfsettings=" + ActionParameters.GetString("pdfsettings");
                    url = LeadManagementHelper.FileServiceUrl + "/sharePdfBrochure";
                    returnValue = GetUtilityActionResult(url, postData);
                    break;
                #endregion
                #region GetEmailRecipientsCount
                case PageAction.GetEmailRecipientsCount:
                    {
                        
                        String idcontacts = ActionParameters.GetString("idcontacts");
                        String idstatusgroups = ActionParameters.GetString("idstatusgroups");
                        String idtaggroups = ActionParameters.GetString("idtaggroups");
                        String idgroups = ActionParameters.GetString("idgroups");
                        String idleadtypegroups = ActionParameters.GetString("idleadtypegroups");
                        String idagent = ActionParameters.GetString("idagent");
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


                        returnValue = GetUtilityActionResult(url, postData);
                        break;
                    }
                #endregion
                #region PreviewEmailTemplate
                case PageAction.PreviewEmailTemplate:
                    {

                        String idcontacts = ActionParameters.GetString("idcontacts");
                        String idstatusgroups = ActionParameters.GetString("idstatusgroups");
                        String idtaggroups = ActionParameters.GetString("idtaggroups");
                        String idgroups = ActionParameters.GetString("idgroups");
                        String idleadtypegroups = ActionParameters.GetString("idleadtypegroups");
                        String idagent = ActionParameters.GetString("idagent");
                        String childContactsOnly = ActionParameters.Exists("childContactsOnly") &&
                            ActionParameters.GetBool("childContactsOnly") ? "Y" : "N";

                        url = LeadManagementHelper.FileServiceUrl + "/previewDripTemplate";

                        int idtemplate = ActionParameters.GetInt("idtemplate");
                        int type = ActionParameters.GetInt("type");
                        string bcc = ActionParameters.GetString("DefaultBCC");
                        string cc = ActionParameters.GetString("DefaultCC");
                        string from = ActionParameters.GetString("DefaultFrom");
                        string subject = ActionParameters.GetString("Subject");
                        string body =!String.IsNullOrEmpty(ActionParameters.GetString("body")) ? HttpUtility.UrlEncode (ActionParameters.GetString("body")):"";
                        string idlistings = ActionParameters.GetString("idlistings");

                        postData = "idcontacts=" + idcontacts;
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
                        postData += "&body=" + body;

                        returnValue = GetUtilityActionResult(url, postData);
                        break;
                    }
                #endregion
                #region PreviewGeneratedTemplate
                case PageAction.PreviewGeneratedTemplate:
                    {

                        url = LeadManagementHelper.FileServiceUrl + "/previewGeneratedTemplate";
                        postData = "Template=" + ActionParameters.GetInt("Template");
                        postData += "&idlistings=" + ActionParameters.GetString("idlistings");
                        postData += "&OpenHouse=" + ActionParameters.GetString("OpenHouse");
                        postData += "&PriceUpdated=" + ActionParameters.GetString("PriceUpdated");
                        postData += "&JustListed=" + ActionParameters.GetString("JustListed");
                        postData += "&ForRent=" + ActionParameters.GetString("ForRent");
                        postData += "&Listings=" + ActionParameters.GetString("Listings");
                        postData += "&Featured=" + ActionParameters.GetString("Featured");
                        postData += "&StatusUpdateACS=" + ActionParameters.GetString("StatusUpdateACS");
                        postData += "&StatusUpdatePending=" + ActionParameters.GetString("StatusUpdatePending");
                        postData += "&Sold=" + ActionParameters.GetString("Sold");

                        returnValue = GetUtilityActionResult(url, postData);
                        break;
                    }
                #endregion
                #region GenerateTemplate
                case PageAction.GenerateTemplate:
                    {

                        url = LeadManagementHelper.FileServiceUrl + "/generateTemplate";
                        postData = "Template=" + ActionParameters.GetInt("Template");
                        postData += "&Name=" + ActionParameters.GetString("Name");
                        postData += "&idlistings=" + ActionParameters.GetString("idlistings");
                        postData += "&OpenHouse=" + ActionParameters.GetString("OpenHouse");
                        postData += "&PriceUpdated=" + ActionParameters.GetString("PriceUpdated");
                        postData += "&JustListed=" + ActionParameters.GetString("JustListed");
                        postData += "&ForRent=" + ActionParameters.GetString("ForRent");
                        postData += "&Listings=" + ActionParameters.GetString("Listings");
                        postData += "&Featured=" + ActionParameters.GetString("Featured");
                        postData += "&StatusUpdateACS=" + ActionParameters.GetString("StatusUpdateACS");
                        postData += "&StatusUpdatePending=" + ActionParameters.GetString("StatusUpdatePending");
                        postData += "&Sold=" + ActionParameters.GetString("Sold");

                        returnValue = GetUtilityActionResult(url, postData);
                        break;
                    }
                #endregion
                #region SendTestEmail
                case PageAction.SendTestEmail:
                    {
                        url = LeadManagementHelper.FileServiceUrl + "/sendTestEmail";
                        string defaultFrom = !String.IsNullOrEmpty(ActionParameters.GetString("defaultFromName"))
                                                     ? ActionParameters.GetString("defaultFromName") + " <crm@gabriels.net>"
                                                     : "";
                        string body = !String.IsNullOrEmpty(ActionParameters.GetString("body")) ? HttpUtility.UrlEncode(ActionParameters.GetString("body")) : "";
                        string subject = String.IsNullOrEmpty(ActionParameters.GetString("subject"))
                                             ? ""
                                             : ActionParameters.GetString("subject");
                        postData = "&to=" + ActionParameters.GetString("to");
                        postData += "&subject=" + subject;
                        postData += "&defaultFrom=" + defaultFrom;
                        postData += "&body=" + body;

                        returnValue = GetUtilityActionResult(url, postData);
                        break;
                    }
                #endregion
                #region GetCampaignEmailById
                case PageAction.GetCampaignEmailById:
                    {
                        url = LeadManagementHelper.FileServiceUrl + "/viewCampaignEmailById";
                        postData = "&IdCampaignEmail=" + ActionParameters.GetInt("IdCampaignEmail");
                        postData += "&IdContact=" + ActionParameters.GetInt("IdContact");
                        returnValue = GetUtilityActionResult(url, postData);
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
        
        private string GetUtilityActionResult (string URL, string PostData )
        {
            
            string token = curLoginUser.Token;
            PostData += "&token=" + token;

            HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(URL);
            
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
                        return LeadManagementHelper.Serialize(result);
                    }
                    
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("{0} for {1}", URL, PostData), ex));
                return LeadManagementHelper.Serialize(new ProcessActionResult
                                                       {Status = false, Message = "Error", Data = null});
            }
            return LeadManagementHelper.Serialize(new ProcessActionResult
                                                               {Status = false, Message = "NoData", Data = null});
        }


    }



}
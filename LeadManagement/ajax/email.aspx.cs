using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System.Linq;
using Template = Gabriels.CRM.LeadManagement.Template;

namespace LeadManagement.Includes.ajax
{
    public class email : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            bool childContactsOnly = false;
            switch (Action)
            {
              #region XcelerateConnectSendLink
                case PageAction.XcelerateConnectSendLink:
                    {
                       int idlead = ActionParameters.GetInt("idlead");
                       
                       Lead lead = curLoginUser.GetLead(idlead);
                       if (lead != null)
                       {
                           string url = LeadManagementHelper.XcelerateConnectUrl + "?token=" + lead.RecommendedLeadToken;
                           string body = string.Format("<a href=\"{0}\" target=\"_blank\">{0}</a>",url );

                           PushDripCampaignQueue(
                                Convert.ToString(lead.IdContact),
                                "",
                                "",
                                "",
                                "",
                                curLoginUser.Token,
                                0,
                                "XcelerateConnect link has been sent",
                                body,
                                "XcelerateConnect - Recommended Listings",
                                "",
                                "", 
                                "",
                                "",
                                "",
                                false);
                           
                       }
                       else
                       {
                           //set error 500
                           HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                       }

                       break;
                    }
               #endregion
                
              #region Email
                case PageAction.Email:
                {
                        if ((String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idleadtypegroups")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idgroups"))))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                            return;
                        }
                        string scheduledDateTime = null;
                        if (ActionParameters.Exists("schedulecalendar") && !String.IsNullOrEmpty(ActionParameters.GetString("calendardate")))
                        {
                            
                            scheduledDateTime = ActionParameters.GetString("calendardate") + " " + ActionParameters.GetString("calendartime");
                        }

                   
                    if (ActionParameters.Exists("childContactsOnly"))
                            childContactsOnly = ActionParameters.GetBool("childContactsOnly");
                        //get processing context
                        List<string> tokens = TemplateController.GetEmailTemplateTokens(curLoginUser.IdAccount, curLoginUser.IdAccountGroup);
                        
                        Dictionary<string, object> renderPushData = new Dictionary<string, object>();
                        List<Listing> listings = null;

                        
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlistings")))
                        {
                            if (ActionParameters.GetString("listingType")=="PocketListing")
                            {
                                listings = curLoginUser.GetPocketListings();
                                List<string> arrIds = ActionParameters.GetString("idlistings").Split(',').ToList<string>();
                                listings =
                                    listings.Where(L => arrIds.Contains(L.IdListing)).ToList();
                            }
                            else
                            {
                                listings = curLoginUser.GetListingsByIds(ActionParameters.GetString("idlistings"));
                            }
                            
                        }

                        // special type - single listing template (type is 11)
                        bool isSingleListingTemplate = ActionParameters.GetInt("type") == 11;
                        listings = (isSingleListingTemplate && listings != null && listings.Count > 0)
                                   ? new List<Listing> {listings[0]}
                                   : listings;
                        // use only one listing for rendering the template body

                        renderPushData.Add("Listings", listings);
                        renderPushData.Add("IdRecords", (listings != null) ? String.Join(",", listings.Select(L => L.IdListing).ToArray()) : "");

                       string message = String.IsNullOrEmpty(ActionParameters.GetString("body"))
                                             ? ""
                                             : ActionParameters.GetString("body");
                        
                        //there could be extended tokens (standard are returned by GetEmailTemplateTokens), but contact extra info related tokens 
                        //are the one we can't replace that simple - so, we first will try to see if template uses any of the ContactInfo.TOKEN and add
                        //only these to a collection of tokens then replace them... 
                        Regex regex = new Regex(@"{{ContactInfo.([\w]*)}}", RegexOptions.Compiled);
                        Match m = regex.Match(message);
                        while (m.Success)
                        {
                            Group extToken = m.Groups[1];
                            tokens.Add("ContactInfo." + extToken);
                            m = m.NextMatch();
                        }
                        //now when contact related tokes are all added in tokens list we can safely push the values - they will not be replaced 
                        //by nustache
                        foreach (string token in tokens)
                        {
                            renderPushData.Add(token,  "{{" + token +"}}");
                        }
                        string body = Nustache.Core.Render.StringToString(message, renderPushData);
                    
                        string subject = ActionParameters.GetString("Subject");
                        string cc = ActionParameters.GetString("DefaultCC");
                        string bcc = ActionParameters.GetString("DefaultBCC");

                        string templateName = "[Blank]";
                        Template dbtemplate = curLoginUser.GetTemplate(ActionParameters.GetInt("idtemplate"));
                        string from = "";
                        if (dbtemplate != null)
                        {
                            templateName = dbtemplate.Name;
                            from = dbtemplate.DefaultFrom;
                        }

                        string activityComments = String.Format("Template: [{0}]{1}",
                                                                templateName,
                                                                String.IsNullOrEmpty(
                                                                    ActionParameters.GetString("idlistings"))
                                                                    ? ""
                                                                    : String.Format(" --- Listings: [{0}]",
                                                                                    ActionParameters.GetString(
                                                                                        "idlistings")));


                        int campaignId = 0;
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("campaignname")))
                        {
                            Dictionary<string, object> contactContext;
                            List<Recipient> recipients = GetRecipients();
                            List<Dictionary<string, object>> recipientData = new List<Dictionary<string, object>>();

                            if (recipients.Count > 0)
                            {
                                recipientData = curLoginUser.GetContactsContext(recipients[0].Id.ToString(), childContactsOnly);

                            }
                            if (recipientData.Count > 0)
                            {
                                contactContext = new Dictionary<string, object>(recipientData[0]);
                            }
                            else
                            {
                                contactContext = new Dictionary<string, object>(curLoginUser.RenderContext);
                                contactContext.Add("ContactName", "John Smith");
                                contactContext.Add("ContactEmail", "john.smith@somewhere.com");
                            }

                            string html = Nustache.Core.Render.StringToString(body, contactContext);

                            campaignId =
                            curLoginUser.AddMassEmailCampaign(ActionParameters.GetString("campaignname"), html, subject);


                        }
                    string auth_token = curLoginUser.Token;

                    if (String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) && 
                        !String.IsNullOrEmpty(ActionParameters.GetString("idagent")) &&
                        curLoginUser.UserType == UserType.Broker )
                    {
                        AgentInfo agentSelected =
                            curLoginUser.GetRegisteredAgents().FirstOrDefault(A => A.AgentId == ActionParameters.GetString("idagent"));
                        if(agentSelected != null)
                        {
                            auth_token = agentSelected.Token; 
                        }
                    }
                    PushDripCampaignQueue(
                                ActionParameters.GetString("idcontacts"),
                                ActionParameters.GetString("idstatusgroups"),
                                ActionParameters.GetString("idgroups"),
                                ActionParameters.GetString("idtaggroups"),
                                ActionParameters.GetString("idleadtypegroups"),
                                auth_token,
                                campaignId,
                                activityComments,
                                body,
                                subject,
                                from,
                                cc, 
                                bcc,
                                renderPushData["IdRecords"].ToString(),
                                scheduledDateTime,
                                childContactsOnly);
                       
                        break;
                }
                #endregion
            }
            
        }
        
        private List<Recipient> GetRecipients()
        {
            //TODO: pass childContactsOnly parameter to where??? not sure if I know what to do here....

            List<Recipient> recipients = new List<Recipient>();
            string idAgent = ActionParameters.GetString("idagent");

            ProcessActionResult contactResults = !String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) ? curLoginUser.GetContacts() : curLoginUser.GetContacts(IdAgent:idAgent);
            List<BaseContact> contacts = ((List<BaseContact>)contactResults.Data).Where(C => C.IdEmailPreference == 1).ToList();
            List<string> arrGroupIds;

            
            if (!String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")))
            {

                List<string> arrContactIds = ActionParameters.GetString("idcontacts").Split(',').ToList<string>();
                recipients =
                   contacts.Where(C => arrContactIds.Contains(C.IdContact.ToString())).ToList().Select(
                       L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email}).ToList();
            }
            
            if (!String.IsNullOrEmpty(ActionParameters.GetString("idgroups")))
            {
                arrGroupIds = ActionParameters.GetString("idgroups").Split(',').ToList<string>();
                recipients =
                    contacts.Where(C => arrGroupIds.Contains(C.IdContactGroup.ToString()) ).ToList().Select(
                        L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email}).ToList();
            }
            if (!String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")))
            {
                arrGroupIds = ActionParameters.GetString("idtaggroups").Split(',').ToList<string>();
                foreach (string t in arrGroupIds)
                {
                    recipients.AddRange(contacts.Where(C => C.Tag.Split(',').ToList().IndexOf(t) >= 0).
                                            Select(L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email }).ToList());
                }
            }

            List<Lead> leads = new List<Lead>();
            if (!String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) ||
                !String.IsNullOrEmpty(ActionParameters.GetString("idleadtypegroups")))
            {
                leads = ((List<Lead>)curLoginUser.GetLeads(0, IdAgent:idAgent).Data).Where(L => L.IdEmailPreference == 1).ToList(); //return all leads whose IdEmailPreference is 1..
            }

            if (!String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")))
            {
                arrGroupIds = ActionParameters.GetString("idstatusgroups").Split(',').ToList<string>();
                recipients.AddRange(leads.Where(C => arrGroupIds.Contains(C.LeadStatus.ToString())).
                    Select(L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email }).ToList());
            }

            if (!String.IsNullOrEmpty(ActionParameters.GetString("idleadtypegroups")))
            {
                arrGroupIds = ActionParameters.GetString("idleadtypegroups").Split(',').ToList<string>();
                recipients.AddRange(leads.Where(C => arrGroupIds.Contains(C.LeadType.ToString())).
                    Select(L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email }).ToList());
            }
            
            recipients = recipients.GroupBy(p => p.Id).Select(g => g.First()).ToList();
            recipients = recipients.Where(R => !String.IsNullOrEmpty(R.Email)).ToList();
            recipients = recipients.GroupBy(p => p.Email).Select(g => g.First()).ToList();

            return recipients;
        }
        
        private void PushDripCampaignQueue( string IdContacts,
                                            string IdStatusGroups,
                                            string IdContactGroups,
                                            string IdTagGroups,
                                            string IdLeadTypeGroups,
                                            string AuthenticationToken,
                                            int IdCampaign,
                                            string ActivityComments,
                                            string Body,
                                            string Subject,
                                            string From,
                                            string CC,
                                            string BCC,
                                            string IdRecords,
                                            string ScheduledDateTime, 
                                            bool IncludeChildrenContactsOnly = false)
        {
            if(!String.IsNullOrEmpty(ScheduledDateTime))
            {
                try
                {
                    DateTime scheduled = Convert.ToDateTime(ScheduledDateTime);
                }
                catch (Exception ex)
                {
                    ScheduledDateTime = null;
                }
            }
            
            
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdContacts", IdContacts),
                                                new SqlParameter("@IdStatusGroups", IdStatusGroups),
                                                new SqlParameter("@IdContactGroups", IdContactGroups),
                                                new SqlParameter("@IdTagGroups", IdTagGroups),
                                                new SqlParameter("@IdLeadTypeGroups", IdLeadTypeGroups),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdCampaign", Convert.ToInt32(IdCampaign)),
                                                new SqlParameter("@ActivityComments", ActivityComments),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@BCCAddress", BCC),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@FromAddress", From),
                                                new SqlParameter("@CCAddress", CC ),
                                                new SqlParameter("@IdRecords", IdRecords),
                                                new SqlParameter("@IncludeChildrenContactsOnly", IncludeChildrenContactsOnly? "Y":"N")
                                            };
            if(!String.IsNullOrEmpty(ScheduledDateTime))
            {
                parameters.Add(new SqlParameter("@ScheduledDateTime", ScheduledDateTime));
            }
            string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}',", P.ParameterName, (P.Value!=null)?P.Value.ToString():"null")).ToArray());
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_PushDripCampaignQueue", parameters.ToArray(), out rowsAffected);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("QueueDripCampaignQueue [{0}] ", parametersValues), ex));
            }

            ProcessActionResult result = new ProcessActionResult() { Status = true };
            Response.Write(LeadManagementHelper.Serialize(result));


        }
       

    }
    public class Recipient 
    {
        public String Email { get; set; }
        public String Name { get; set; }
        public int Id { get; set; }
        public string IdAgent { get; set; }
    }
   
} 






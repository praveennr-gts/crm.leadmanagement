using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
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
                #region Email
                case PageAction.GetEmailRecipientsCount:
                    {
                        if ((String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) &&
                            String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) &&
                            String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) &&
                            String.IsNullOrEmpty(ActionParameters.GetString("idgroups"))))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                            return;
                        }
                        
                        if (ActionParameters.Exists("childContactsOnly"))
                            childContactsOnly = ActionParameters.GetBool("childContactsOnly");

                        List<Recipient> recipients = GetRecipients();
                        
                        if(childContactsOnly)
                        {
                           
                            string idContacts = String.Join(",", recipients.Select(R => Convert.ToString(R.Id)).ToArray());
                            List<Dictionary<string, object>> childContacts = curLoginUser.GetContactsContext(idContacts, true);
                            recipients = childContacts.Select(L => new Recipient {  Name = Convert.ToString(L["ContactName"]), 
                                                                                    Id = Convert.ToInt32(L["IdContact"]), 
                                                                                    Email = Convert.ToString(L["ContactEmail"]) }).ToList();
                                
                        }
                        ProcessActionResult result = new ProcessActionResult() { Status = true, Data = recipients.Count, Message="" };
                        Response.Write(LeadManagementHelper.Serialize(result));
                        break;
                    }
                case PageAction.Email:
                {
                        if ((String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idgroups"))))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                            return;
                        }
                        if (ActionParameters.Exists("childContactsOnly"))
                            childContactsOnly = ActionParameters.GetBool("childContactsOnly");
                        //get processing context
                        List<string> tokens = TemplateController.GetEmailTemplateTokens(curLoginUser.IdAccount, curLoginUser.IdAccountGroup);
                        
                        Dictionary<string, object> renderPushData = new Dictionary<string, object>();
                        List<Listing> listings = null;

                        
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlistings")))
                        {
                            listings = curLoginUser.GetListingsByIds(ActionParameters.GetString("idlistings"));
                        }

                        // special type - single listing template (type is 11)
                        bool isSingleListingTemplate = ActionParameters.GetInt("type") == 11;
                        listings = (isSingleListingTemplate && listings != null && listings.Count > 0)
                                   ? new List<Listing> {listings[0]}
                                   : listings;
                        // use only one listing for rendering the template body

                        renderPushData.Add("Listings", listings);
                        renderPushData.Add("IdRecords", (listings != null) ? String.Join(",", listings.Select(L => L.IdListing).ToArray()) : "");
                        
                        foreach (string token in tokens)
                        {
                            renderPushData.Add(token,  "{{" + token +"}}");
                        }
                        
                        string message = String.IsNullOrEmpty(ActionParameters.GetString("body"))
                                             ? ""
                                             : ActionParameters.GetString("body");
                        

                        string body = Nustache.Core.Render.StringToString(message, renderPushData);

                        string subject = ActionParameters.GetString("Subject");
                        string cc = ActionParameters.GetString("DefaultCC");
                        string bcc = ActionParameters.GetString("DefaultBCC");

                        string from = String.IsNullOrEmpty(curLoginUser.Email) ||
                                      curLoginUser.UserType == UserType.Broker
                                          ? BaseConfiguration.SmtpSenderEmail
                                          : curLoginUser.Email;

                        
                        string templateName = "[Blank]";
                        Template dbtemplate = curLoginUser.GetTemplate(ActionParameters.GetInt("idtemplate"));

                        if (dbtemplate != null)
                        {
                            templateName = dbtemplate.Name;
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
                            campaignId =
                            curLoginUser.AddMassEmailCampaign(ActionParameters.GetString("campaignname"));
                        }
                       
                        
                            PushDripCampaignQueue(
                                ActionParameters.GetString("idcontacts"),
                                ActionParameters.GetString("idstatusgroups"),
                                ActionParameters.GetString("idgroups"),
                                ActionParameters.GetString("idtaggroups"),
                                curLoginUser.Token,
                                campaignId,
                                activityComments,
                                body,
                                subject,
                                cc, 
                                bcc,
                                renderPushData["IdRecords"].ToString(),
                                childContactsOnly);
                       
                        break;
                    }
                case PageAction.PreviewEmailTemplate:
                    {
                        bool useUserContext = (String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) &&
                                               String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) &&
                                               String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) &&
                                               String.IsNullOrEmpty(ActionParameters.GetString("idgroups")));

                        if (ActionParameters.Exists("childContactsOnly"))
                            childContactsOnly = ActionParameters.GetBool("childContactsOnly");
                        Dictionary<string, object> renderData = new Dictionary<string, object>();
                        List<Listing> listings = null;
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlistings")))
                        {
                            listings = curLoginUser.GetListingsByIds(ActionParameters.GetString("idlistings"));
                        }
                        bool isSingleListingTemplate = ActionParameters.GetInt("type") == 11;
                        listings = (isSingleListingTemplate && listings != null && listings.Count > 0)
                                   ? new List<Listing> { listings[0] }
                                   : listings;
                        renderData.Add("Listings", listings);
                        renderData.Add("IdRecords", (listings != null) ? String.Join(",", listings.Select(L => L.IdListing).ToArray()) : "");

                        string message = String.IsNullOrEmpty(ActionParameters.GetString("body"))
                                             ? ""
                                             : ActionParameters.GetString("body");

                        string subject = ActionParameters.GetString("Subject");
                        string cc = ActionParameters.GetString("DefaultCC");
                        string bcc = ActionParameters.GetString("DefaultBCC");
                        Dictionary<string, object> contactContext; 
                        string header = "";
                        if(useUserContext)
                        {
                            contactContext = new Dictionary<string, object>(curLoginUser.RenderContext);
                            // Placeholder value for preview purpose -- Added by Brian - 10/15/2014
                            contactContext.Add("ContactName", "John Smith");
                            contactContext.Add("ContactFirstName", "John");
                        }
                        else
                        {
                            List<Recipient> recipients = GetRecipients();
                            //can we assume we have at least one receipient - if child contacts requested we will pick the first child for contact...
                            List<Dictionary<string, object>> recipientData = curLoginUser.GetContactsContext(recipients[0].Id.ToString(), childContactsOnly);
                           
                            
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
                            Dictionary<string, object> headerPreview = new Dictionary<string, object>();
                            headerPreview.Add("CC", cc);
                            headerPreview.Add("BCC", bcc);
                            headerPreview.Add("Subject", subject);

                            //add contact context for header processing
                            foreach (var item in contactContext.Where(X => !headerPreview.ContainsKey(X.Key)))
                                headerPreview.Add(item.Key, item.Value);
                            header = Nustache.Core.Render.FileToString(
                                   System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/PreviewEmailTemplateHeader.nustache"),
                                   headerPreview);
                        }
                        //contact context for body processing
                        foreach (var item in contactContext.Where(X => !renderData.ContainsKey(X.Key)))
                            renderData.Add(item.Key, item.Value);
                        try
                        {
                            message = Nustache.Core.Render.StringToString(message, renderData);
                        }catch(Exception ex)
                        {
                            ExceptionLogger.LogException(new CRMException("Nustache processing template", ex));
                        }
                        Response.Write(LeadManagementHelper.Serialize(header + message));
                        break;
                    }
                #endregion
            }
            
        }
        
        private List<Recipient> GetRecipients()
        {
            //TODO: pass childContactsOnly parameter to where??? not sure if I know what to do here....

            List<Recipient> recipients = new List<Recipient>();
            List<Contact> contacts = curLoginUser.GetContacts();
            List<string> arrGroupIds;

            if (!String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")))
            {
                List<string> arrContactIds = ActionParameters.GetString("idcontacts").Split(',').ToList<string>();

                recipients =
                   contacts.Where(C => arrContactIds.Contains(C.IdContact.ToString())).ToList().Select(
                       L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email }).ToList();
            }

            if (!String.IsNullOrEmpty(ActionParameters.GetString("idgroups")))
            {
                arrGroupIds = ActionParameters.GetString("idgroups").Split(',').ToList<string>();

                recipients =
                    contacts.Where(C => arrGroupIds.Contains(C.IdContactGroup.ToString())).ToList().Select(
                        L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email }).ToList();
            }
            if (!String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")))
            {
                arrGroupIds = ActionParameters.GetString("idtaggroups").Split(',').ToList<string>();
                for(int i=0; i< arrGroupIds.Count; i++)
                {

                    recipients.AddRange(contacts.Where(C => C.Tag.Split(',').ToList().IndexOf(arrGroupIds[i]) >= 0).
                       Select(L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email }).ToList());
                }
                
                
            }

            if (!String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")))
            {
                List<Lead> leads = curLoginUser.GetLeads(0); //0-return all leads and customers...

                arrGroupIds = ActionParameters.GetString("idstatusgroups").Split(',').ToList<string>();

                recipients.AddRange(leads.Where(C => arrGroupIds.Contains(C.LeadStatus.ToString())).
                    Select(L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email }).ToList());
            }

            recipients = recipients.GroupBy(p => p.Id).Select(g => g.First()).ToList();
            return recipients;
        }
        private void PushDripCampaignQueue( string IdContacts,
                                            string IdStatusGroups,
                                            string IdContactGroups,
                                            string IdTagGroups,
                                            string AuthenticationToken,
                                            int IdCampaign,
                                            string ActivityComments,
                                            string Body,
                                            string Subject,
                                            string CC,
                                            string BCC,
                                            string IdRecords,
                                            bool IncludeChildrenContactsOnly = false)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdContacts", IdContacts),
                                                new SqlParameter("@IdStatusGroups", IdStatusGroups),
                                                new SqlParameter("@IdContactGroups", IdContactGroups),
                                                new SqlParameter("@IdTagGroups", IdTagGroups),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdCampaign", Convert.ToInt32(IdCampaign)),
                                                new SqlParameter("@ActivityComments", ActivityComments),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@BCCAddress", BCC),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@ReplyToAddress", (curLoginUser.UserType == UserType.Agent)? curLoginUser.Email: "leadmanagement@gabriels.net"),
                                                new SqlParameter("@CCAddress", CC ),
                                                new SqlParameter("@IdRecords", IdRecords),
                                                new SqlParameter("@IncludeChildrenContactsOnly", IncludeChildrenContactsOnly? "Y":"N")
                                            };

            string parametersValues = String.Join(",",parameters.Select(P => String.Format("{0}='{1}',", P.ParameterName, P.Value.ToString())).ToArray());
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_PushDripCampaignQueue", parameters, out rowsAffected);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("QueueDripCampaignQueue [{0}] ", parametersValues), ex));
            }

            ProcessActionResult result = new ProcessActionResult() { Status = true };
            Response.Write(LeadManagementHelper.Serialize(result));


        }

        private void PushEmailQueue(string Message, Dictionary<string, object> RenderData, IEnumerable<Recipient> Recipients, String From, string Subject, string CC, string BCC, string activityComments, int idCampaign)
        {
            foreach (Recipient contact in Recipients)
            {
                Dictionary<string, object> recipientData = new Dictionary<string, object>
                                                               {
                                                                   {"ContactName", contact.Name},
                                                                   {
                                                                       "ContactFirstName",
                                                                       contact.Name.Contains(" ")
                                                                           ? contact.Name.Split(' ')[0]
                                                                           : contact.Name
                                                                       }
                                                               };

                foreach (var item in RenderData.Where(X => !recipientData.ContainsKey(X.Key)))
                    recipientData.Add(item.Key, item.Value);

                string body = Nustache.Core.Render.StringToString(Message, recipientData);
               
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdContact", contact.Id),
                                                new SqlParameter("@IdCampaign", Convert.ToInt32(idCampaign)),
                                                new SqlParameter("@ActivityComments", activityComments), 
                                                new SqlParameter("@ReplyToAddress", (curLoginUser.UserType == UserType.Agent)? curLoginUser.Email: "leadmanagement@gabriels.net"),
                                                new SqlParameter("@ToAddress", String.Format("{0} <{1}>", contact.Name, contact.Email)),
                                                new SqlParameter("@CCAddress", CC ),
                                                new SqlParameter("@IdRecords", RenderData["IdRecords"]),
                                                new SqlParameter("@FromAddress", String.Format("{0} <{1}>", curLoginUser.Name, From) ),
                                                new SqlParameter("@BCCAddress", BCC),
                                                new SqlParameter("@Subject", String.IsNullOrEmpty(Subject)? String.Format("Listings for {0} - {1}", contact.Name, DateTime.Now.ToShortDateString()):Subject),
                                                new SqlParameter("@Body",String.IsNullOrEmpty(body)? "" : body)
                                            };
                try
                {
                    int rowsAffected = 0;
                    DbHelperSQL.RunProcedure("usp_Utility_PushEmailQueue", parameters, out rowsAffected);

                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("QueueEmail Contact {0}", contact.Id), ex));
                }

                //LeadController.AddContactActivity(contact.Id, (int)ActivityType.EmailSent, activityComments);


            }

            ProcessActionResult result = new ProcessActionResult() { Status = true };
            Response.Write(LeadManagementHelper.Serialize(result));
        }
        //SendEmail will send email from the aspx page but there will not be tracking and unsubscribe links added
        //this option should be used for testing options
        private void SendEmail(string Message, 
            Dictionary<string, object> RenderData,
            IEnumerable<Recipient> Recipients, 
            String From, 
            string Subject, 
            string CC, 
            string BCC, 
            string activityComments)
       {
           bool status = true;
           
           
           foreach (Recipient contact in Recipients)
           {
               //var watch = Stopwatch.StartNew();
               Dictionary<string, object> recipientData = new Dictionary<string, object>
                                                              {
                                                                  {"ContactName", contact.Name},
                                                                  {
                                                                      "ContactFirstName",
                                                                      contact.Name.Contains(" ")
                                                                          ? contact.Name.Split(' ')[0]
                                                                          : contact.Name
                                                                      }
                                                              };

               foreach (var item in RenderData.Where(X => !recipientData.ContainsKey(X.Key)))
                   recipientData.Add(item.Key, item.Value);

               string body = Nustache.Core.Render.StringToString(Message, recipientData);

               //watch.Stop();
               //ExceptionLogger.LogException(new CRMException(string.Format("render template for {0} - [{1}] ", contact.Name, watch.ElapsedMilliseconds)));
               
               try
               {
                   SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                   MailMessage mailMessage = MailUtility.GetMailMessage((curLoginUser.UserType == UserType.Agent)? curLoginUser.Email: "leadmanagement@gabriels.net", 
                                                                           contact.Email,
                                                                           From, 
                                                                           String.IsNullOrEmpty(Subject)? String.Format("Listings for {0} - {1}", contact.Name, DateTime.Now.ToShortDateString()):Subject,
                                                                           body,
                                                                           contact.Name, 
                                                                           LocalTestEmail:BaseConfiguration.LocalTestEmail,
                                                                           BCC:BCC,
                                                                           CC:CC,
                                                                           DisplayNameFrom: curLoginUser.Name);
                   smtpClient.Send(mailMessage);
                   LeadController.AddContactActivity(contact.Id, (int)ActivityType.EmailSent, activityComments);
                   
               }
               catch (Exception ex)
               {
                   ExceptionLogger.LogException(new CRMException(string.Format("CMA Send Email Exception for lead or contact {0}", contact.Id), ex));
                   status = false;
               }

              
           }
           ProcessActionResult result = new ProcessActionResult() { Status = status };
           Response.Write(LeadManagementHelper.Serialize(result));
        
       }

    }
    public class Recipient 
    {
        public String Email { get; set; }
        public String Name { get; set; }
        public int Id { get; set; }
    }
   
} 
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

                        List<Recipient> recipients = GetRecipients();
                        ProcessActionResult result = new ProcessActionResult() { Status = true, Data = recipients.Count, Message="" };
                        Response.Write(LeadManagementHelper.Serialize(result));
                        break;
                    }
                case PageAction.Email:
                case PageAction.PreviewEmailTemplate:
                    {

                        if ((String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) &&
                            String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) &&
                            String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) &&
                            String.IsNullOrEmpty(ActionParameters.GetString("idgroups"))))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                            return;
                        }

                        //validation on the template...

                        List<Recipient> recipients = GetRecipients();

                        // TODO: check recipients.count
                        // recipients could be zero if no one is in the selected group.

                        Dictionary<string, object> renderData = new Dictionary<string, object>();
                        List<Listing> listings = null;
                        if(!String.IsNullOrEmpty(ActionParameters.GetString("idlistings")))
                        {
                            listings = curLoginUser.GetListingsByIds(ActionParameters.GetString("idlistings"));
                        }
                        
                        renderData.Add("Listings", listings);
                        renderData.Add("IdRecords", (listings!=null)? String.Join(",",listings.Select(L => L.IdListing).ToArray()):"");
                        renderData.Add("Name", curLoginUser.Name);
                        renderData.Add("Phone", curLoginUser.Phone);
                        renderData.Add("Fax", curLoginUser.Fax);
                        renderData.Add("OfficePhone", curLoginUser.OfficePhone);
                        renderData.Add("PhotoUrl", curLoginUser.PhotoUrl);
                        renderData.Add("AgentUrl", (curLoginUser.UserType == UserType.Agent) ?  "/associate/" + curLoginUser.IdUser:"");
                        renderData.Add("AgentWebsite", curLoginUser.AgentWebsite);

                        string message = String.IsNullOrEmpty(ActionParameters.GetString("body"))
                                             ? ""
                                             : ActionParameters.GetString("body");
                        string templateName = "[Blank]";
                        string subject = ActionParameters.GetString("Subject");
                        string cc = ActionParameters.GetString("DefaultCC");
                        string bcc = ActionParameters.GetString("DefaultBCC");
                        string from = String.IsNullOrEmpty(curLoginUser.Email) ||
                                      curLoginUser.UserType == UserType.Broker
                                          ? BaseConfiguration.SmtpSenderEmail
                                          : curLoginUser.Email;

                        Template dbtemplate = curLoginUser.GetTemplate(ActionParameters.GetInt("idtemplate"));
                        
                        if (dbtemplate != null)
                        {
                            templateName = dbtemplate.Name;
                            message = String.IsNullOrEmpty(message) ? dbtemplate.Body : message;
                            subject = String.IsNullOrEmpty(subject)
                                      ? dbtemplate.Subject
                                      : subject;
                            cc = String.IsNullOrEmpty(cc) ? dbtemplate.DefaultCC: cc;
                            bcc = String.IsNullOrEmpty(bcc) ? dbtemplate.DefaultBCC : bcc;
                        }


                        string activityComments = String.Format("Template: [{0}]{1}",
                                                                templateName,
                                                                String.IsNullOrEmpty(
                                                                    ActionParameters.GetString("idlistings"))
                                                                    ? ""
                                                                    : String.Format(" --- Listings: [{0}]",
                                                                                    ActionParameters.GetString(
                                                                                        "idlistings")));
                       
                        if(Action == PageAction.PreviewEmailTemplate)
                        {
                            // Assume only these tokens are available
                            string name = (recipients.Count == 0) ? "John Smith" : recipients[0].Name;

                            Dictionary<string, object> recipientData = new Dictionary<string, object>
                                                               {
                                                                   {"ContactName", name},
                                                                   {
                                                                       "ContactFirstName",
                                                                       name.Contains(" ")
                                                                           ? name.Split(' ')[0]
                                                                           : name
                                                                       }
                                                               };

                            foreach (var item in renderData.Where(X => !recipientData.ContainsKey(X.Key)))
                                recipientData.Add(item.Key, item.Value);

                            string jsonTest = LeadManagementHelper.Serialize(recipientData);
                            message = Nustache.Core.Render.StringToString(message, recipientData);


                            Dictionary<string, object> headerPreview = new Dictionary<string, object>();
                            headerPreview.Add("To", (recipients.Count == 0) ? "someone@somewhere.com" : recipients[0].Email);
                            headerPreview.Add("ToName", name);
                            headerPreview.Add("From", from);
                            headerPreview.Add("DisplayNameFrom", curLoginUser.Name);
                            headerPreview.Add("CC", cc);
                            headerPreview.Add("BCC", bcc);
                            headerPreview.Add("Subject", subject);
                            string header = Nustache.Core.Render.FileToString(
                               System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/PreviewEmailTemplateHeader.nustache"),
                               headerPreview);
                            Response.Write(LeadManagementHelper.Serialize(header + message));
                        }
                        else if(Action==PageAction.Email )
                        {
                             int campaignId = 0;                                           
                             if (!String.IsNullOrEmpty(ActionParameters.GetString("campaignname")))
                             {
                                campaignId =
                                curLoginUser.AddMassEmailCampaign(ActionParameters.GetString("campaignname"));
                             }
                            if (BaseConfiguration.SQLMailQueueEnabled)
                            {
                                PushEmailQueue(message, renderData, recipients, from, subject, cc, bcc, activityComments, campaignId);
                            }
                            else
                            {
                                SendEmail(message, renderData, recipients, from, subject, cc, bcc, activityComments);
                            }
                        }
                        
                           
                        
                        break;
                    }
                #endregion
            }
            
        }
        private List<Recipient> GetRecipients()
        {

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
                List<Lead> leads = curLoginUser.GetLeads();

                arrGroupIds = ActionParameters.GetString("idstatusgroups").Split(',').ToList<string>();

                recipients.AddRange(leads.Where(C => arrGroupIds.Contains(C.LeadStatus.ToString())).
                    Select(L => new Recipient { Name = L.Name, Id = L.IdContact, Email = L.Email }).ToList());
            }

            recipients = recipients.GroupBy(p => p.Id).Select(g => g.First()).ToList();
            return recipients;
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
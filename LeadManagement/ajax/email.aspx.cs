using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using Nustache.Core;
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
                            String.IsNullOrEmpty(ActionParameters.GetString("idgroups"))))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                            return;
                        }

                        List<Recipient> recipients = GetRecipients();

                        // TODO: check recipients.count
                        // recipients could be zero if no one is in the selected group.

                        Dictionary<string, object> renderData = new Dictionary<string, object>();
                        List<Listing> listings = null;
                        if(!String.IsNullOrEmpty(ActionParameters.GetString("idlistings")))
                        {
                            listings = curLoginUser.GetListingsByIds(ActionParameters.GetString("idlistings"));
                        }
                        

                        /*
                         * { id: "0", name: "Default"},
                        { id: "1", name: "For Sale"},
                        { id: "2", name: "For Rent"},
                        { id: "3", name: "Just Listed"},
                        { id: "4", name: "Open House"},
                        { id: "5", name: "Price Reduced"}
                         * */

                        string[] arrTemplateName = {
                                                       "Default",
                                                       "For Sale",
                                                       "For Rent",
                                                       "Just Listed",
                                                       "Open House",
                                                       "Price Reduced"
                                                   };
                        string[] arrTemplate = {
                                       "DripEmailTemplate_Default.nustache",
                                       "DripEmailTemplate_ForSale.nustache",
                                       "DripEmailTemplate_ForRent.nustache",
                                       "DripEmailTemplate_JustListed.nustache",
                                       "DripEmailTemplate_OpenHouse.nustache",
                                       "DripEmailTemplate_PriceReduced.nustache"
                                   };

                        renderData.Add("Listings", listings);
                        renderData.Add("Message", ActionParameters.GetString("comments"));
                        renderData.Add("Name", curLoginUser.Name);
                        renderData.Add("Phone", curLoginUser.Phone);
                        renderData.Add("Fax", curLoginUser.Fax);
                        renderData.Add("OfficePhone", curLoginUser.OfficePhone);
                        renderData.Add("PhotoUrl", curLoginUser.PhotoUrl);
                        
                        string message = "";
                        string templateName = "";
                        string subject = "";
                        string cc = "";
                        string bcc = "";
                        string from = String.IsNullOrEmpty(curLoginUser.Email) ||
                                      curLoginUser.UserType == UserType.Broker
                                          ? BaseConfiguration.SmtpSenderEmail
                                          : curLoginUser.Email;
                       

                        if (ActionParameters.GetInt("type") == 10)
                        {
                            string template = arrTemplate[ActionParameters.GetInt("idtemplate")];
                            templateName = String.Format("{0}-{1}", "Listings", arrTemplateName[ActionParameters.GetInt("idtemplate")]);
                            message =
                            Nustache.Core.Render.FileToString(
                                System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/" + template),
                                renderData);
                        }
                        else
                        {
                            //1. get the template by id

                            Template dbtemplate = curLoginUser.GetTemplate(ActionParameters.GetInt("idtemplate"));
                           
                            if (dbtemplate != null)
                            {
                                templateName = String.Format("{0}-{1}", "Customized", dbtemplate.Name); 
                                message = Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);
                                subject = dbtemplate.Subject;
                                cc = dbtemplate.DefaultCC;
                                bcc = dbtemplate.DefaultBCC;
                            }
                            
                              
                        }

                        string activityComments = String.Format("Template:{0} -- Listings:{1} -- Message: {2}",
                                                                    templateName,
                                                                    ActionParameters.GetString("idlistings"),
                                                                    ActionParameters.GetString("comments"));

                        if(Action == PageAction.PreviewEmailTemplate)
                        {
                            // Assume only these tokens are available
                            string name = (recipients.Count == 0) ? "John Smith" : recipients[0].Name;
                           
                            message = message.Replace("{{ContactName}}", name);
                            subject = String.IsNullOrEmpty(subject)
                                ? String.Format("Listings for {0} - {1}", name, DateTime.Now.ToShortDateString())
                                : subject;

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
                            if (BaseConfiguration.SQLMailQueueEnabled)
                            {
                                PushEmailQueue(message, recipients, from, subject, cc, bcc);
                            }
                            else
                            {
                                SendEmail(message, recipients, from, subject, cc, bcc);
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

        private void PushEmailQueue(string Message, IEnumerable<Recipient> Recipients, String From, string Subject, string CC, string BCC)
        {
            foreach (Recipient contact in Recipients)
            {
 
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@ReplyToAddress", "leadmanagement@gabriels.net"),
                                                new SqlParameter("@ToAddress", String.Format("{0} <{1}>", contact.Name, contact.Email)),
                                                new SqlParameter("@CCAddress", CC ),
                                                new SqlParameter("@FromAddress", String.Format("{0} <{1}>", curLoginUser.Name, From) ),
                                                new SqlParameter("@BCCAddress", BCC),
                                                new SqlParameter("@Subject", String.IsNullOrEmpty(Subject)? String.Format("Listings for {0} - {1}", contact.Name, DateTime.Now.ToShortDateString()):Subject),
                                                new SqlParameter("@Body", Message.Replace("{{ContactName}}", contact.Name))
                                            };
                try
                {
                    int rowsAffected = 0;
                    DbHelperSQL.RunProcedure("usp_Utility_PushEmailQueue", parameters, out rowsAffected);
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("QueueEmail Contact {0}}", contact.Id), ex));
                }

            }

            ProcessActionResult result = new ProcessActionResult() { Status = true };
            Response.Write(LeadManagementHelper.Serialize(result));
        }

        private void SendEmail(string Message, IEnumerable<Recipient> Recipients, String From, string Subject, string CC, string BCC)
       {
           bool status = true;
           
           foreach (Recipient contact in Recipients)
           {
               try
               {
                   SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                   MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", 
                                                                           contact.Email,
                                                                           From, 
                                                                           String.IsNullOrEmpty(Subject)? String.Format("Listings for {0} - {1}", contact.Name, DateTime.Now.ToShortDateString()):Subject,
                                                                           Message.Replace("{{ContactName}}", contact.Name),
                                                                           contact.Name, 
                                                                           LocalTestEmail:BaseConfiguration.LocalTestEmail,
                                                                           BCC:BCC,
                                                                           CC:CC,
                                                                           DisplayNameFrom: curLoginUser.Name);
                   smtpClient.Send(mailMessage);
                   //if(AddActivity)
                   //{
                   //    LeadController.AddLeadActivity(contact.Id, (int)ActivityType.EmailSent, curLoginUser.IdUser, "", ActivityComments, -1);
                   //}
                   
               }
               catch (Exception ex)
               {
                   ExceptionLogger.LogException(new CRMException(string.Format("CMA Send Email Exception for lead or contact {0}", contact.Id), ex));
                   status = false;
               }
           }
           ProcessActionResult result = new ProcessActionResult() {Status = status};
           Response.Write(LeadManagementHelper.Serialize( result));
       }

    }
    public class Recipient 
    {
        public String Email { get; set; }
        public String Name { get; set; }
        public int Id { get; set; }
    }
   
} 
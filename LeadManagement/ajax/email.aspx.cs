using System;
using System.Collections.Generic;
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
                case PageAction.Email:
                    {

                        // new test link - updated on 2/24/2014 - Brian
                        // http://crm-dev.gabriels.net/ajax/email.aspx?action=Email&params={%22idleads%22%3A%225221%22%2C%22idtemplates%22%3A%221%22%2C%22idlistings%22%3A%22258-l-948-2x6z5x%2C258-l-948-5qj2vc%2C258-l-948-2yhww7%22}&token=                         
                        if ((String.IsNullOrEmpty(ActionParameters.GetString("idleads")) &&
                            String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) &&
                            String.IsNullOrEmpty(ActionParameters.GetString("idgroups"))))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                            return;
                        }
                        List<Recipient> recipients = new List<Recipient>();
                        List<Lead> leads;
                        List<Contact> contacts;
                        List<string> arrGroupIds;
                        bool AddActivity = true;
                        if (ActionParameters.Exists("idleads"))
                        {
                            leads = curLoginUser.GetLeads(0, ActionParameters.GetString("idleads"));
                            recipients = leads.Select(L => new Recipient { Name = L.Name, Id = L.IdLead, Email = L.Email }).ToList();
                        }
                        else if (ActionParameters.Exists("idgroups"))
                        {
                            //contact groups
                            contacts = curLoginUser.GetContacts();
                           
                            if(ActionParameters.GetString("idgroups").Contains(","))
                            {
                                arrGroupIds =
                                    new List<string>(ActionParameters.GetString("idgroups").Split(','));
                            }
                            else
                            {
                                arrGroupIds = new List<string>();
                                arrGroupIds.Add(ActionParameters.GetString("idgroups"));
                            }

                            recipients =
                                contacts.Where(C => arrGroupIds.Contains(C.IdContactGroup.ToString())).ToList().Select(
                                    L => new Recipient {Name = L.Name, Id = L.IdContact, Email = L.Email}).ToList();
                            AddActivity = false;
                        }
                        else if(ActionParameters.Exists("idstatusgroups"))
                        {
                            leads = curLoginUser.GetLeads();
                           
                            if (ActionParameters.GetString("idstatusgroups").Contains(","))
                            {
                                arrGroupIds =
                                    new List<string>(ActionParameters.GetString("idstatusgroups").Split(','));
                            }
                            else
                            {
                                arrGroupIds = new List<string>();
                                arrGroupIds.Add(ActionParameters.GetString("idstatusgroups"));
                            }
                            recipients = leads.Where(C => arrGroupIds.Contains(C.LeadStatus.ToString())).
                                Select(L => new Recipient { Name = L.Name, Id = L.IdLead, Email = L.Email }).ToList();
                        }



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

                        string customMessage = ActionParameters.GetString("comments");
                        renderData.Add("Listings", listings);
                        var curLoginUserDetails =
                                        new
                                        {
                                            Name = curLoginUser.Name,
                                            Phone = curLoginUser.Phone,
                                            Fax = curLoginUser.Fax,
                                            OfficePhone = curLoginUser.OfficePhone,
                                            PhotoUrl = curLoginUser.PhotoUrl,
                                            Message = ActionParameters.GetString("comments")
                                        };

                        renderData.Add("Agent", curLoginUserDetails);
                        string message = "";
                        string templateName = "";
                        string subject = "";
                        string cc = "";
                        string bcc = "";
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
                          SendEmail(message, recipients, activityComments, subject, cc, bcc, AddActivity);
                           
                        
                        break;
                    }
                #endregion
            }
            
        }

       private void SendEmail(string Message, IEnumerable<Recipient> Recipients, String ActivityComments, string Subject, string CC, string BCC, bool AddActivity=true)
       {
           bool status = true;
           
           foreach (Recipient lead in Recipients)
           {
               try
               {
                   
                   SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                   MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", 
                                                                           lead.Email,
                                                                           String.IsNullOrEmpty(curLoginUser.Email) && curLoginUser.UserType==UserType.Agent ? BaseConfiguration.SmtpSenderEmail : curLoginUser.Email, 
                                                                           String.IsNullOrEmpty(Subject)?String.Format("Listings for {0} - {1}", lead.Name, DateTime.Now.ToShortDateString()):Subject, 
                                                                           Message,
                                                                           lead.Name, 
                                                                           LocalTestEmail:BaseConfiguration.LocalTestEmail,
                                                                           BCC:BCC,
                                                                           CC:CC);
                   smtpClient.Send(mailMessage);
                   if(AddActivity)
                   {
                       LeadController.AddLeadActivity(lead.Id, (int)ActivityType.EmailSent, curLoginUser.IdUser, "", ActivityComments, -1);
                   }
                   
               }
               catch (Exception ex)
               {
                   ExceptionLogger.LogException(new CRMException(string.Format("CMA Send Email Exception for lead or contact {0}", lead.Id), ex));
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
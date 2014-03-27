using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using Nustache.Core;

namespace LeadManagement.Includes.ajax
{
    public class email : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            switch (Action)
            {
                case PageAction.Email:
                    {

                        // new test link - updated on 2/24/2014 - Brian
                        // http://crm-dev.gabriels.net/ajax/email.aspx?action=Email&params={%22idleads%22%3A%225221%22%2C%22idtemplates%22%3A%221%22%2C%22idlistings%22%3A%22258-l-948-2x6z5x%2C258-l-948-5qj2vc%2C258-l-948-2yhww7%22}&token=                         
                        if (String.IsNullOrEmpty(ActionParameters.GetString("idlistings")) ||
                            String.IsNullOrEmpty(ActionParameters.GetString("idleads")))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                            return;
                        }
                        List<Lead> leads = curLoginUser.GetLeads(0, ActionParameters.GetString("idleads"));

                        Dictionary<string, object> renderData = new Dictionary<string, object>();

                        List<Listing> listings = curLoginUser.GetListingsByIds(ActionParameters.GetString("idlistings"));

                        /*
                         * { id: "0", name: "Default"},
                        { id: "1", name: "For Sale"},
                        { id: "2", name: "For Rent"},
                        { id: "3", name: "Just Listed"},
                        { id: "4", name: "Open House"},
                        { id: "5", name: "Price Reduced"}
                         * */

                        string[] arrTemplate = {
                                       "DripEmailTemplate_Default.nustache",
                                       "DripEmailTemplate_ForSale.nustache",
                                       "DripEmailTemplate_ForRent.nustache",
                                       "DripEmailTemplate_JustListed.nustache",
                                       "DripEmailTemplate_OpenHouse.nustache",
                                       "DripEmailTemplate_PriceReduced.nustache"
                                   };

                        string template = arrTemplate[ActionParameters.GetInt("idtemplate")];
                        string customMessage = ActionParameters.GetString("comments");
                        renderData.Add("Listings", listings);
                        var curLoginUserDetails =
                                        new
                                        {
                                            Name = curLoginUser.Name,
                                            Phone = curLoginUser.Phone,
                                            Fax = curLoginUser.Fax,
                                            OfficePhone = curLoginUser.OfficePhone,
                                            Message = ActionParameters.GetString("comments")
                                        };

                        renderData.Add("Agent", curLoginUserDetails);
                        string message =
                            Nustache.Core.Render.FileToString(
                                System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/" + template),
                                renderData);

                        //Use false if you want to preview the email templates in browser
                        bool doSendEmail = true;

                        if (Request["email"] != null)
                        {
                            doSendEmail = Convert.ToString(HttpContext.Current.Request["email"]).ToLower() != "off";
                        }

                        if (doSendEmail)
                        {
                            SendEmail(message, leads);
                        }
                        else
                        {
                            Response.Write(message);
                        }
                        break;
                    }
                case PageAction.EmailFeedback:
                    {
                        bool status = true;
                        if (String.IsNullOrEmpty(ActionParameters.GetString("comments")))
                        {
                            status = false;
                            
                        }
                        else
                        {
                            try
                            {
                                string message = ActionParameters.GetString("comments");

                                SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                                MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", BaseConfiguration.GTSSupportEmail, BaseConfiguration.SmtpSenderEmail, String.Format("CMA Support - User:{0} - Email:{1} Comments", curLoginUser.IdUser, curLoginUser.Email), message);
                                smtpClient.Send(mailMessage);

                            }
                            catch(Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("Send Feedback user:{0}, comments:{1}", curLoginUser.IdUser, ActionParameters.GetString("comments")), ex));
                            }
                        }
                        

                        ProcessActionResult result = new ProcessActionResult() {Status = true, Message="Your feedback has been sent." };
                        string returnValue = LeadManagementHelper.Serialize(result);
                        if (!Response.IsClientConnected) return;
                        returnValue = returnValue.Trim();
                        Response.Write(returnValue);
                        break;
                    }
            }
            
       }
       private void SendEmail(string Message, IEnumerable<Lead> Recipients  )
       {
           bool status = true;
           foreach(Lead lead in Recipients)
           {
               try
               {
                   
                   SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                   MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", lead.Email, BaseConfiguration.SmtpSenderEmail, String.Format("Listings for {0} - {1}", lead.Name, DateTime.Now.ToShortDateString()), Message,
                       lead.Name, LocalTestEmail:BaseConfiguration.LocalTestEmail);
                   smtpClient.Send(mailMessage);

               }
               catch (Exception ex)
               {
                   ExceptionLogger.LogException(new CRMException(string.Format("CMA Send Email Exception for lead {0}", lead.IdLead), ex));
                   status = false;
               }
           }
           ProcessActionResult result = new ProcessActionResult() {Status = status};
           Response.Write(LeadManagementHelper.Serialize( result));
       }
    }
} 
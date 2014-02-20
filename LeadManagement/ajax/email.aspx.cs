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
            //competitive market analysis
            //example of url to call
            //http://crm-management-local.gabriels.net/includes/ajax/cma.aspx?email=off&params={"idlistings":"258-l-948-21292554,258-l-948-21297257", "idagent":"948-4019267","idleads":"2893,..."}
            
            
            if (String.IsNullOrEmpty(ActionParameters.idlistings) || 
                String.IsNullOrEmpty(ActionParameters.idleads) )
            {
                HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                return;
            }
            List<Lead> leads = curLoginUser.GetLeads(0, ActionParameters.idleads);

            Dictionary<string, List<Listing>> renderListings = new Dictionary<string, List<Listing>>();
            
            List<Listing> listings = curLoginUser.GetListingsByIds(ActionParameters.idlistings);
            renderListings.Add("Listings", listings);
            string message =
                Nustache.Core.Render.FileToString(
                    System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/IndexListing.nustache"),
                    renderListings);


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
                //Response.Write("From:" + agent.AgentName + "|" + agent.AgentEmail + "<br/>");
                //Response.Write("To:" + lead.Name + "|" + lead.Email + "<br/>");
                //Response.Write("Message:" + "<br/>");
                Response.Write(message);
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
                   MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", lead.Email,BaseConfiguration.SmtpSenderEmail,  "CMA", Message,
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
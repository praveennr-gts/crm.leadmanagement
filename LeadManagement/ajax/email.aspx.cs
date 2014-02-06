using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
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
            //http://crm-management-local.gabriels.net/includes/ajax/cma.aspx?email=off&params={"idlistings":"258-l-948-21292554,258-l-948-21297257", "idagent":"948-4019267","idlead":2893}
            
            
            if (String.IsNullOrEmpty(ActionParameters.idlistings) || 
                String.IsNullOrEmpty(ActionParameters.idagent) ||
                ActionParameters.idlead <= 0)
            {
                HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                return;
            }

            //we need to get email for agent based on the idagent passed
            string idAgent = ActionParameters.idagent;
            Agent agent = new Agent(idAgent, curLoginUser.Website);
            if(!agent.Exists() )
            {
                HandleError((int)HttpStatusCode.InternalServerError, "Bad Agent Id");
                return;
            }
            Lead lead = curLoginUser.GetLead(ActionParameters.idlead);
            if (!lead.Valid)
            {
                HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
                return;
            }
          
            if(String.IsNullOrEmpty(agent.AgentEmail))
            {
                HandleError((int)HttpStatusCode.InternalServerError, "No Email found on Agent record");
                return;
            }
           
            if (String.IsNullOrEmpty(lead.Email))
            {
                HandleError((int)HttpStatusCode.InternalServerError, "No Email found on Lead");
                return;
            }

            Dictionary<string, List<Listing>> renderListings = new Dictionary<string, List<Listing>>();
            List<Listing> listings = curLoginUser.GetListingsByIds(ActionParameters.idlistings);
            renderListings.Add("Listings", listings);
            string message =
                Nustache.Core.Render.FileToString(
                    System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/IndexListing.nustache"),
                    renderListings);


            bool doSendEmail = true;

            if (HttpContext.Current.Request["email"] != null)
            {
                doSendEmail = Convert.ToString(HttpContext.Current.Request["email"]).ToLower() != "off";
            }
            bool status = true;
            if (doSendEmail)
            {
                try
                {
                    SmtpClient smtpClient = MailUtility.GetSmtpClient();
                    MailMessage mailMessage = MailUtility.GetMailMessage(agent.AgentEmail, lead.Email, "CMA", message,
                                                                         lead.Name);
                    smtpClient.Send(mailMessage);
                   
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException("CMA Send Email Exception", ex));
                    status = false;
                }
                Response.Write(string.Format("{{ \"success\" : {0} }}", (status) ? "true" : "false"));
            }
            else
            {
                //Response.Write("From:" + agent.AgentName + "|" + agent.AgentEmail + "<br/>");
                //Response.Write("To:" + lead.Name + "|" + lead.Email + "<br/>");
                //Response.Write("Message:" + "<br/>");
                Response.Write(message);
            }

            
            
        }
    }
}
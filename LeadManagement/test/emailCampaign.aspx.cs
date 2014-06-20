using System;
using System.Collections.Generic;
using System.Net.Mail;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.test
{
    public class emailCampaign : BaseAjaxPage
    {
        public string ConfirmationMessage { get; set; }
        protected override void OnInit(EventArgs e)
        {
            if (curLoginUser == null)
            {
                Response.Redirect("~/home");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if(Request["IdListings"] !=null && Request["Id"]!=null)
            {
                //lets first get the guid for campaign processing
                int idCampaign = Convert.ToInt32(Request["Id"]);
                string guid = CampaignController.GetCampaignGuid(idCampaign, Request["IdListings"]);
                if (String.IsNullOrEmpty(guid)) return;

                List<Listing> listings = curLoginUser.GetListingsByIds(Request["IdListings"]);
                Dictionary<string, object> renderData = new Dictionary<string, object>();

                //add listings for nustashe 

                renderData.Add("Listings", listings);
                renderData.Add("Message", "Campaign Listings");
                renderData.Add("Name", curLoginUser.Name);
                renderData.Add("Phone", curLoginUser.Phone);
                renderData.Add("Fax", curLoginUser.Fax);
                renderData.Add("OfficePhone", curLoginUser.OfficePhone);
                renderData.Add("PhotoUrl", curLoginUser.PhotoUrl);
                        
                //string trackingurl = String.Format("http://{0}:3000/test/tracking.aspx?id={1}", Request.Url.Host , guid);
                string trackingurl = String.Format("http://localhost:3000/tracking/?id={1}", Request.Url.Host, guid);
                //string unsubscribeUrl = String.Format("http://{0}/subscribe.html?id={1}", Request.Url.Host, guid);
                string unsubscribeUrl = String.Format("http://localhost:3000/unsubscribe/?id={1}", Request.Url.Host, guid);
                renderData.Add("TrackingUrl", trackingurl);
                renderData.Add("UnsubscribeUrl", unsubscribeUrl);
                //well we need to get the lead data from campaign

                ListingSearch lSearch = CampaignController.GetListingSearchById(idCampaign, curLoginUser.IdAccount, (curLoginUser.UserType == UserType.Agent)?curLoginUser.IdUser:null);
                Lead lead = curLoginUser.GetLead(lSearch.IdLead);

                string message =
                    Nustache.Core.Render.FileToString(
                        System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/DripEmailTemplate_Default.nustache"),
                        renderData);


                try
                {

                    SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                    MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", lead.Email, BaseConfiguration.SmtpSenderEmail, String.Format("Campaign Listings for {0} - {1}", lead.Name, DateTime.Now.ToShortDateString()), message,
                        lead.Name, LocalTestEmail: BaseConfiguration.LocalTestEmail);
                    smtpClient.Send(mailMessage);
                    ConfirmationMessage =
                        "The campaign email has been sent successfully. Guid -" + guid;

                }
                catch (Exception ex)
                {
                    ConfirmationMessage = String.Format("Error sending listing search  email {0}", guid);
                    ExceptionLogger.LogException(new CRMException(string.Format("CMA Send Email Exception for listing search {0}", guid), ex));
                }


            }
        }

    }
}
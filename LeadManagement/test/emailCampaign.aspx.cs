using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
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
               List<Listing> listings = curLoginUser.GetListingsByIds(Request["IdListings"]);
                Dictionary<string, object> renderData = new Dictionary<string, object>
                                                            {
                                                                {"Listings", listings},
                                                                {"Message", "Campaign Listings"},
                                                                {"Name", curLoginUser.Name},
                                                                {"AdvertiserName", curLoginUser.AdvertiserName},
                                                                {"Phone", curLoginUser.Phone},
                                                                {"Fax", curLoginUser.Fax},
                                                                {"OfficePhone", curLoginUser.OfficePhone},
                                                                {"PhotoUrl", curLoginUser.PhotoUrl}
                                                            };

                //add listings for nustashe 

                 //well we need to get the lead data from campaign
                ListingSearch lSearch = CampaignController.GetListingSearchById(idCampaign, curLoginUser.IdAccount, (curLoginUser.UserType == UserType.Agent)?curLoginUser.IdUser:null);
                Lead lead = curLoginUser.GetLead(lSearch.IdLead);
                Template dbtemplate = curLoginUser.GetTemplate(31);
                string message =
                    Nustache.Core.Render.StringToString( dbtemplate.Body, renderData);


                try
                {

                    SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                    MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", lead.Email, BaseConfiguration.SmtpSenderEmail, String.Format("Campaign Listings for {0} - {1}", lead.Name, DateTime.Now.ToShortDateString()), message,
                        lead.Name, LocalTestEmail: BaseConfiguration.LocalTestEmail);
                    smtpClient.Send(mailMessage);
                    ConfirmationMessage =
                        "The campaign email has been sent successfully.";

                }
                catch (Exception ex)
                {
                    ConfirmationMessage = String.Format("Error sending listing search  email");
                    ExceptionLogger.LogException(new CRMException(string.Format("CMA Send Email Exception for listing search "), ex));
                }


            }
        }

        
    }
}
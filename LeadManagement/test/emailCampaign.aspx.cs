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
                string guid = CampaignController.GetCampaignGuid(idCampaign, Request["IdListings"]);
                if (String.IsNullOrEmpty(guid)) return;

                List<Listing> listings = curLoginUser.GetListingsByIds(Request["IdListings"]);
                Dictionary<string, object> renderData = new Dictionary<string, object>
                                                            {
                                                                {"Listings", listings},
                                                                {"Message", "Campaign Listings"},
                                                                {"Name", curLoginUser.Name},
                                                                {"Phone", curLoginUser.Phone},
                                                                {"Fax", curLoginUser.Fax},
                                                                {"OfficePhone", curLoginUser.OfficePhone},
                                                                {"PhotoUrl", curLoginUser.PhotoUrl}
                                                            };

                //add listings for nustashe 

                List<KeyValuePair<string, string>> configurationServiceUrls = GetConfigurationServiceUrls(curLoginUser.IdAccount, curLoginUser.IdAccountGroup);

                //string trackingurl = String.Format("http://localhost:9001/tracking?verificationcode={0}&action=open&redirect=", guid);
                //string trackinglistingulr = String.Format("http://localhost:9001/tracking?verificationcode={0}&action=redirect&redirect=", guid);
                //string unsubscribeUrl = String.Format("http://localhost:9001/manage?verificationcode={0}",  guid);

                string tracking = "{0}/tracking?verificationcode={1}&action={2}&redirect=";
                string trackingurl = String.Format(tracking, configurationServiceUrls.First(Kvp => Kvp.Key == "TrackingUrl").Value, guid, "open");
                string trackinglistingulr = String.Format(tracking, configurationServiceUrls.First(Kvp => Kvp.Key == "TrackingUrl").Value, guid, "redirect");
                string unsubscribeUrl = String.Format("{0}/manage?verificationcode={1}",configurationServiceUrls.First(Kvp => Kvp.Key == "SubscriptionUrl").Value,  guid);
                
                renderData.Add("TrackingUrl", trackingurl);
                renderData.Add("UnsubscribeUrl", unsubscribeUrl);
                renderData.Add("TrackingListingUrl", trackinglistingulr);

                //well we need to get the lead data from campaign
                ListingSearch lSearch = CampaignController.GetListingSearchById(idCampaign, curLoginUser.IdAccount, (curLoginUser.UserType == UserType.Agent)?curLoginUser.IdUser:null);
                Lead lead = curLoginUser.GetLead(lSearch.IdLead);
                Template dbtemplate = curLoginUser.GetTemplate(16);
                string message =
                    Nustache.Core.Render.StringToString( dbtemplate.Body, renderData);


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

        private List<KeyValuePair<string, string>> GetConfigurationServiceUrls(int IdAccount, int IdAccountGroup)
        {
            List<KeyValuePair<string, string>> urls = new List<KeyValuePair<string, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                           };
            try
            {
                DataSet serviceurls = DbHelperSQL.RunProcedure("usp_Configuration_ServiceUrl", parameters, "ServiceUrls");
                if (serviceurls != null)
                {
                    //urls.AddRange(from DataRow record in serviceurls.Tables[0].Rows select new KeyValuePair<string, string>("SubscriptionUrl", record["SubscriptionUrl"].ToString()));
                    DataRow record = serviceurls.Tables[0].Rows[0];
                    urls.Add(new KeyValuePair<string, string>("SubscriptionUrl",
                                                              record["SubscriptionUrl"].ToString()));
                    urls.Add(new KeyValuePair<string, string>("TrackingUrl",
                                                              record["TrackingUrl"].ToString()));
                    urls.Add(new KeyValuePair<string, string>("ManagementUrl",
                                                              record["ManagementUrl"].ToString()));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetConfigurationServiceUrls  Error {0} {1} ", IdAccount, IdAccountGroup), ex));

            }

            return urls;
        }
    }
}
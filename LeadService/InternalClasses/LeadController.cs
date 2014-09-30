using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadService.Entities;

namespace Gabriels.CRM.LeadService
{
    public static class LeadController
    {
        private static readonly Regex digitsOnly = new Regex(@"[^\d]");

       
        public static ResponseMessage ProcessLead(Lead Lead)
        {

            ResponseMessage result = new ResponseMessage() {Success = false, IdLead = -1, Message = ""};
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdWebsite", Lead.IdWebsite),
                                            new SqlParameter("@IdAccount", Lead.IdAccount),
                                            new SqlParameter("@Name", Lead.Name),
                                            new SqlParameter("@Email", Lead.Email),
                                            new SqlParameter("@Phone", Lead.Phone),
                                            new SqlParameter("@Message", Lead.Message),
                                            new SqlParameter("@ContactIdAgent", Lead.ContactIdAgent),
                                            new SqlParameter("@IdRecord", Lead.IdRecord),
                                            new SqlParameter("@IdUser", Lead.IdUser),
                                            new SqlParameter("@SEOUrl", Lead.SEOUrl),
                                            new SqlParameter("@Title", Lead.Title),
                                            new SqlParameter("@PropertyThumbnail", Lead.PropertyThumbnail),
                                            new SqlParameter("@Channel", Lead.Channel),
                                            new SqlParameter("@RecordType", (int)Lead.RecordType),
                                            new SqlParameter("@RequestDateTime", Lead.RequestDateTime)

                                        };
            try
            {
            SqlDataReader reader = DbHelperSQL.RunProcedure("usp_CRM_SaveLead", parameters);
            
                if(reader.Read())
                {
                    int idLead = Convert.ToInt32(reader["Result"]);
                    if(idLead > 0)
                    {
                        result.IdLead = idLead;
                        result.Success = true;
                        result.Message = "Success";

                        //we should make sure a new thread is being used to send email

                        //ConfirmEmailLead(Lead);

                    }
                    else
                    {
                        result.IdLead = -1;
                        result.Success = false;
                        result.Message = "DBError";
                    }
                }
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CRM LeadController DB Error", ex));
                result.IdLead = -1;
                result.Success = false;
                result.Message = "DBError";
            }
            return result;

        }

        private static void ConfirmEmailLead(Lead Lead)
        {
           //get Agent or Broker
           Dictionary<string, string> eneContact = EndecaUtility.GetRecord(Lead.EneContactId,
                                                                                new List<string>
                                                                                    {
                                                                                        "Agent1Email",
                                                                                        "Agent1Email2",
                                                                                        "Agent1Name",
                                                                                        "Agent1Phone1",
                                                                                        "Agent1Phone2", 
                                                                                        "BrokerName",
                                                                                        "AdvertiserName",
                                                                                        "BrokerPhonePrimary"
                                                                                    });
            
            var contact = new    {
                                  LeadName = Lead.Name,
                                  Website = Lead.SEOUrl ,
                                  LeadMessage = Lead.Message ,
                                  ContactName = (Lead.RecordType == RecordType.Listing) ? eneContact["Agent1Name"] : eneContact["BrokerName"],
                                  ContactEmail = eneContact["Agent1Email"],
                                  ContactPhone1 = (Lead.RecordType == RecordType.Listing) ? eneContact["Agent1Phone1"] : eneContact["BrokerPhonePrimary"],
                                  ContactPhone2 = (Lead.RecordType == RecordType.Listing) ? eneContact["Agent1Phone2"] : ""
                                  };

            Dictionary<string, object> renderData = new Dictionary<string, object>();
            renderData.Add("Confirmation", contact);
            
            string message =
                Nustache.Core.Render.FileToString(
                    System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/LeadConfirmation.nustache"),
                    renderData);

            try
            {
                    SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                    MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", Lead.Email, BaseConfiguration.SmtpSenderEmail, "CMA", message,
                        Lead.Name, LocalTestEmail: BaseConfiguration.LocalTestEmail);
                    //smtpClient.Send(mailMessage);

                    smtpClient.SendCompleted += (S, E) =>
                    {
                        smtpClient.Dispose();
                        mailMessage.Dispose();
                    };
                    smtpClient.SendAsync(mailMessage, null);

             }
             catch (Exception ex)
             {
                    ExceptionLogger.LogException(new CRMException(string.Format("CMA Send Lead Confirmation Exception for lead {0}", Lead.IdLead), ex));
             }
            


        }

    }
}

using System;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadService.Entities;
using System.Net.Mail;
using Gabriels.CRM.LeadCore;
namespace Gabriels.CRM.LeadService
{
    public static class LeadController
    {
        private static readonly Regex digitsOnly = new Regex(@"[^\d]");

       
        public static ResponseMessage ProcessLead(Lead Lead)
        {

            ResponseMessage result = new ResponseMessage() {Success = false, IdLead = -1, Message = ""};
            string strSqlProcedureLog = "";
            string errorId = "";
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
                strSqlProcedureLog = "usp_CRM_SaveLead " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
           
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
                        errorId = ExceptionLogger.LogException(new CRMException(String.Format("CRM LeadController DB handled Error - no result for : [{0}]", strSqlProcedureLog)), true);
                        SendErrorNotification(errorId, strSqlProcedureLog);
                    }
                }
            }
            catch(Exception ex)
            {
                errorId = ExceptionLogger.LogException(new CRMException(String.Format("CRM LeadController DB Error: [{0}]", strSqlProcedureLog), ex), true);
                SendErrorNotification(errorId, strSqlProcedureLog);
                
                result.IdLead = -1;
                result.Success = false;
                result.Message = "DBError";
            }
            return result;

        }
        private static void SendErrorNotification(string IdError, string Message)
        {
            try
                {
                    SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                    MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net",
                                                                         BaseConfiguration.ErrorInfoEmail,
                                                                         BaseConfiguration.SmtpSenderEmail,
                                                                         String.Format("Failed Lead Error ID[{0}]", IdError),
                                                                         Message);
                        
                    //smtpClient.Send(mailMessage);

                    smtpClient.SendCompleted += (S, E) =>
                    {
                        smtpClient.Dispose();
                        mailMessage.Dispose();
                    };
                    smtpClient.SendAsync(mailMessage, null);

                }
                catch (Exception emailException)
                {
                    ExceptionLogger.LogException(new CRMException(string.Format("Error notification email {0}[{1}]", IdError, Message), emailException));
                }
        }


    }
}

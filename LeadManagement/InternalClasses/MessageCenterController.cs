using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class MessageCenterController
    {
        #region Push Messages 
        [RequiresAuthentication]
        public static bool PushLeadSMSMessageQueue(
                                        int IdLead,
                                        string Body,
                                        string ToPhoneNumber
                                        )
        {
           
        var currentUser = ApplicationUser.Current;
        int IdAppUser = currentUser.IdAppUser;
        int IdAccount = currentUser.IdAccount;
        int IdAccountGroup = currentUser.IdAccountGroup;
       
        string parametersValues = "";
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount ),
                                                new SqlParameter("@ToPhoneNumber", ToPhoneNumber ),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@IdLead", IdLead),
                                                new SqlParameter("@IdAppUser", IdAppUser)

                                            };
            try
            {
                parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}' ", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
           
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_PushSMSQueue", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                   new CRMException(String.Format("CRM PushLeadSMSMessageQueue [{0}] Error ", parametersValues), ex));
            }
            return false;

        }
        [RequiresAuthentication]
        public static bool PushMessageQueue(
                                        string IdAgents,
                                        string Body,
                                        int MessageVia = 10)
        {
            var currentUser = ApplicationUser.Current;
            string AuthenticationToken = currentUser.Token;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@MessageVia", MessageVia),
                                                new SqlParameter("@Body", Body ),
                                                new SqlParameter("@IdAgents", IdAgents ),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken)                                               
                                            };

            string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}' ", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_PushMessageQueue", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("PushMessageQueue", ex));
            }
            return false;

        }
        #endregion
        [RequiresAuthentication]
        public static List<MessageQueueItem> GetAllMessageQueueItem( int FilterMonthLimit = 2)
        {
            var currentUser = ApplicationUser.Current;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            List<MessageQueueItem> messages = new List<MessageQueueItem>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                            };

            SqlParameter filterMonthLimit = new SqlParameter
                                                {
                                                    ParameterName = "@FilterMonthLimit",
                                                    SqlDbType = SqlDbType.SmallInt,
                                                    Value = FilterMonthLimit
                                                };

            parameters.Add(filterMonthLimit);

            try
            {
                DataSet messageCenterItems = DbHelperSQL.RunProcedure("usp_CRM_GetMessageCenterLog", parameters.ToArray(), "messages");
                if (messageCenterItems != null)
                {
                    messages.AddRange(from DataRow record in messageCenterItems.Tables[0].Rows select new MessageQueueItem(record));
                    return messages;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetAllMessageQueueItem {0} Error ", IdAccount.ToString()), ex));

            }
            return null;
        }
    }
}
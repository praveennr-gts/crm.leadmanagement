using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{

    public class Notification
    {
        public string EventName { get; set; }
        public int Count { get; set; }
        public object EventData { get; set; }
    }
    public static class NotificationController
    {
        #region Get LeadRouting List


        public static Notification GetLeadRoutingList(int IdAccountGroup, int IdAccount, string IdAgent)
        {
            List<object> notificationData = new List<object>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter("@IdAgent", IdAgent)
                                        };
            try
            {
                DataSet data = DbHelperSQL.RunProcedure("usp_Notification_GetLeadRoutingList", parameters, "LeadRoutingList");
                if (data.Tables.Count > 0)
                {
                    DataRowCollection rows = data.Tables[0].Rows;
                    //the id is unique identifier we should have one contact
                    notificationData.AddRange(from DataRow record in data.Tables[0].Rows select new {IdLead=record["IdLead"].ToString(), VerificationCode=record["VerificationCode"]});
                }
                return new Notification
                           {
                               EventName = "LeadRoutingNotification",
                               EventData = notificationData.ToArray(),
                               Count = notificationData.Count
                           };

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetLeadRoutingList {0}", IdAgent), ex));
            }
            return new Notification();

        }
        #endregion

        #region AcknowledgeLeadRouting
        public static bool AcknowledgeLeadRouting(string VerificationCode )
        {
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@VerificationCode", VerificationCode),
                                          
                                        };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Notification_AcknowledgeLeadRouting", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AcknowledgeLeadRouting Error - code{0}", VerificationCode), ex));
            }
            return false;
        }
        #endregion
        
    }
}
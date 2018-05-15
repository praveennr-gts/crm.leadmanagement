using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Includes.ajax;

namespace Gabriels.CRM.LeadManagement
{

    public class Notification
    {
        public bool Status { get; set;  }
        public string EventName { get; set; }
        public int Count { get; set; }
        public object EventData { get; set; }
    }
    public static class NotificationController
    {
		#region Authorization

	    public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

	    #endregion

        #region Get LeadRouting List

        [RequiresAuthentication]
        public static Notification GetLeadRoutingList()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
                throw new CRMException("Not Supported");
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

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
                           {   Status = true,
                               EventName = "LeadRoutingNotification",
                               EventData = notificationData.ToArray(),
                               Count = notificationData.Count
                           };

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetLeadRoutingList {0}", IdAgent), ex));
            }
            return new Notification{Status=false};

        }
        #endregion

        #region AcknowledgeLeadRouting
        [RequiresAuthentication]
        public static int AcknowledgeLeadRouting(string VerificationCode )
        {
            if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead)) return -1;

            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@VerificationCode", VerificationCode),
                                          
                                        };
            try
            {
                DataSet data = DbHelperSQL.RunProcedure("usp_Notification_AcknowledgeLeadRouting", parameters, "AcknoledgeLeadRouting");
                if (data != null)
                {
                    DataRow row = data.Tables[0].Rows[0];
                    return Convert.ToInt32(row["IdLead"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AcknowledgeLeadRouting Error - code{0}", VerificationCode), ex));
            }
            return -1;
        }
        #endregion

        #region AddEmailNotification
        public static bool AddEmailNotification(int IdNotificationType, string Comments, int IdAppUser, string NotificationData) {
                     
            try
            {
                int rowsAffected = 0;

                SqlParameter[] parameters = new SqlParameter[]
                                               {
                                                   new SqlParameter("@IdNotificationType", IdNotificationType),
                                                   new SqlParameter("@Comments", Comments),
                                                   new SqlParameter("@IdAppUser", IdAppUser),
                                                   new SqlParameter("@NotificationData", NotificationData)
                                               };

                rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_AddEmailNotification", parameters, out rowsAffected);
                return true;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("NotificationController AddEmailNotification  Error adding notification record [NotificationData]  {0} [IdAppUser] {1}", NotificationData, IdAppUser), ex));

            }
            return false;

        }


   
        #endregion

    }
}
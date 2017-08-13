using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
   
    public class AODTaskController
    {
        #region GetAvalableAssistants
        public static List<AODAssistant> GetAvalableAssistants(int IdAppUser, string StartDate, string EndDate)
        {
            List<AODAssistant> availableAssistants = new List<AODAssistant>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@StartDate", StartDate),
                                                new SqlParameter("@EndDate", EndDate)
                                            };

            string strSqlProcedureLog = "usp_AOD_GetAvailableAssistant " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

             try
            {
                DataSet dsassistants = DbHelperSQL.RunProcedure("usp_AOD_GetAvailableAssistant", parameters, "assistants");
                if (dsassistants != null)
                {
                    availableAssistants.AddRange(from DataRow record in dsassistants.Tables[0].Rows select new AODAssistant(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetAvalableAssistants - AODTasks for {0} Error ", IdAppUser), ex));

            }
            return availableAssistants;
        }
        #endregion
        #region GetAppUsers
        public static List<AppUserBase> GetAppUsers(string AuthenticationToken)
        {
            List<AppUserBase> users = new List<AppUserBase>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken)                                                
                                            };
            try
            {
                DataSet dsusers = DbHelperSQL.RunProcedure("usp_AOD_GetAssistants", parameters, "appusers");
                if (dsusers != null)
                {
                    users.AddRange(from DataRow record in dsusers.Tables[0].Rows select new AppUserBase(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetAppUsers - AODTasks for {0} Error ", AuthenticationToken), ex));

            }
            return users;
        }
        #endregion
        #region GetAODTaskStatus
        public static List<KeyValuePair<int, string>> GetAODTaskStatus()
            {
                List<KeyValuePair<int, string>> taskStatus = new List<KeyValuePair<int, string>>();
                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                  
                                                };
                try
                {
                    DataSet statusDS = DbHelperSQL.RunProcedure("usp_AOD_GetTaskStatus", parameters, "statusDS");
                    if (statusDS != null)
                    {
                            taskStatus.AddRange(from DataRow record in statusDS.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt32(record["IdTaskStatus"]), Convert.ToString(record["StatusName"])));
                    }

                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(
                        new CRMException(String.Format("CRM GetAODTaskStatus Error"), ex));

                }
                return taskStatus;
            }
        #endregion
        #region GetAODTaskType
        public static List<AODTaskType> GetAODTaskType(string AuthenticationToken)
        {
            List<AODTaskType> taskType = new List<AODTaskType>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                            };
            try
            {
                DataSet aodtasktype = DbHelperSQL.RunProcedure("usp_AOD_GetTaskType", parameters, "tasktype");
                if (aodtasktype != null)
                {
                    taskType.AddRange(from DataRow record in aodtasktype.Tables[0].Rows select new AODTaskType(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetAODTaskType Error"), ex));

            }
            return taskType;
        }
        #endregion
        #region GetAODTasks
        public static List<AODTask> GetAODTasks(string AuthenticationToken, int? IdStatus = null)
        {
            List<AODTask> AODTasks = new List<AODTask>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdStatus", IdStatus)
                                            };
            try
            {
                DataSet tasks = DbHelperSQL.RunProcedure("usp_AOD_GetTasks", parameters, "aodtasks");
                if (tasks != null)
                {
                    AODTasks.AddRange(from DataRow record in tasks.Tables[0].Rows select new AODTask(record));
                }

            }
            catch (Exception ex)
            {
               
                ExceptionLogger.LogException(
                new CRMException(String.Format("GetAODTasks for {0} Error ", AuthenticationToken), ex));                

            }
            return AODTasks;
        }
        #endregion
        #region Delete AOD Task 
        public static string DeleteAODTask(string AuthenticationToken, int idTask)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask",  idTask),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                       };
            string strSqlProcedureLog = "usp_AOD_DeleteTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
            
            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_AOD_DeleteTask", parameters, "ds");
                //return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0 ? "Success" : "Error Deleting AOD Task.");
                return "Success";
            }
            catch (Exception ex)
            {
               
               ExceptionLogger.LogException(new CRMException("Error deleting aod task", ex));               

            }
            return "Error Deleting AOD Task";
        }
        #endregion
        #region AODAssistantAvailabilityCalendar
        public  static List<AODAssistantAvailabilityEvent> AODAssistantAvailabilityCalendar(int IdAppUser)
        {
            List<AODAssistantAvailabilityEvent> events = new List<AODAssistantAvailabilityEvent>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)                                                
                                            };
            try
            {
                DataSet tasks = DbHelperSQL.RunProcedure("usp_AOD_GetAssistantAvailabilityCalendar", parameters, "aodtasks");
                if (tasks != null)
                {
                    events.AddRange(from DataRow record in tasks.Tables[0].Rows select new AODAssistantAvailabilityEvent(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                new CRMException(String.Format("AODAssistantAvailabilityCalendar for {0} Error ", IdAppUser), ex));

            }
            return events;
        }

        #endregion
        #region AddAvailability

         public static bool AddAssistantAvailability(string AuthenticationToken, string IsRepeat, string RepeatType, string StartDateTime, string EndDateTime) {
            string strSqlProcedureLog = "";
            try
            {
                

                List<SqlParameter>  parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                   new SqlParameter("@RepeatType", RepeatType),
                                                   new SqlParameter("@IsRepeating", String.IsNullOrEmpty(IsRepeat)? "N": IsRepeat),
                                                   new SqlParameter("@StartDateTime", StartDateTime),
                                                   new SqlParameter("@EndDateTime", EndDateTime)
                                               };

                

                strSqlProcedureLog = "usp_AOD_AddAssistantAvailability " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DataSet result = DbHelperSQL.RunProcedure("usp_AOD_AddAssistantAvailability", parameters.ToArray(), "aodavailability");
                //if (result != null && result.Tables.Count > 0 && result.Tables[0].Rows.Count > 0 && Convert.ToInt32(result.Tables[0].Rows[0]["IdFloorDutyLog"]) > 0 )
                //{
                    return true;
                //}                

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddAssistantAvailability   Error for {0} [{1}]", AuthenticationToken, strSqlProcedureLog), ex));

            }
            return false;
        }
        #endregion
        #region AddAODTask
        public static bool AddAODTask(string AuthenticationToken, 
                                        int IdAppUser, 
                                        string Name, 
                                        int Type, 
                                        string Notes, 
                                        string Address, 
                                        string StartDate, 
                                        string EndDate)
                                    {

            string strSqlProcedureLog = "";
            try
            {


                SqlParameter[] parameters = new SqlParameter[]                                               {
                                                   new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                   new SqlParameter("@IdAssignee", IdAppUser),
                                                   new SqlParameter("@Type", Type),
                                                   new SqlParameter("@Name", Name),
                                                   new SqlParameter("@Notes", Notes),
                                                   new SqlParameter("@Address", Address),
                                                   new SqlParameter("@StartDate", StartDate),
                                                   new SqlParameter("@EndDate", EndDate)
                                               };

                strSqlProcedureLog = "usp_AOD_CreateTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DataSet result = DbHelperSQL.RunProcedure("usp_AOD_CreateTask", parameters, "aodtask");
                if (result != null && result.Tables.Count > 0 && result.Tables[0].Rows.Count > 0 && Convert.ToInt32(result.Tables[0].Rows[0]["Result"]) > 0 )
                {
                  return true;
                }                

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddAssistantAvailability   Error for {0} [{1}]", AuthenticationToken, strSqlProcedureLog), ex));

            }
            return false;

        }
        #endregion

    }
}
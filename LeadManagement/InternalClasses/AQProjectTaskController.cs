using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;
using System.Transactions;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{

   
    public class AQTask
    {
        public int IdTask { get; set; }
        public string IdTaskRef { get; set; }        
        public int IdOrder { get; set; }
        public string TemplateName { get; set; }
        public string TemplateType { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public int IdOffice { get; set; }
        public string OfficeName { get; set; }
        public string OfficeState { get; set; }
        public string ReporterName { get; set; }
        public string  CreatedDate  { get; set; }        
        public AQTask(DataRow Record)
        {
            IdTask = (!Record.Table.Columns.Contains("IdTask") || Record["IdTask"] is DBNull) ? 0 : Convert.ToInt32(Record["IdTask"]);
            IdTaskRef = (!Record.Table.Columns.Contains("IdTask") || Record["IdTask"] is DBNull) ? "" : Convert.ToString(Record["IdTaskRef"]);
            IdOrder = (!Record.Table.Columns.Contains("IdOrder") || Record["IdOrder"] is DBNull) ? -1 : Convert.ToInt32(Record["IdOrder"]);
            TemplateName = (!Record.Table.Columns.Contains("TemplateName") || Record["TemplateName"] is DBNull) ? "" : Convert.ToString(Record["TemplateName"]);
            TemplateType = (!Record.Table.Columns.Contains("TemplateType") || Record["TemplateType"] is DBNull) ? "" : Convert.ToString(Record["TemplateType"]);
            Status = (Record.Table.Columns.Contains("IdStatus")) ? Convert.ToInt32(Record["IdStatus"]) : 0;
            StatusName = (!Record.Table.Columns.Contains("StatusName") || Record["StatusName"] is DBNull) ? "" : Convert.ToString(Record["StatusName"]);
            IdOffice = (!Record.Table.Columns.Contains("IdOffice") || Record["IdOffice"] is DBNull) ? 0 : Convert.ToInt32(Record["IdOffice"]);
            OfficeName = (!Record.Table.Columns.Contains("OfficeName") || Record["OfficeName"] is DBNull) ? "" : Convert.ToString(Record["OfficeName"]);
            OfficeState = (!Record.Table.Columns.Contains("OfficeState") || Record["OfficeState"] is DBNull) ? "" : Convert.ToString(Record["OfficeState"]);
            ReporterName = (!Record.Table.Columns.Contains("ReporterName") || Record["ReporterName"] is DBNull) ? "" : Convert.ToString(Record["ReporterName"]);
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			CreatedDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["CreatedDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "MM/dd/yyyy hh:mm tt") ?? String.Empty;
         }
    }

    public static partial class ProjectTaskController
    {

        #region AQ_GetProjectTasks
        [RequiresAuthentication]
        public static List<AQTask> GetAQTasks( 
            int IdDocumentType, 
            int? IdOffice, 
            int? Status = null, 
            bool? ExcludeApprovedTasks = false,
            string OfficeState = null)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<AQTask> tasks = new List<AQTask>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdDocumentType", IdDocumentType),
                                                new SqlParameter("@IdStatus", Status),
                                                new SqlParameter("@IdOffice", IdOffice),
                                                new SqlParameter("@ExcludeApprovedTasks", ExcludeApprovedTasks),
                                                new SqlParameter("@OfficeState", OfficeState)
                                            };
            try
            {
                string strSqlProcedureLog = "usp_AQ_GetTasks " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DataSet projects = DbHelperSQL.RunProcedure("usp_AQ_GetTasks", parameters.ToArray(), "aqprojecttasks");

                if (projects != null)
                {
                    tasks.AddRange(from DataRow record in projects.Tables[0].Rows select new AQTask(record));
                }

            }
            catch (Exception ex)
            {
                
               ExceptionLogger.LogException(new CRMException(String.Format("CRM User Retrieving approval queue requests for {0} Error ", IdAppUser), ex));
               
            }
            return tasks;
        }
        #endregion

        #region CloneTask
        /// <summary>
        /// CloneTask - will create a copy of the AQ task associated with existing document
        /// </summary>
        /// <param name="IdPrintDocument"></param>
        /// <returns></returns>
        [RequiresAuthentication]
        public static int CloneApprovalTask(int  IdPrintDocument, string DocumentName)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            var timezoneBL = Container.Resolve<ITimeZoneBL>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdPrintDocument", IdPrintDocument),
                                                new SqlParameter("@DocumentName", DocumentName)
                                            };
            try
            {
                
                ExceptionLogger.LogException(new CRMException("usp_AQ_CloneApprovalTask_PrintDocument " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray())));
                DataSet aqclonetask = DbHelperSQL.RunProcedure("usp_AQ_CloneApprovalTask_PrintDocument", parameters.ToArray(), "aqcloneprojecttask");
                if (aqclonetask != null && aqclonetask.Tables != null && aqclonetask.Tables.Count > 0)
                {
                    return Convert.ToInt32(aqclonetask.Tables[0].Rows[0]["IdTask"]);
                }

            }
            catch (Exception ex)
            {

                ExceptionLogger.LogException(new CRMException(String.Format("CloneApprovalTask for {0} Error ", IdAppUser), ex));

            }
            return -1;
        }

        #endregion

        #region AddApprovalTaskPrint

        [RequiresAuthentication]
        public static int AddApprovalTaskPrint(
                string IdListing,
                string OrderTitle,
                string OrderDescription,
                string FileType,
                int NumberOfPages,
                string DueDate,
                string IdDocumentTemplate,
                int IdDocumentType,
                string DocumentName,
                string DocumentContent,
                string DocumentMetaData,
                string Address
            )
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@OrderTitle", OrderTitle),
                                                new SqlParameter("@OrderDescription", OrderDescription),
                                                new SqlParameter("@FileType", FileType),
                                                new SqlParameter("@NumberOfPages", NumberOfPages),
                                                new SqlParameter("@DueDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(DueDate), currentUser.UTCOffsetMinutes)),
                                                new SqlParameter("@IdDocumentTemplate", IdDocumentTemplate),
                                                new SqlParameter("@IdDocumentType", IdDocumentType),
                                                new SqlParameter("@DocumentName", DocumentName),
                                                new SqlParameter("@DocumentContent", DocumentContent),
                                                new SqlParameter("@DocumentMetaData", DocumentMetaData),
                                                new SqlParameter("@Address", Address),
                                            };
            try
            {
                string strSqlProcedureLog = "usp_AQ_AddApprovalTask_PrintDocument " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DataSet aqtask = DbHelperSQL.RunProcedure("usp_AQ_AddApprovalTask_PrintDocument", parameters.ToArray(), "aqprojecttask");
                if (aqtask != null && aqtask.Tables != null && aqtask.Tables.Count > 0)
                {
                    return Convert.ToInt32(aqtask.Tables[0].Rows[0]["IdTask"]);
                }

            }
            catch (Exception ex)
            {
               
               ExceptionLogger.LogException(new CRMException(String.Format("AddApprovalTaskPrint for {0} Error ", IdAppUser), ex));
                
            }
            return -1;
        }

        #endregion

        #region UpdateApprovalTaskPrint
        [RequiresAuthentication]
        public static bool UpdateApprovalTaskPrint(
            int IdTask, 
                string IdListing,
                string OrderTitle,
                string OrderDescription,
                string FileType,
                int NumberOfPages,
                string DueDate,
                string IdDocumentTemplate,
                int IdDocumentType,
                string DocumentName,
                string DocumentContent,
                string DocumentMetaData,
                string Address
            )
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@UpdatedBy", IdAppUser),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@OrderTitle", OrderTitle),
                                                new SqlParameter("@OrderDescription", OrderDescription),
                                                new SqlParameter("@FileType", FileType),
                                                new SqlParameter("@NumberOfPages", NumberOfPages),
                                                new SqlParameter("@DueDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(DueDate), currentUser.UTCOffsetMinutes)),
                                                new SqlParameter("@IdDocumentTemplate", IdDocumentTemplate),
                                                new SqlParameter("@IdDocumentType", IdDocumentType),
                                                new SqlParameter("@DocumentName", DocumentName),
                                                new SqlParameter("@DocumentContent", DocumentContent),
                                                new SqlParameter("@DocumentMetaData", DocumentMetaData),
                                                new SqlParameter("@Address", Address),
                                            };
            try
            {
                string strSqlProcedureLog = "usp_AQ_UpdateApprovalTask_PrintDocument " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DbHelperSQL.RunProcedure("usp_AQ_UpdateApprovalTask_PrintDocument", parameters.ToArray(), "aqprojecttask");
                return true;
               

            }
            catch (Exception ex)
            {

                ExceptionLogger.LogException(new CRMException(String.Format("UpdateApprovalTaskPrint {0} ", IdTask), ex));

            }
            return false;
        }

        #endregion


        #region AddApprovalTaskEmail
        [RequiresAuthentication]
        public static int AddApprovalTaskEmail(string IdContacts,
                                          int IdEmailTemplate,
                                          string IdStatusGroups,
                                          string IdContactGroups,
                                          string IdTagGroups,
                                          string IdLeadTypeGroups,
                                          string AuthenticationToken,
                                          int IdCampaign,
                                          string ActivityComments,
                                          string Body,
                                          string Subject,
                                          string From,
                                          string CC,
                                          string BCC,
                                          string IdRecords,
                                          bool IncludeChildrenContactsOnly = false)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;          

            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdContacts", IdContacts),
                                                new SqlParameter("@IdStatusGroups", IdStatusGroups),
                                                new SqlParameter("@IdContactGroups", IdContactGroups),
                                                new SqlParameter("@IdTagGroups", IdTagGroups),
                                                new SqlParameter("@IdLeadTypeGroups", IdLeadTypeGroups),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdCampaign", Convert.ToInt32(IdCampaign)),
                                                new SqlParameter("@ActivityComments", ActivityComments),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@BCCAddress", BCC),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@FromAddress", From),
                                                new SqlParameter("@CCAddress", CC ),
                                                new SqlParameter("@IdRecords", IdRecords),
                                                new SqlParameter("@IncludeChildrenContactsOnly", IncludeChildrenContactsOnly? "Y":"N")
                                            };
            //parameters.Add(new SqlParameter("@ProcessStatus", 100)); - what processstatus should we pass?
            if (IdEmailTemplate > 0)
            {
                parameters.Add(new SqlParameter("@IdEmailTemplate", IdEmailTemplate));
            }
            string parametersValues = "usp_AQ_AddApprovalTask_Email " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            try
            {
                
                ExceptionLogger.LogException(new CRMException(parametersValues));
                DataSet aqtask = DbHelperSQL.RunProcedure("usp_AQ_AddApprovalTask_Email", parameters.ToArray(), "aqprojecttask");
                if (aqtask != null && aqtask.Tables != null && aqtask.Tables.Count > 0)
                {
                    return Convert.ToInt32(aqtask.Tables[0].Rows[0]["IdTask"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("QueueDripCampaignQueue [{0}] ", parametersValues), ex));
            }
            return -1;
        }


        #endregion

        #region UpdateApprovalTaskEmail
        public static bool UpdateApprovalTaskEmail(int IdAppUser,
                                          int IdTask,
                                          string IdContacts,
                                          string IdStatusGroups,
                                          string IdContactGroups,
                                          string IdTagGroups,
                                          string IdLeadTypeGroups,
                                          string Body,
                                          string Subject,
                                          string From,
                                          string CC,
                                          string BCC)
        {

            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@UpdatedBy", IdAppUser),
                                                new SqlParameter("@IdTask", IdTask),
                                                new SqlParameter("@IdContacts", IdContacts),
                                                new SqlParameter("@IdStatusGroups", IdStatusGroups),
                                                new SqlParameter("@IdContactGroups", IdContactGroups),
                                                new SqlParameter("@IdTagGroups", IdTagGroups),
                                                new SqlParameter("@IdLeadTypeGroups", IdLeadTypeGroups),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@BCCAddress", BCC),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@FromAddress", From),
                                                new SqlParameter("@CCAddress", CC )
                                            };
            string parametersValues = "usp_AQ_UpdateApprovalTask_Email " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            try
            {
                ExceptionLogger.LogException(new CRMException(parametersValues));
                DbHelperSQL.RunProcedure("usp_AQ_UpdateApprovalTask_Email", parameters.ToArray(), "aqprojecttask");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateApprovalTaskEmail [{0}] ", parametersValues), ex));
            }
            return false;
        }

        #endregion

        #region ApproveAQTask
        [RequiresAuthentication]
        public static bool ApproveAQTask(int IdTask, int IdTransition) {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            string strSqlProcedureLog = "";
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {

                    List<SqlParameter> parameters = new List<SqlParameter>()
                                            {
                                                new SqlParameter("@IdTask", IdTask),
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
                    strSqlProcedureLog = "usp_AQ_ApproveTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                    ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                    DataSet ds = DbHelperSQL.RunProcedure("usp_AQ_ApproveTask", parameters.ToArray(), "ds");

                    if (TransitionTask(IdTask, IdTransition))
                    {
                        tran.Complete();
                        return true;


                    }
                }



            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_PMP_acceptRequest   Error [{1}]", strSqlProcedureLog), ex));

            }
            return false;
        }
        #endregion


        #region CancelAQTask
        [RequiresAuthentication]
        public static bool CancelAQTask( int IdTask, int IdTransition)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
             
            string strSqlProcedureLog = "";
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {

                    List<SqlParameter> parameters = new List<SqlParameter>()
                                            {
                                                new SqlParameter("@IdTask", IdTask),
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
                    strSqlProcedureLog = "usp_AQ_CancelTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                    ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                    DataSet ds = DbHelperSQL.RunProcedure("usp_AQ_CancelTask", parameters.ToArray(), "ds");

                    if (TransitionTask(IdTask, IdTransition))
                    {

                       
                            tran.Complete();
                            return true;
                       

                    }
                }



            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_PMP_acceptRequest   Error [{1}]", strSqlProcedureLog), ex));

            }
            return false;

        }
        #endregion

        #region AssignAQTaskForReview

        [RequiresAuthentication]
        public static bool AssignAQTaskForReview( int IdTask, int IdTransition)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdTasK", IdTask),
                                                new SqlParameter("@IdTransition", IdTransition)
                                            };
            try
            {
                string strSqlProcedureLog = "usp_AQ_AssignForReview " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DbHelperSQL.RunProcedure("usp_AQ_AssignForReview", parameters.ToArray(), "aqprojecttask");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AssignAQTaskForReview Error ", IdAppUser), ex));

            }
            return false;
        }

        #endregion

        #region GetAQProjectStatus
        public static List<KeyValuePair<int, string>> GetAQProjectStatus(int IdAppUser)
        {
            List<KeyValuePair<int, string>> projectStatus = new List<KeyValuePair<int, string>>();

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                DataSet statusDS = DbHelperSQL.RunProcedure("usp_AQ_GetTaskStatuses", parameters, "statusAQ");
                if (statusDS != null)
                {
                    projectStatus.AddRange(from DataRow record in statusDS.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt32(record["IdStatus"]), Convert.ToString(record["Name"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM AQ Project Statuses for {0} user Error ", IdAppUser), ex));

            }
            return projectStatus;
           
        }
        #endregion




        #region GetAQTaskDocument
        public static Dictionary<string, object> GetAQTaskDocument(int IdTask)
        {
            Dictionary<string, object> document = new Dictionary<string, object>();

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdTask", IdTask)
                                            };
            try
            {
                DataSet dsTaskDocument = DbHelperSQL.RunProcedure("usp_AQ_GetSavedDocument", parameters, "aqtaskdocument");
                if (dsTaskDocument != null && dsTaskDocument.Tables !=null && dsTaskDocument.Tables.Count > 0)
                {
                    DataRow row = dsTaskDocument.Tables[0].Rows[0];
                    document = row.Table.Columns
                                .Cast<DataColumn>()
                                .ToDictionary(c => c.ColumnName, c => row[c]);

                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM AQ Project Document for {0} user Error ", IdTask), ex));

            }
            return document;

        }
        #endregion
    }

}
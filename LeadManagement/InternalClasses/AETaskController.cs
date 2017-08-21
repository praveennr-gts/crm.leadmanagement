using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using System.Transactions;

namespace Gabriels.CRM.LeadManagement
{
    public static class AETaskController
    {
        #region LogTaskReview
        public static bool LogTaskReview(int IdTask, int Rating, int IdAppUser)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@Rating", Rating),
                                            new SqlParameter("@ReviewBy", IdAppUser)
                                       };

            try
            {
                string strSqlProcedureLog = "usp_Project_LogTaskReview " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- LogTaskReview --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_LogTaskReview", parameters, "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("LogTaskReview error", ex));
            }
            return false;
        }
        #endregion
        #region LogTaskWork
        public static bool LogTaskWork(int IdTask, int TimeSpent, int IdAppUser, string Description)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@Description", Description),
                                            new SqlParameter("@TimeSpent", TimeSpent),
                                            new SqlParameter("@LoggedBy", IdAppUser)
                                       };

            try
            {

                string strSqlProcedureLog = "usp_Project_LogTaskWork " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- LogTaskWork --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_LogTaskWork", parameters, "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("LogTaskWork error", ex));
            }
            return false;
        }
        #endregion

        #region CompleteAEProject
        public static bool CompleteAEProject(int IdTask,
            int IdTransition,
            string Comments,
            int TimeSpent,
            int ProjectValue,
            string InteractionVia,
            int IsCharged,
            int showOnListingReport,
            int Rating,
            string AttachmentUrl,
            string AttachmentName,
            int IdAppUser)
        {




            try
            {
                using (TransactionScope tran = new TransactionScope())
                {

                    int? IdSubmission = null;
                    bool doContinue = true;

                    bool skipFinalSubmission = String.IsNullOrEmpty(Comments) && String.IsNullOrEmpty(AttachmentUrl) && String.IsNullOrEmpty(AttachmentName);

                    if (!skipFinalSubmission)
                    {
                        //create submission
                        IdSubmission = ProjectTaskController.AddProjectSubmission(IdTask, Comments, AttachmentUrl, AttachmentName, IdAppUser);
                        doContinue = (IdSubmission > 0);
                    }
                    //log the reviews

                    doContinue = doContinue &&
                        LogTaskReview(IdTask, Rating, IdAppUser) &&
                        LogTaskWork(IdTask, TimeSpent, IdAppUser, Comments) &&
                        AddAEDetails(IdTask, null, IsCharged, showOnListingReport, InteractionVia, ProjectValue) &&
                        ProjectTaskController.CompleteProjectTask(IdTask, IdSubmission, TimeSpent, null, IdAppUser);

                    if (doContinue)
                    {
                        //Praveen should discuss with Alex whether to call TransitionTask or not (as calling it would set the Task to Closed state ..)
                        //if(ProjectTaskController.TransitionTask(IdAppUser, IdTask, IdTransition) ){
                        tran.Complete();
                        return true;
                        //}

                    }

                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Complete AEProject  error", ex));
            }
            return false;

        }
        #endregion
        #region AddAEDetails
        public static bool AddAEDetails(int IdTask,
            string IdAgent, int? IsCharged = null,
            int? ShowOnReport = null,
            string InteractionVia = null,
            int? ProjectValue = null)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@IdAgent", IdAgent),
                                            new SqlParameter("@IsCharged", IsCharged),
                                            new SqlParameter("@ShowOnReport", ShowOnReport),
                                            new SqlParameter("@InteractionVia", InteractionVia),
                                            new SqlParameter("@ProjectValue", ProjectValue)
                                       };

            try
            {
                string strSqlProcedureLog = "usp_Project_Task_AddAEDetails " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- AddAEDetails --- " + strSqlProcedureLog));


                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_Task_AddAEDetails", parameters, "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding AETaskDetails", ex));
            }
            return false;
        }
        #endregion
        #region AddAEProjectTask
        public static int AddAEProjectTask(string IdAgent,
                                            string IdListing,
                                            int IdWebsite,
                                            string Title,
                                            string Description,
                                            string Notes,
                                            string DueDate,
                                            string StartDate,
                                            int CreatedBy,
                                            int Type,
                                            int IdTaskType,
                                            int? Reporter = null,
                                            int? Assignee = null,
                                            int? IdParentTask = null
                                            )
        {
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    bool status = true;
                    int idTask = ProjectTaskController.AddProjectTask(IdListing, IdWebsite, Title, Description, Notes, DueDate, StartDate, CreatedBy, Type, IdTaskType, Reporter, Assignee, IdParentTask);
                    if (idTask > 0)
                    {
                        if (!String.IsNullOrEmpty(IdAgent))
                            status = AddAEDetails(idTask, IdAgent);

                        if (status)
                        {
                            tran.Complete();
                            return idTask;
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("AddAEProjectTask error", ex));
            }
            return -1;
        }

        #endregion

        #region GetAppUsers

        public static List<AppUserInfo> GetAppUsers(int IdAccount, int IdAccountGroup)
        {
            List<AppUserInfo> users = new List<AppUserInfo>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                            };
            try
            {
                DataSet dsusers = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_GetUserDetails", parameters, "appusers");
                if (dsusers != null)
                {
                    users.AddRange(from DataRow record in dsusers.Tables[0].Rows select new AppUserInfo(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetAppUsers - AEProject for {0}-{1} Error ", IdAccount, IdAccountGroup), ex));

            }
            return users;
        }
        #endregion

    }
}
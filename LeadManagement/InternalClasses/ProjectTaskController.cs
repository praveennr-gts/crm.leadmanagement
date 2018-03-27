using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;
using System.Transactions;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.LeadManagement
{

    public static partial class ProjectTaskController
    {
        #region GetTaskTransitions
        [RequiresAuthentication]
        public static List<TaskTransition> GetTaskTransitions(int IdTask, string View)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<TaskTransition> tasktrans = new List<TaskTransition>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdTask", IdTask),
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@View", View)
                                            };
            try
            {
                DataSet transitions = DbHelperSQL.RunProcedure("usp_Project_GetTaskTransition", parameters, "transitions");
                if (transitions != null)
                {
                    tasktrans.AddRange(from DataRow record in transitions.Tables[0].Rows select new TaskTransition(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetTaskTransitions - Task {0}  User {}1", IdTask, IdAppUser), ex));

            }
            return tasktrans;
        }
        #endregion

        #region GetProjectTasks
        [RequiresAuthentication]
        public static List<ProjectTask> GetProjectTasks( int? IdTasTypeGroup, string IdTaskType = null, string IdListing = null, int? Status = null, bool? ExcludeClosedTasks = false)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<ProjectTask> projectTasks = new List<ProjectTask>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@Status", Status),
                                                new SqlParameter("@IdTaskType", String.IsNullOrEmpty(IdTaskType) ? null:IdTaskType),
                                                new SqlParameter("@IdTaskTypeGroup", IdTasTypeGroup ),
                                                new SqlParameter("@ExcludeClosedTasks", ExcludeClosedTasks)
											};
            try
            {
                string strSqlProcedureLog = "usp_Project_GetTasks " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));                
                DataSet projects = DbHelperSQL.RunProcedure("usp_Project_GetTasks", parameters.ToArray(), "projecttasks");
               
                if (projects != null)
                {
                    projectTasks.AddRange(from DataRow record in projects.Tables[0].Rows select new ProjectTask(record));
                }

            }
            catch (Exception ex)
            {
                if(ex.Message != "No Task found!") //raised by dbdev
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent Retrieving projects for {0} Error ", IdAppUser), ex));
                }                

            }
            return projectTasks;
        }
     
        #region  getsubtasks
        public static List<ProjectTask> GetProjectSubTasks(int IdParentTask, int IdAppUser)
        {
            List<ProjectTask> projectTasks = new List<ProjectTask>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdParentTask", IdParentTask),
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                DataSet projects = DbHelperSQL.RunProcedure("usp_Project_GetTaskDetailsByIdParentTask", parameters, "projectsubtasks");
                if (projects != null)
                {
                    projectTasks.AddRange(from DataRow record in projects.Tables[0].Rows select new ProjectTask(record));
                }

            }
            catch (Exception ex)
            {
                if (ex.Message != "No Task found!") //raised by dbdev
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent subtasks projects for {0} Error ", IdParentTask), ex));
                }
                
            }
            return projectTasks;
        }
        #endregion
        #endregion

        #region AddProjectTaskS (multiple tasks added)
        [RequiresAuthentication]
        public static List<int> AddProjectTasks(List<ProjectTask> Tasks ) {
           try
            {
                var currentUser = AuthenticationManager.CurrentUser;
                int IdAppUser = currentUser.IdAppUser;
                int IdWebsite = currentUser.Website.IdWebsite;
                using (TransactionScope tran = new TransactionScope())
                {
                    bool status = true;
                    List<int> newTasks = new List<int>();

                    foreach (ProjectTask tsk in Tasks)
                    {

                        int id = AddProjectTask(
                        tsk.IdListing,
                        tsk.Address,                        
                        tsk.Title,
                        tsk.Description,
                        tsk.Notes,
                        tsk.DueDate,
                        tsk.StartDate,                        
                        tsk.IdType,
                        tsk.IdTaskType,
                        tsk.Reporter,
                        tsk.Assignee);

                        if (id <= 0)
                        {
                            status = false;                            
                        }
                        else
                        {
                            newTasks.Add(id);
                        }
                    }
                    if (status)
                    {
                        //if error while creating any task - transaction fails
                        tran.Complete();
                        return newTasks;
                    }  

                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("AddProjectTasks error", ex));
            }
            return null;

        }
        #endregion

        #region AddProjectTask
        [RequiresAuthentication]
        public static int AddProjectTask(string IdListing, 
                                            string Address,                                           
                                            string Title, 
                                            string Description,
                                            string Notes,                                              
                                            string DueDate, 
                                            string StartDate,                                                                                     
                                            int Type,
                                            int? IdTaskType,
                                            int? Reporter = null,
                                            int? Assignee = null,
                                            int? IdParentTask = null
                                            )
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdWebsite = currentUser.Website.IdWebsite;
            int IdAppUser = currentUser.IdAppUser;

            List<SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            new SqlParameter("@Reporter", Reporter),
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@Address", Address),
                                            new SqlParameter("@Title", Title),
                                            new SqlParameter("@Description", Description),
                                            new SqlParameter("@Notes", Notes),
                                            new SqlParameter("@Assignee", Assignee),
                                            new SqlParameter("@DueDate", DueDate==""? null:DueDate),
                                            new SqlParameter("@StartDate", StartDate==""? null:StartDate),
                                            new SqlParameter("@CreatedBy", IdAppUser),
                                            new SqlParameter("@Type", Type),
                                            new SqlParameter("@IdTaskType", IdTaskType.HasValue ? (object)IdTaskType.Value : null),
                                            new SqlParameter("@IdParentTask", IdParentTask)
                                       };
            SqlParameter p = new SqlParameter();
            p.SqlDbType = SqlDbType.Bit;
            p.Value = 0;
            p.ParameterName = "@IsAutoCreated";
            parameters.Add(p);

            string strSqlProcedureLog = "usp_Project_CreateTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- AddProjectTask --- " + strSqlProcedureLog));

            try
            {
                
                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_CreateTask", parameters.ToArray(),"ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding project task", ex));
            }            
            return -1;
        }
        #endregion

        //are we using update ?
        #region Update Project 
        [RequiresAuthentication]
        public static bool UpdateProjectTask(int idTask, 
                                             string IdAgent,
                                             string IdListing,
                                             string Title,
                                             string Description,
                                             int Status,
                                             string DueDate,                                            
                                             string Watchers, 
                                             int? Assignee = null)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", idTask),
                                            new SqlParameter("@IdAgent", IdAgent),
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@Title", Title),
                                            new SqlParameter("@Description", Description),
                                            new SqlParameter("@Status", Status),
                                            new SqlParameter("@Assignee", Assignee),
                                            new SqlParameter("@DueDate", DueDate),
                                            new SqlParameter("@Watchers", Watchers),
                                            new SqlParameter("@UpdatedBy", IdAppUser)
                                       };
            string strSqlProcedureLog = "usp_Project_UpdateTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- UpdateProjectTask --- " + strSqlProcedureLog));


            try
            {

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_UpdateTask", parameters, "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Error updating project task {0}", idTask), ex));
            }
            return false;
        }
        #endregion

        #region Delete Project 
        [RequiresAuthentication]
        public static string DeleteProjectTask(int idTask)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask",  idTask),
                                            new SqlParameter("@DeletedBy", IdAppUser)
                                       };
            string strSqlProcedureLog = "usp_Project_DeleteTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- DeleteProjectTask --- " + strSqlProcedureLog));


            try
            {

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_DeleteTask", parameters, "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0 ? "Success" : "Error Deleting Project.");
            }
            catch (Exception ex)
            {
                if(ex.Message == "You cannot delete this task as it has sub-tasks. Delete the sub-tasks first." ||
                    ex.Message == "You cannot delete this task.")
                {
                    return ex.Message;
                }else
                {
                    ExceptionLogger.LogException(new CRMException("Error deleting project task", ex));
                }
                
            }
            return "Error Deleting Project";
        }
        #endregion

        #region Project Task Detail
        [RequiresAuthentication]
        public static ProjectTask GetProjectTaskDetail(int IdTask)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            SqlParameter[] parameters = new SqlParameter[]
                             {
                                 new SqlParameter("@IdTask", IdTask),
                                 new SqlParameter("@IdAppUser", IdAppUser),
                             };
            string strSqlProcedureLog = "usp_Project_GetTaskDetails " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- GetProjectTaskDetail --- " + strSqlProcedureLog));

            try
            {
                DataSet dSet = DbHelperSQL.RunProcedure("usp_Project_GetTaskDetails", parameters, "projecttaskdetail");
                if (dSet != null)
                {
                    ProjectTask project = new ProjectTask(dSet.Tables[0].Rows[0]);
                    return project;

                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                new CRMException(String.Format("CRM GetProjectTaskDetail {0} ", IdTask), ex));

            }
            return null;
            
        }
        [RequiresAuthentication]
        public static List<ProjectSubmission> GetProjectSubmissions(int IdTask, int? IsFinal = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<ProjectSubmission> submissions = new List<ProjectSubmission>();
            List<SqlParameter> parameters = new List<SqlParameter>
                             {
                                 new SqlParameter("@IdTask", IdTask),
                                 new SqlParameter("@IdAppUser", IdAppUser),

                             };
            SqlParameter p = new SqlParameter();
            p.SqlDbType = SqlDbType.Bit;
            p.Value = IsFinal.HasValue && (int)IsFinal.Value > 0 ? 1 : 0;
            p.ParameterName = "@IsFinal";
            parameters.Add(p);
            try
            {
                DataSet dSet = DbHelperSQL.RunProcedure("usp_Project_GetAllSubmissions", parameters.ToArray(), "projectsubmissions");
                if (dSet != null)
                {
                    submissions.AddRange(from DataRow record in dSet.Tables[0].Rows select new ProjectSubmission(record));

                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                new CRMException(String.Format("CRM GetProjectSubmissions {0} ", IdTask), ex));

            }
            return submissions;
        }
        #endregion
        #region DeleteProjectAttachments
        [RequiresAuthentication]
        public static bool DeleteProjectAttachments(int IdTask, int? IdSubmission, string IdAttachments = null, int DeleteType = 3)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<ProjectSubmission> submissions = new List<ProjectSubmission>();
            List<SqlParameter> parameters = new List<SqlParameter>
                             {
                                 new SqlParameter("@IdTask", IdTask),
                                 new SqlParameter("@IdAppUser", IdAppUser),
                                 new SqlParameter("@IdAttachments", IdAttachments),
                                 new SqlParameter("@IdSubmission", IdSubmission),
                                 new SqlParameter("@DeleteType", DeleteType),
                             };

            try
            {
                string strSqlProcedureLog = "usp_Project_DeleteFileAttachments " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- usp_Project_DeleteFileAttachments --- " + strSqlProcedureLog));

                DbHelperSQL.RunProcedure("usp_Project_DeleteFileAttachments", parameters.ToArray());
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                new CRMException(String.Format("CRM DeleteProjectAttachment {0} ", IdTask), ex));
                return false;
            }
            return true;
        }

        #endregion

        #region AddProjectSubmission
        [RequiresAuthentication]
        public static int  AddProjectSubmission(int IdTask, string Comments, string AttachmentUrl, string AttachmentName, int? TriggerNotifications = null,  int? IsFinal = null)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            string strSqlProcedureLog = "";
            try
            {
               
                List<SqlParameter> parameters = new List<SqlParameter>()
                                        {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@Comments", Comments),
                                            new SqlParameter("@AttachmentUrl", AttachmentUrl),
                                            new SqlParameter("@AttachmentName", AttachmentName),
                                            new SqlParameter("@CreatedBy", IdAppUser)
                                        };

                
                SqlParameter p = new SqlParameter();
                p.SqlDbType = SqlDbType.Bit;
                p.Value = IsFinal.HasValue && (int)IsFinal.Value > 0? 1 : 0;
                p.ParameterName = "@IsFinal";
                parameters.Add(p);

                p = new SqlParameter();
                p.SqlDbType = SqlDbType.Bit;
                p.Value = TriggerNotifications.HasValue && (int)TriggerNotifications.Value == 0 ? 0 : 1; 
                p.ParameterName = "@TriggerNotifications";
                parameters.Add(p);

                strSqlProcedureLog = "usp_Project_CreateSubmission " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_CreateSubmission", parameters.ToArray(), "ds");
                return Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]);                    
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_Project_CreateSubmission   Error [{1}]", strSqlProcedureLog), ex));

            }
            return -1;


        }

        #endregion

        #region UpdateProjectSubmission
        [RequiresAuthentication]
        public static bool UpdateProjectSubmission(int IdSubmission, string Comments)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdSubmission", IdSubmission),
                                            new SqlParameter("@Comments", Comments),                                          
                                            new SqlParameter("@UpdatedBy", IdAppUser)
                                       };

            try
            {
                //string strSqlProcedureLog = "usp_Project_UpdateSubmission " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                //ExceptionLogger.LogException(new CRMException("--- UpdateProjectSubmission --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_UpdateSubmission", parameters, "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding project submission", ex));
            }
            return false;
        }

        #endregion

        #region CompleteProjectTask
        public static bool CompleteProjectTask(int IdTask, int? IdSubmission, string Notes, int IdAppUser)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@IdSubmission", IdSubmission),
                                            new SqlParameter("@UpdatedBy", IdAppUser),                                            
                                            new SqlParameter("@Notes", Notes)
                                       };

            try
            {
                string strSqlProcedureLog = "usp_Project_CompleteTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- CompleteProjectTask --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_CompleteTask", parameters, "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error completing project task", ex));
            }
            return false;
        }

        #endregion

        #region TransitionTask
        [RequiresAuthentication]
        public static bool TransitionTask(int IdTask, 
                                        int IdTransition, 
                                        int? IdAssignee = null)      
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int idAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", idAppUser),
                                                new SqlParameter("@IdTask", IdTask),
                                                new SqlParameter("@IdTransition", IdTransition),
                                                new SqlParameter("@IdAssignee", IdAssignee)

                                            };

            string strSqlProcedureLog = "usp_Project_TransitionTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- TransitionTask --- " + strSqlProcedureLog));

            try
            {
                var result = DbHelperSQL.RunProcedure("usp_Project_TransitionTask", parameters,"result");
                if (result != null)
                {
                    return Convert.ToInt32(result.Tables[0].Rows[0]["Result"]) == 0;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM TransitionTask for {0} user TaskId: {1} IdTransition: {2}. Error executing SQL statement: {3}", idAppUser, IdTask, IdTransition, strSqlProcedureLog), ex));
            }
            return false;
        }
        #endregion

        //question 
        //usp_AOD_GetTaskStatus?
        //usp_Project_GetTaskStatuses - should return the status for AOD..
        //usp_Project_GetTaskStatuses 252

        #region GetProjectStatus
        [RequiresAuthentication]
        public static List<KeyValuePair<int, string>> GetProjectStatus(string IdTaskType = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<KeyValuePair<int, string>> projectStatus = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdTaskType", IdTaskType)
                                            };
            try
            {
                DataSet statusDS = DbHelperSQL.RunProcedure("usp_Project_GetTaskStatuses", parameters, "statusDS");
                if (statusDS != null)
                {
                    projectStatus.AddRange(from DataRow record in statusDS.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt32(record["IdStatus"]), Convert.ToString(record["Name"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetProjectStatus for {0} user Error ", IdAppUser), ex));

            }
            return projectStatus;
        }
       
        #endregion


        //methods related to AE Tasks   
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
        [RequiresAuthentication]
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
            string AttachmentName)
        {
            
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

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
                        CompleteProjectTask(IdTask, IdSubmission,  null, IdAppUser); //remove the timispent - per Alex conv.

                    if (doContinue)
                    {
                        
                        if(TransitionTask(IdTask, IdTransition) ){
                            tran.Complete();
                            return true;
                        }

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

        #region ProcessReviewNotificationEmail
        public static bool ProcessReviewNotifictaionEmail(int IdAppUser, int IdTask)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),                                            
                                            new SqlParameter("@IdAppUser", IdAppUser)
                                       };

            try
            {

                string strSqlProcedureLog = "usp_Project_Process_ReviewNotificationEmail " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- ProcessReviewNotifictaionEmail --- " + strSqlProcedureLog));
                DbHelperSQL.RunProcedure("usp_Project_Process_ReviewNotificationEmail", parameters, "ds");
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("ProcessReviewNotifictaionEmail error", ex));
            }
            return false;
        }

    
        #endregion


        #region CompleteAODTask
        public static bool CompleteAODTask(int IdTask,
            int IdTransition,
            string Comments,
            int TimeSpent
            ) {

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            try
            {
                using (TransactionScope tran = new TransactionScope())
                {

                    int? IdSubmission = null;
                    bool doContinue = true;

                    bool skipFinalSubmission = String.IsNullOrEmpty(Comments);

                    if (!skipFinalSubmission)
                    {
                        //create submission
                        IdSubmission = AddProjectSubmission(IdTask, Comments, null, null, IdAppUser);
                        doContinue = (IdSubmission > 0);
                    }

                    doContinue = doContinue &&
                        LogTaskWork(IdTask, TimeSpent, IdAppUser, Comments) &&
                        //CompleteProjectTask(IdTask, IdSubmission, null, IdAppUser) && //remove the call per Alex comment.                       
                        ProcessReviewNotifictaionEmail(IdAppUser, IdTask) &&
                        TransitionTask( IdTask, IdTransition) ;
                    if (doContinue)
                    {
                        tran.Complete();
                        return true;

                    }

                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CompleteAODTask  error", ex));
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
        [RequiresAuthentication]
        public static int AddAEProjectTask(string IdAgent,
                                            string IdListing,
                                            string Address,                                            
                                            string Title,
                                            string Description,
                                            string Notes,
                                            string DueDate,
                                            string StartDate,
                                            
                                            int Type,
                                            int? IdTaskType,
                                            int? Reporter = null,
                                            int? Assignee = null,
                                            int? IdParentTask = null
                                            )
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdWebsite = currentUser.Website.IdWebsite;
            int IdAppUser = currentUser.IdAppUser;
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    bool status = true;
                    int idTask = AddProjectTask(IdListing, Address, Title, Description, Notes, DueDate, StartDate,  Type, IdTaskType, Reporter, Assignee, IdParentTask);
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

        #region GetAEAppUsers
        [RequiresAuthentication]
        public static List<AppUserInfo> GetAEAppUsers()
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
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


        //methods related to AOD Tasks 
        #region GetAvailableAssistants
        [RequiresAuthentication]
        public static List<AODAssistant> GetAvailableAssistants(List<AODTaskRequest> taskRequests)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            DataTable tr = LeadManagementHelper.ConvertToDataTable<AODTaskRequest>(taskRequests);
            List<AODAssistant> availableAssistants = new List<AODAssistant>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)                                                
                                            };

            SqlParameter tableLM = new SqlParameter("@AODRequests", tr){ SqlDbType = SqlDbType.Structured };
            parameters.Add(tableLM);

            try
            {
                DataSet dsassistants = DbHelperSQL.RunProcedure("usp_AOD_GetAvailableAssistant", parameters.ToArray(), "assistants");
                if (dsassistants != null)
                {
                    availableAssistants.AddRange(from DataRow record in dsassistants.Tables[0].Rows select new AODAssistant(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetAvailableAssistants - AODTasks for {0} Error ", IdAppUser), ex));

            }
            return availableAssistants;
        }
        #endregion

        #region GetAllAssistantsAvailability
        [RequiresAuthentication]
        public static List<KeyValuePair<int, string>> GetAllAssistants()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<KeyValuePair<int, string>> assistants = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                DataSet dsusers = DbHelperSQL.RunProcedure("usp_AOD_GetAssistants", parameters, "appusers");
                if (dsusers != null)
                {
                    assistants.AddRange(from DataRow record in dsusers.Tables[0].Rows select new KeyValuePair<int,string>(Convert.ToInt16(record["IdAppUser"]), Convert.ToString(record["Name"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GetAssistantAvailabilityCalendarAdminView for {0} Error ", IdAppUser), ex));

            }
            return assistants;
        }
        #endregion

        #region GetAllAssistantsAvailability
        [RequiresAuthentication]
        public static List<AODAssistantAvailability> GetAssistantAvailabilityCalendarAdminView()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<AODAssistantAvailability> availabilities = new List<AODAssistantAvailability>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                DataSet dsusers = DbHelperSQL.RunProcedure("usp_AOD_GetAssistantAvailabilityCalendarAdminView", parameters, "appusers");
                if (dsusers != null)
                {
                    availabilities.AddRange(from DataRow record in dsusers.Tables[0].Rows select new AODAssistantAvailability(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GetAssistantAvailabilityCalendarAdminView for {0} Error ", IdAppUser), ex));

            }
            return availabilities;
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
        [RequiresAuthentication]
        public static List<AODTaskType> GetAODTaskType()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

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

        #region AODAssistantAvailabilityCalendar
        [RequiresAuthentication]
        public static List<AODAssistantAvailability> AODAssistantAvailabilityCalendar()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<AODAssistantAvailability> events = new List<AODAssistantAvailability>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                DataSet tasks = DbHelperSQL.RunProcedure("usp_AOD_GetAssistantAvailabilityCalendar", parameters, "aodtasks");
                if (tasks != null)
                {
                    events.AddRange(from DataRow record in tasks.Tables[0].Rows select new AODAssistantAvailability(record));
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
        [RequiresAuthentication]
        public static bool AddAssistantAvailability(int IsRepeat, int RepeatType, string StartDateTime, string EndDateTime, int AvailabilityType)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            string strSqlProcedureLog = "";
            try
            {


                List<SqlParameter> parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                   new SqlParameter("@StartDateTime", StartDateTime),
                                                   new SqlParameter("@EndDateTime", EndDateTime)                                                   
                                               };


                SqlParameter p = new SqlParameter();
                p.SqlDbType = SqlDbType.Bit;
                p.Value = RepeatType;
                p.ParameterName = "@RepeatType";
                parameters.Add(p);

                p = new SqlParameter();
                p.SqlDbType = SqlDbType.Bit;
                p.Value = IsRepeat;
                p.ParameterName = "@IsRepeating";
                parameters.Add(p);

                p = new SqlParameter();
                p.SqlDbType = SqlDbType.Bit;
                p.Value = AvailabilityType;
                p.ParameterName = "@AvailabilityType";
                parameters.Add(p);
                               
                strSqlProcedureLog = "usp_AOD_AddAssistantAvailability " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                DataSet result = DbHelperSQL.RunProcedure("usp_AOD_AddAssistantAvailability", parameters.ToArray(), "aodavailability");
                
                return true;
                        

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddAssistantAvailability   Error for {0} [{1}]", AuthenticationToken, strSqlProcedureLog), ex));

            }
            return false;
        }
        #endregion

        #region DeleteAssistantAvailability
     
        public static bool DeleteAssistantAvailability(int IdAvailability)
        {
            string strSqlProcedureLog = "";
            try
            {


                List<SqlParameter> parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@IdAvailability", IdAvailability)
                                               };
                strSqlProcedureLog = "usp_AOD_DeleteAssistantAvailability " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                DbHelperSQL.RunProcedure("usp_AOD_DeleteAssistantAvailability", parameters.ToArray());
                return true;  

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteAssistantAvailability Error for {0} [{1}]", IdAvailability, strSqlProcedureLog), ex));

            }
            return false;
        }
        #endregion

        #region UpdateAssistantAvailability
      
        public static bool UpdateAssistantAvailability(int IdAvailability, string StartDateTime, string EndDateTime)
        {
            string strSqlProcedureLog = "";
            try
            {


                List<SqlParameter> parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@IdAvailability", IdAvailability),
                                                   new SqlParameter("@StartDateTime", StartDateTime),
                                                   new SqlParameter("@EndDateTime", EndDateTime)

                                               };
                strSqlProcedureLog = "usp_AOD_UpdateAssistantAvailability " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DbHelperSQL.RunProcedure("usp_AOD_UpdateAssistantAvailability", parameters.ToArray());
                return true;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateAssistantAvailability   Error for {0} [{1}]", IdAvailability, strSqlProcedureLog), ex));

            }
            return false;
        }
        #endregion

        #region ReAssignTask 
        [RequiresAuthentication]
        public static bool ReAssignTask(int IdTask, int NewAssigneeId) {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            string strSqlProcedureLog = "";
            try
            {

                List<SqlParameter> parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@IdTask", IdTask),
                                                   new SqlParameter("@IdAppUser", IdAppUser),
                                                   new SqlParameter("@NewAssigneeId", NewAssigneeId)

                                               };
                //strSqlProcedureLog = "usp_Project_ReAssignTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                //ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_ReAssignTask", parameters.ToArray(), "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_Project_ReAssignTask   Error [{1}]", strSqlProcedureLog), ex));

            }
            return false;
        }
        #endregion

        #region ReAssignPMTask 
        //ALEX  - need new procedure to reassign task
        public static bool ReAssignPMTask(int IdTask, int NewAssigneeId)
        {
            string strSqlProcedureLog = "";
            try
            {

                List<SqlParameter> parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@IdTask", IdTask),
                                                   new SqlParameter("@IdAppUser", NewAssigneeId)

                                               };
                strSqlProcedureLog = "usp_PMP_ReassignParentTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_PMP_ReassignParentTask", parameters.ToArray(), "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_PMP_ReassignParentTask   Error [{1}]", strSqlProcedureLog), ex));

            }
            return false;
        }
        #endregion

        #region RejectAODTask  
        [RequiresAuthentication]
        public static bool RejectAODTask(int IdTask)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            string strSqlProcedureLog = "";
            try
            {

                List<SqlParameter> parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@IdTask", IdTask),
                                                   new SqlParameter("@IdAppUser", IdAppUser)

                                               };
                strSqlProcedureLog = "usp_AOD_AutomaticReassign " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_AOD_AutomaticReassign", parameters.ToArray(), "ds");
                
                return true;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_AOD_AutomaticReassign   Error [{1}]", strSqlProcedureLog), ex));

            }
            return false;
        }
        #endregion
    }
}
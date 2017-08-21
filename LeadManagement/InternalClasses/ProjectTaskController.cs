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
    public static class ProjectTaskController
    {
        #region GetTaskTransitions
        public static List<TaskTransition> GetTaskTransitions(int IdTask, int IdAppUser)
        {
            List<TaskTransition> tasktrans = new List<TaskTransition>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdTask", IdTask),
                                                new SqlParameter("@IdAppUser", IdAppUser)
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
        public static List<ProjectTask> GetProjectTasks(int IdAppUser, int IdTaskType, string IdListing = null)
        {
            List<ProjectTask> projectTasks = new List<ProjectTask>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@IdTaskType", IdTaskType)
                                            };
            try
            {
                DataSet projects = DbHelperSQL.RunProcedure("usp_Project_GetTasks", parameters, "projecttasks");
                if (projects != null)
                {
                    projectTasks.AddRange(from DataRow record in projects.Tables[0].Rows select new ProjectTask(record));
                }

            }
            catch (Exception ex)
            {
                if(ex.Message != "No Task found!") //raised by dbdev
                {
                    ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Agent Retrieving projects for {0} Error ", IdAppUser), ex));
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
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Agent Retrieving subtasks for {0} Error ", IdParentTask), ex));

            }
            return projectTasks;
        }
        #endregion
        #endregion
        #region LogTaskReview
        public static bool LogTaskReview(int IdTask,  int Rating, int IdAppUser)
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
        #region AddAODDetails
        public static bool AddAODDetails(int IdTask, string IdListing, string Address)
        {
            return true;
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
                    int idTask = AddProjectTask(IdListing, IdWebsite, Title, Description, Notes, DueDate, StartDate, CreatedBy, Type, IdTaskType, Reporter, Assignee, IdParentTask);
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
            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("AddAEProjectTask error", ex));
            }
            return -1;          
        }
  
        #endregion
        #region AddProjectTask
        public static int AddProjectTask(   string IdListing, 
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
            List<SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            new SqlParameter("@Reporter", Reporter),
                                            new SqlParameter("@IdListing", IdListing),                                            
                                            new SqlParameter("@Title", Title),
                                            new SqlParameter("@Description", Description),
                                            new SqlParameter("@Notes", Notes),
                                            new SqlParameter("@Assignee", Assignee),
                                            new SqlParameter("@DueDate", DueDate==""? null:DueDate),
                                            new SqlParameter("@StartDate", StartDate==""? null:StartDate),
                                            new SqlParameter("@CreatedBy", CreatedBy),
                                            new SqlParameter("@Type", Type),
                                            new SqlParameter("@IdTaskType", IdTaskType),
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
        #region Update Project 
        public static bool UpdateProjectTask(int idTask, 
                                             string IdAgent,
                                             string IdListing,
                                             string Title,
                                             string Description,
                                             int Status,
                                             string DueDate,
                                             int UpdatedBy,
                                             string Watchers, 
                                             int? Assignee = null)
        {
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
                                            new SqlParameter("@UpdatedBy", UpdatedBy)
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
        public static string DeleteProjectTask(int idAppUser, int idTask)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask",  idTask),
                                            new SqlParameter("@DeletedBy", idAppUser)
                                       };
            string strSqlProcedureLog = "usp_AE_ProjectManager_DeleteTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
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
        #region Project Task Detail
        public static ProjectTask GetProjectTaskDetail(int IdTask, int IdAppUser)
        {
            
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
        public static List<ProjectSubmission> GetProjectSubmissions(int IdTask, int IdAppUser)
        {
            List<ProjectSubmission> submissions = new List<ProjectSubmission>();
            SqlParameter[] parameters = new SqlParameter[]
                             {
                                 new SqlParameter("@IdTask", IdTask),
                                 new SqlParameter("@IdAppUser", IdAppUser)
                             };
            try
            {
                DataSet dSet = DbHelperSQL.RunProcedure("usp_Project_GetAllSubmissions", parameters, "projectsubmissions");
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
        #region AddProjectSubmission
        public static int  AddProjectSubmission(int IdTask, string Comments, string AttachmentUrl, string AttachmentName, int IdAppUser)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@Comments", Comments),
                                            new SqlParameter("@AttachmentUrl", AttachmentUrl),
                                            new SqlParameter("@AttachmentName", AttachmentName),                                           
                                            new SqlParameter("@CreatedBy", IdAppUser)
                                       };
        
            try
            {
                string strSqlProcedureLog = "usp_Project_CreateSubmission " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- AddProjectSubmission --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_Project_CreateSubmission", parameters, "ds");
                return Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding project submission", ex));
            }
            return -1;           
        }

        #endregion
        #region UpdateProjectSubmission
        public static bool UpdateProjectSubmission(int IdSubmission, string Comments, int IdAppUser)
        {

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
        public static bool CompleteProjectTask(int IdTask, int? IdSubmission, int TimeSpent, string Notes, int IdAppUser)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@IdSubmission", IdSubmission),
                                            new SqlParameter("@UpdatedBy", IdAppUser),
                                            new SqlParameter("@TimeSpent", TimeSpent),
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

        #region GetProjectStatus
        public static List<KeyValuePair<int, string>>  GetProjectStatus (int IdAppUser)
        {
            List<KeyValuePair<int, string>> projectStatus = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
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

        #region TransitionTask
        public static bool TransitionTask(int IdAppUser, 
                                        int IdTask, 
                                        int IdTransition, 
                                        int? IdAssignee = null)      
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdTask", IdTask),
                                                new SqlParameter("@IdTransition", IdTransition),
                                                new SqlParameter("@IdAssignee", IdAssignee)

                                            };

            string strSqlProcedureLog = "usp_Project_TransitionTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- TransitionTask --- " + strSqlProcedureLog));

            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_Project_TransitionTask", parameters,"result");
                if (result != null)
                {
                    return (Convert.ToInt32(result.Tables[0].Rows[0]["Result"]) == 0);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM TransitionTask for {0} user TaskId:{1} IdTransition:{2} Error ", IdAppUser, IdTask, IdTransition), ex));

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
                        IdSubmission = AddProjectSubmission(IdTask, Comments, AttachmentUrl, AttachmentName, IdAppUser);
                        doContinue = (IdSubmission > 0);
                    }
                    //log the reviews
                    
                    doContinue = doContinue && 
                        LogTaskReview(IdTask, Rating, IdAppUser) &&
                        LogTaskWork(IdTask, TimeSpent, IdAppUser, Comments) &&
                        AddAEDetails(IdTask, null, IsCharged, showOnListingReport, InteractionVia, ProjectValue) &&
                        CompleteProjectTask(IdTask, IdSubmission, TimeSpent, null, IdAppUser); 
                    
                    if (doContinue)
                    {
                        //Praveen should discuss with Alex whether to call TransitionTask or not (as calling it would set the Task to Closed state ..)
                        //if(TransitionTask(IdAppUser, IdTask, IdTransition) ){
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
    }
}
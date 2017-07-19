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
    public static class ProjectTaskController
    {
        #region GetProjectTasks
        public static List<ProjectTask> GetProjectTasks(int IdAppUser, string IdListing = null)
        {
            List<ProjectTask> projectTasks = new List<ProjectTask>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdListing", IdListing)
                                            };
            try
            {
                DataSet projects = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_GetTasks", parameters, "projecttasks");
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
        public static List<ProjectTask> GetProjectSubTasks(int IdParentTask)
        {
            List<ProjectTask> projectTasks = new List<ProjectTask>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdParentTask", IdParentTask)
                                            };
            try
            {
                DataSet projects = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_GetTaskDetailsByIdParentTask", parameters, "projectsubtasks");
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
        #region AddProjectTask
        public static int AddProjectTask(string IdAgent, 
                                            string IdListing, 
                                            int IdWebsite, 
                                            string Title, 
                                            string Description,                                              
                                            string DueDate, 
                                            int CreatedBy,
                                            int? Assignee = null,
                                            int? IdParentTask = null
                                            )
        {
            List<SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            new SqlParameter("@IdAgent", IdAgent),
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@IdWebsite", IdWebsite),
                                            new SqlParameter("@Title", Title),
                                            new SqlParameter("@Description", Description),
                                            new SqlParameter("@Assignee", Assignee),
                                            new SqlParameter("@DueDate", DueDate==""? null:DueDate),
                                            new SqlParameter("@CreatedBy", CreatedBy),
                                            new SqlParameter("@IdParentTask", IdParentTask)
                                       };
            SqlParameter p = new SqlParameter();
            p.SqlDbType = SqlDbType.Bit;
            p.Value = 0;
            p.ParameterName = "@IsAutoCreated";
            parameters.Add(p);

            string strSqlProcedureLog = "usp_AE_ProjectManager_CreateTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- AddProjectTask --- " + strSqlProcedureLog));

            try
            {
                
                DataSet ds = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_CreateTask", parameters.ToArray(),"ds");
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

            try
            {

                DataSet ds = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_UpdateTask", parameters, "ds");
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

                DataSet ds = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_DeleteTask", parameters, "ds");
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
        public static ProjectTask GetProjectTaskDetail(int IdTask)
        {
            
            SqlParameter[] parameters = new SqlParameter[]
                             {
                                 new SqlParameter("@IdTask", IdTask),
                                 //new SqlParameter("@IdAppUser", IdAppUser),
                             };
            try
            {
                DataSet dSet = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_GetTaskDetails", parameters, "projecttaskdetail");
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
        public static List<ProjectSubmission> GetProjectSubmissions(int IdTask)
        {
            List<ProjectSubmission> submissions = new List<ProjectSubmission>();
            SqlParameter[] parameters = new SqlParameter[]
                             {
                                 new SqlParameter("@IdTask", IdTask)
                             };
            try
            {
                DataSet dSet = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_GetAllSubmissions", parameters, "projectsubmissions");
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
        public static bool AddProjectSubmission(int IdTask, string Comments, string AttachmentUrl, string AttachmentName, int Status, int IdAppUser)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@Comments", Comments),
                                            new SqlParameter("@AttachmentUrl", AttachmentUrl),
                                            new SqlParameter("@AttachmentName", AttachmentName),
                                            new SqlParameter("@Status", Status),
                                            new SqlParameter("@CreatedBy", IdAppUser)
                                       };
        
            try
            {
                string strSqlProcedureLog = "usp_AE_ProjectManager_CreateSubmission " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- AddProjectSubmission --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_CreateSubmission", parameters, "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding project submission", ex));
            }
            return false;           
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
                //string strSqlProcedureLog = "usp_AE_ProjectManager_UpdateSubmission " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                //ExceptionLogger.LogException(new CRMException("--- UpdateProjectSubmission --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_UpdateSubmission", parameters, "ds");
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
        public static bool CompleteProjectTask(int IdTask, int? IdSubmission, int IdAppUser)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@IdSubmission", IdSubmission),
                                            new SqlParameter("@UpdatedBy", IdAppUser)
                                       };

            try
            {
                //string strSqlProcedureLog = "usp_AE_ProjectManager_UpdateSubmission " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                //ExceptionLogger.LogException(new CRMException("--- UpdateProjectSubmission --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_CompleteTask", parameters, "ds");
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
        public static List<KeyValuePair<int, string>>  GetProjectStatus (int IdAccountGroup, int IdAccount)
        {
            List<KeyValuePair<int, string>> projectStatus = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                //new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                //new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet statusDS = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_GetTaskStatus", parameters, "statusDS");
                if (statusDS != null)
                {
                    projectStatus.AddRange(from DataRow record in statusDS.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt32(record["IdTaskStatus"]), Convert.ToString(record["StatusName"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetProjectStatus for {0}-{1} Error ", IdAccount, IdAccountGroup), ex));

            }
            return projectStatus;
        }
        #endregion
    }
}
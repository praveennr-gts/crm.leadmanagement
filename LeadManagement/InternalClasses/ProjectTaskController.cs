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
        #region AddAEProjectTask
        //we will call usp_Project_CreateTask and 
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
            if (String.IsNullOrEmpty(IdAgent))
                return AddProjectTask(IdListing, IdWebsite, Title, Description, Notes, DueDate, StartDate, CreatedBy, Type, IdTaskType, Reporter, Assignee, IdParentTask);


            List<SqlParameter> parametersToCreateTask = new List<SqlParameter>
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
            parametersToCreateTask.Add(p);

            
            string strSqlProcedureLog = string.Format("usp_Project_CreateTask {0} , usp_Project_Task_AddAEDetails {1} " , 
                String.Join(" ,", parametersToCreateTask.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray()), IdAgent);

            ExceptionLogger.LogException(new CRMException("--- AddAODProjectTask --- " + strSqlProcedureLog ));

            try
            {
                using (SqlConnection conn = new SqlConnection(DbHelperSQL.ConnectionString))
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {

                        try
                        {
                            SqlCommand cmd = new SqlCommand("usp_Project_CreateTask", conn);
                            cmd.Transaction = trans;
                            foreach (SqlParameter parameter in parametersToCreateTask)
                            {
                                if (parameter != null)
                                {
                                    if ((parameter.Direction == ParameterDirection.InputOutput || parameter.Direction == ParameterDirection.Input) &&
                                        (parameter.Value == null))
                                    {
                                        parameter.Value = DBNull.Value;
                                    }
                                    cmd.Parameters.Add(parameter);
                                }
                            }
                            int IdTask = -1;
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                DataSet ds = new DataSet();

                                da.Fill(ds, "ds");
                                IdTask = Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]);
                                if (IdTask > 0)
                                {
                                    cmd.Parameters.Clear();
                                    cmd.CommandText = "usp_Project_Task_AddAEDetails";
                                    cmd.Parameters.Add(new SqlParameter("@IdTask", IdTask));
                                    cmd.Parameters.Add(new SqlParameter("@IdAgent", IdAgent));
                                    int returnvalue = cmd.ExecuteNonQuery();

                                }
                                else
                                {
                                    ExceptionLogger.LogException(new CRMException(String.Format("Error adding AE project task -  IdTask {0}", IdTask)));
                                    trans.Rollback();
                                }
                            }
                            trans.Commit();
                            return IdTask;

                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            ExceptionLogger.LogException(new CRMException("Error adding AE project task. Transaction try/catch", ex));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding AE project task", ex));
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
        public static bool AddProjectSubmission(int IdTask, string Comments, string AttachmentUrl, string AttachmentName, int IdAppUser)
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
    }
}
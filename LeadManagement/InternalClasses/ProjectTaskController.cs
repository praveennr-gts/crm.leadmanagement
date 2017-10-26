using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using System.Transactions;

namespace Gabriels.CRM.LeadManagement
{

    public class PMPAvaialability
    {
        public int IdStatus { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        

        public PMPAvaialability(DataRow Record)
        {
            IdStatus = Convert.ToInt32(Record["IdStatus"]);
            Name = Convert.ToString(Record["Name"]);
            Order = Convert.ToInt32(Record["Order"]);
           
        }
    }
    public class PMPDesigner
    {
        public int IdAppUser { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal PricePerHour { get; set; }
        public int IdAvailabilityStatus { get; set; }
        public string AvailabilityStatus { get; set; }
       
        public PMPDesigner(DataRow Record)
        {
            IdAppUser = Convert.ToInt32(Record["IdAppUser"]);
            FirstName = Convert.ToString(Record["FirstName"]);
            LastName = Convert.ToString(Record["LastName"]);
            PricePerHour = Convert.ToDecimal(Record["PricePerHour"]);
            IdAvailabilityStatus = Convert.ToInt32(Record["IdAvailabilityStatus"]);
            AvailabilityStatus = Convert.ToString(Record["AvailabilityStatus"]);
        }
    }

    public class PMPService
    {
        public int IdCategory { get; set; }
        public string CategoryName { get; set; }
        public int IdService { get; set; }
        public string ServiceName { get; set; }
        public string Description { get; set; }
        public string Notes { get; set; }
        public int PricePerHour { get; set; }
        public int? MinDuration { get; set; }
        public decimal Hours { get; set; }
        public int FixedDuration { get; set; }

        public PMPService(DataRow Record)
        {
            IdCategory = (Record.Table.Columns.Contains("IdCategory")) ? Convert.ToInt32(Record["IdCategory"]) : 0;
            CategoryName = (!Record.Table.Columns.Contains("CategoryName") || Record["CategoryName"] is DBNull) ? null : Convert.ToString(Record["CategoryName"]);
            IdService = (!Record.Table.Columns.Contains("IdService") || Record["IdService"] is DBNull) ? 0 : Convert.ToInt32(Record["IdService"]);
            ServiceName = (!Record.Table.Columns.Contains("ServiceName") || Record["ServiceName"] is DBNull) ? null : Convert.ToString(Record["ServiceName"]);
            Description = (!Record.Table.Columns.Contains("Description") || Record["Description"] is DBNull) ? null : Convert.ToString(Record["Description"]);
            Notes = (!Record.Table.Columns.Contains("Notes") || Record["Notes"] is DBNull) ? null : Convert.ToString(Record["Notes"]);
            PricePerHour = (!Record.Table.Columns.Contains("PricePerHour") || Record["PricePerHour"] is DBNull) ? 0 : Convert.ToInt32(Record["PricePerHour"]);
            MinDuration = (!Record.Table.Columns.Contains("MinDuration") || Record["MinDuration"] is DBNull) ?null: (int?)Convert.ToInt32(Record["MinDuration"]);
            Hours = (!Record.Table.Columns.Contains("Hours") || Record["Hours"] is DBNull) ? 0 : Convert.ToDecimal(Record["Hours"]);
            FixedDuration = (!Record.Table.Columns.Contains("FixedDuration") || Record["FixedDuration"] is DBNull) ? 0 : Convert.ToInt32(Record["FixedDuration"]);
            
        }
    }
    public static partial class ProjectTaskController
    {

        #region PMP_GetAvailabilityStatuses
        public static List<PMPAvaialability> PMPGetAvailabilityStatuses(int IdAppUser)
        {
            List<PMPAvaialability> pm_availability_status = new List<PMPAvaialability>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {

                DataSet pmAvailability = DbHelperSQL.RunProcedure("usp_PMP_GetAvailabilityStatuses", parameters.ToArray(), "pmAvailability");

                if (pmAvailability != null)
                {
                    pm_availability_status.AddRange(from DataRow record in pmAvailability.Tables[0].Rows select new PMPAvaialability(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error getting PMP Availability Statuses " + IdAppUser, ex));

            }
            return pm_availability_status;
        }

        #endregion

        #region PMP_GetServices
        public static List<PMPService> PMPGetServices(int IdAppUser)
        {
            List<PMPService> pm_services = new List<PMPService>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                
                DataSet pmServices = DbHelperSQL.RunProcedure("usp_PMP_GetServices", parameters.ToArray(), "pmpservices");

                if (pmServices != null)
                {
                    pm_services.AddRange(from DataRow record in pmServices.Tables[0].Rows select new PMPService(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error getting PMP Designers " + IdAppUser, ex));

            }
            return pm_services;
        }
        #endregion

        #region PMP_GetDesigners
        public static List<PMPDesigner> PMPGetDesigners(int IdAppUser)
        {
            List<PMPDesigner> pm_designers = new List<PMPDesigner>();
            List<SqlParameter> parameters = new List<SqlParameter> { new SqlParameter("@IdAppUser", IdAppUser) };
            try
            {
                DataSet pmDesigners = DbHelperSQL.RunProcedure("usp_PMP_GetDesigners", parameters.ToArray(), "PMPDesigners");

                if (pmDesigners != null)
                {
                    pm_designers.AddRange(from DataRow record in pmDesigners.Tables[0].Rows select new PMPDesigner(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error getting PMP Designers " + IdAppUser, ex));
            }
            return pm_designers;
        }
        #endregion


        #region PMP_GetProjectTasks
        public static List<ProjectTask> GetPMPTasks(int IdAppUser, string IdListing = null, int? Status = null)
        {
            List<ProjectTask> projectTasks = new List<ProjectTask>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@Status", Status)
                                            };
            try
            {
                string strSqlProcedureLog = "usp_PMP_GetTasks " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DataSet projects = DbHelperSQL.RunProcedure("usp_PMP_GetTasks", parameters.ToArray(), "projecttasks");

                if (projects != null)
                {
                    projectTasks.AddRange(from DataRow record in projects.Tables[0].Rows select new ProjectTask(record));
                }

            }
            catch (Exception ex)
            {
                if (ex.Message != "No Task found!") //raised by dbdev
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent Retrieving projects for {0} Error ", IdAppUser), ex));
                }

            }
            return projectTasks;
        }

        
        #endregion
    }
    public static partial class ProjectTaskController
    {
        #region GetTaskTransitions
        public static List<TaskTransition> GetTaskTransitions(int IdTask, int IdAppUser, string View)
        {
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
        public static List<ProjectTask> GetProjectTasks(int IdAppUser, string IdTaskType = null, string IdListing = null, int? Status = null)
        {
            List<ProjectTask> projectTasks = new List<ProjectTask>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@Status", Status),
                                                new SqlParameter("@IdTaskType", IdTaskType)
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
        public static List<int> AddProjectTasks(List<ProjectTask> Tasks, int IdAppUser, int IdWebsite) {
           try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    bool status = true;
                    List<int> newTasks = new List<int>();

                    foreach (ProjectTask tsk in Tasks)
                    {

                        int id = AddProjectTask(
                        tsk.IdListing,
                        tsk.Address,
                        IdWebsite,
                        tsk.Title,
                        tsk.Description,
                        tsk.Notes,
                        tsk.DueDate,
                        tsk.StartDate,
                        IdAppUser,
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
        public static int AddProjectTask(string IdListing, 
                                            string Address,
                                            int IdWebsite, 
                                            string Title, 
                                            string Description,
                                            string Notes,                                              
                                            string DueDate, 
                                            string StartDate,
                                            int CreatedBy,                                            
                                            int Type,
                                            int? IdTaskType,
                                            int? Reporter = null,
                                            int? Assignee = null,
                                            int? IdParentTask = null
                                            )
        {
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
                                            new SqlParameter("@CreatedBy", CreatedBy),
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

        //question 
        //usp_AOD_GetTaskStatus?
        //usp_Project_GetTaskStatuses - should return the status for AOD..
        //usp_Project_GetTaskStatuses 252

        #region GetProjectStatus
        public static List<KeyValuePair<int, string>> GetProjectStatus(int IdAppUser)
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
                        CompleteProjectTask(IdTask, IdSubmission,  null, IdAppUser); //remove the timispent - per Alex conv.

                    if (doContinue)
                    {
                        
                        if(TransitionTask(IdAppUser, IdTask, IdTransition) ){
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
            int TimeSpent,
            int IdAppUser) {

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
                        TransitionTask(IdAppUser, IdTask, IdTransition) ;
                       
                    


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
        public static int AddAEProjectTask(string IdAgent,
                                            string IdListing,
                                            string Address,
                                            int IdWebsite,
                                            string Title,
                                            string Description,
                                            string Notes,
                                            string DueDate,
                                            string StartDate,
                                            int CreatedBy,
                                            int Type,
                                            int? IdTaskType,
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
                    int idTask = AddProjectTask(IdListing, Address, IdWebsite, Title, Description, Notes, DueDate, StartDate, CreatedBy, Type, IdTaskType, Reporter, Assignee, IdParentTask);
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

        public static List<AppUserInfo> GetAEAppUsers(int IdAccount, int IdAccountGroup)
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

        
        //methods related to AOD Tasks 
        #region GetAvailableAssistants
        public static List<AODAssistant> GetAvailableAssistants(List<AODTaskRequest> taskRequests, int IdAppUser)
        {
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
        public static List<KeyValuePair<int, string>> GetAllAssistants(int IdAppUser)
        {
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
        public static List<AODAssistantAvailability> GetAssistantAvailabilityCalendarAdminView(int IdAppUser)
        {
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
        
        #region AODAssistantAvailabilityCalendar
        public static List<AODAssistantAvailability> AODAssistantAvailabilityCalendar(int IdAppUser)
        {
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

        public static bool AddAssistantAvailability(string AuthenticationToken, int IsRepeat, int RepeatType, string StartDateTime, string EndDateTime, int AvailabilityType)
        {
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
        public static bool ReAssignTask(int IdTask, int NewAssigneeId, int IdAppUser) {
            string strSqlProcedureLog = "";
            try
            {

                List<SqlParameter> parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@IdTask", IdTask),
                                                   new SqlParameter("@IdAppUser", IdAppUser),
                                                   new SqlParameter("@NewAssigneeId", NewAssigneeId)

                                               };
                strSqlProcedureLog = "usp_Project_ReAssignTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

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
        

        #region AutomaticReassign  
        public static bool RejectAODTask(int IdTask, int IdAppUser)
        {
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
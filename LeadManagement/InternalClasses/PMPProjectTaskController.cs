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
    public class PMPExtraOption
    {
        public int IdExtraOption { get; set; }
        public int IdPackage { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public PMPExtraOption(DataRow Record)
        {
            IdExtraOption = Convert.ToInt32(Record["IdExtraOption"]);
            IdPackage = Convert.ToInt32(Record["IdPackage"]);
            Name = Convert.ToString(Record["Name"]);
            Price = Convert.ToDecimal(Record["Price"]);

        }
    }

    public class PMPackage
    {
        public int IdPackage { get; set; }
        public string  PackageName { get; set; }
        public string ServiceName { get; set; }
        public decimal Price { get; set; }
        public string Notes { get; set; }
        public PMPackage(DataRow Record)
        {
            IdPackage = Convert.ToInt32(Record["IdPackage"]);
            PackageName = Convert.ToString(Record["PackageName"]);
            ServiceName = Convert.ToString(Record["ServiceName"]);
            Price = Convert.ToDecimal(Record["Price"]);
            Notes = (!Record.Table.Columns.Contains("Notes") || Record["Notes"] is DBNull) ? null : Convert.ToString(Record["Notes"]);
        }
    }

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
            MinDuration = (!Record.Table.Columns.Contains("MinDuration") || Record["MinDuration"] is DBNull) ? null : (int?)Convert.ToInt32(Record["MinDuration"]);
            Hours = (!Record.Table.Columns.Contains("Hours") || Record["Hours"] is DBNull) ? 0 : Convert.ToDecimal(Record["Hours"]);
            FixedDuration = (!Record.Table.Columns.Contains("FixedDuration") || Record["FixedDuration"] is DBNull) ? 0 : Convert.ToInt32(Record["FixedDuration"]);

        }
    }
    public static partial class ProjectTaskController
    {
        #region PMP_GetProjectStatus
        [RequiresAuthentication]
        public static List<KeyValuePair<int, string>> PMP_GetProjectStatus()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<KeyValuePair<int, string>> projectStatus = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                DataSet statusDS = DbHelperSQL.RunProcedure("usp_PMP_GetTaskStatuses", parameters, "statusPMP");
                if (statusDS != null)
                {
                    projectStatus.AddRange(from DataRow record in statusDS.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt32(record["IdStatus"]), Convert.ToString(record["Name"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM PMP Project Statuses for {0} user Error ", IdAppUser), ex));

            }
            return projectStatus;
        }
        #endregion

        #region PMP_GetAvailabilityStatuses
        [RequiresAuthentication]
        public static List<PMPAvaialability> PMPGetAvailabilityStatuses()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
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
        [RequiresAuthentication]
        public static List<PMPService> PMPGetServices()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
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
                ExceptionLogger.LogException(new CRMException("Error getting PMP Services " + IdAppUser, ex));

            }
            return pm_services;
        }
        #endregion

        #region GetTaskPropertyWebsiteDomain 
        [RequiresAuthentication]
        public static string GetTaskPropertyWebsiteDomain(int IdTask)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@IdAppUser", IdAppUser)
                                       };
                DataSet pmDomain = DbHelperSQL.RunProcedure("usp_PMP_GetTaskPropertyWebsiteDomain ", parameters.ToArray(), "PMDomain");

                if (pmDomain != null && pmDomain.Tables != null && pmDomain.Tables.Count > 0 && pmDomain.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToString(pmDomain.Tables[0].Rows[0]["WebsiteDomain"]);

                }
            }

            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error in GetTaskPropertyWebsiteDomain " + IdAppUser, ex));
            }
            return null;
        }
        #endregion

        #region PMP_GetDesigners
        [RequiresAuthentication]
        public static List<PMPDesigner> PMPGetDesigners()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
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


        #region PMP_GetDesignerAvailabilityStatus
        [RequiresAuthentication]
        public static int PMPGetDesignerAvailabilityStatus()
		{
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            var parameters = new[] { (IDataParameter)new SqlParameter("@IdAppUser", IdAppUser) };

			try
			{
				var odrAvailabilityStatus = DbHelperSQL.RunProcedure("usp_PMP_GetDesignerAvailabilityStatus", parameters);

				if (odrAvailabilityStatus.Read())
				{
					return (int) odrAvailabilityStatus["IdStatus"];
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Error getting Designer's availability status:" + IdAppUser, ex));
			}
			
			return -1;
		}

		#endregion
		
		#region PMP_SetDesignerAvailabilityStatus
     
    [RequiresAuthentication]
    public static int PMPSetDesignerAvailabilityStatus(int IdAvailabilityStatus)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            var parameters = new[]
			{
				(IDataParameter)new SqlParameter("@IdAppUser", IdAppUser),
				new SqlParameter("@IdAvailabilityStatus", IdAvailabilityStatus)
			};

			try
			{
				var dataReader = DbHelperSQL.RunProcedure("usp_PMP_SetDesignerAvailabilityStatus", parameters.ToArray());

				if (dataReader.Read())
					return dataReader.GetInt32(0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Error getting Designer's availability status:" + IdAppUser, ex));
			}

			return IdAvailabilityStatus;
		}

        #endregion


        #region PMP_GetProjectTasks
        [RequiresAuthentication]
        public static List<ProjectTask> GetPMPTasks(string IdListing = null, int? Status = null, bool? ExcludeClosedTasks = false)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<ProjectTask> projectTasks = new List<ProjectTask>();
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@Status", Status),
												new SqlParameter("@ExcludeClosedTasks", ExcludeClosedTasks)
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

        #region PMP_AddPackageRequest
        [RequiresAuthentication]
        public static int PMP_AddPackageRequest(string IdListing,
                                            string Address,
                                            string Notes,
                                            int IdPackage,
                                            int Assignee, 
                                            string ExtraOptions,
                                            string SelectedImages,
                                            string CustomUrl,
                                            int BrochurePrice = 0, 
                                            int ColistingAgent = 0) {
            var currentUser = AuthenticationManager.CurrentUser;
            int CreatedBy = currentUser.IdAppUser;
            List<SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            new SqlParameter("@CreatedBy", CreatedBy),
                                            new SqlParameter("@Assignee", Assignee),
                                            new SqlParameter("@IdPackage", IdPackage),
                                            new SqlParameter("@ExtraOptions", ExtraOptions),
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@Address", Address),
                                            new SqlParameter("@CustomUrl", CustomUrl),
                                            new SqlParameter("@ImagesList", SelectedImages),
                                            new SqlParameter("@Notes", Notes)
                                       };
                      
            parameters.Add(new SqlParameter { SqlDbType = SqlDbType.Bit, Value = BrochurePrice,  ParameterName = "@IncludePriceOnBrochure" });
            parameters.Add(new SqlParameter { SqlDbType = SqlDbType.Bit, Value = ColistingAgent, ParameterName = "@IncludeCoListingAgent" });

            string strSqlProcedureLog = "usp_PMP_CreatePackageRequest " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
            
            
            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_PMP_CreatePackageRequest", parameters.ToArray(), "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding PMP task", ex));
            }
            return -1;
            
        
    }
        #endregion

        #region PMP_AddServicesRequest
        [RequiresAuthentication]
        public static int PMP_CreateALaCarteRequest(string IdListing,
                                            string Address,
                                            int Assignee,
                                            string Services)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int CreatedBy = currentUser.IdAppUser;
            List<SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            new SqlParameter("@CreatedBy", CreatedBy),
                                            new SqlParameter("@Assignee", Assignee),
                                            new SqlParameter("@Services", Services),
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@Address", Address)
                                       };

          
            string strSqlProcedureLog = "usp_PMP_CreateALaCarteRequest " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
            

            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_PMP_CreateALaCarteRequest", parameters.ToArray(), "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding ALaCarte task", ex));
            }
            return -1;
            


        }
        #endregion

        #region  PMP_ExtraOptions
        [RequiresAuthentication]
        public static List<PMPExtraOption> PMP_ExtraOptions() {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<PMPExtraOption> opts = new List<PMPExtraOption>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                DataSet dsoptions = DbHelperSQL.RunProcedure("usp_PMP_GetPackageExtraOptions", parameters, "options");
                if (dsoptions != null)
                {
                    opts.AddRange(from DataRow record in dsoptions.Tables[0].Rows select new PMPExtraOption(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM PMP_ExtraOptions for {0} user Error ", IdAppUser), ex));

            }
            return opts;
        }
        #endregion

        #region  PMP_GetPackages
        [RequiresAuthentication]
        public static List<PMPackage> PMP_GetPackages()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<PMPackage> packages = new List<PMPackage>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                DataSet dspackages = DbHelperSQL.RunProcedure("usp_PMP_GetPackages", parameters, "packages");
                if (dspackages != null)
                {
                    packages.AddRange(from DataRow record in dspackages.Tables[0].Rows select new PMPackage(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM PMP_GetPackages for {0} user Error ", IdAppUser), ex));

            }
            return packages;
        }
        #endregion

        #region PMP_GetListingHasPackageRequest
        [RequiresAuthentication]
        public static bool PMP_GetListingHasPackageRequest(string IdListing )
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@IdAppUser", IdAppUser)
                                       };

            string strSqlProcedureLog = "usp_PMP_getListingHasPackageRequest " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
            
            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_PMP_getListingHasPackageRequest", parameters.ToArray(), "ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"])) > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Error getting if listing has package {0}, user {1}", IdListing, IdAppUser), ex));
            }
            return false;


        }
        #endregion

        #region AcceptRequestPM
        [RequiresAuthentication]
        public static bool AcceptRequestPM(int IdTask,  int IdTransition)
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
                    strSqlProcedureLog = "usp_PMP_acceptRequest " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                    ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                    DataSet ds = DbHelperSQL.RunProcedure("usp_PMP_acceptRequest", parameters.ToArray(), "ds");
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

        #region RejectRequestPM
        [RequiresAuthentication]
        public static bool RejectRequestPM(int IdTask)
		{
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            string strSqlProcedureLog = "";
			try
			{

				var parameters = new [] {
										(IDataParameter) new SqlParameter("@IdTask", IdTask),
										(IDataParameter) new SqlParameter("@IdAppUser", IdAppUser)
									};

				strSqlProcedureLog = "usp_PMP_AutomaticReassign " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
				ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

				DbHelperSQL.RunProcedure("usp_PMP_AutomaticReassign", parameters);

				return true;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("usp_PMP_AutomaticReassign   Error [{1}]", strSqlProcedureLog), ex));

			}

			return false;
		}

        #endregion

        #region CloseRequestPM

        [RequiresAuthentication]
        public static bool CloseRequestPM(int IdTask, int IdTransition)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            string strSqlProcedureLog = "";
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {

                    if (TransitionTask(IdTask, IdTransition))
                    {
                        if (ProjectTaskController.CheckAndUpdateParentTaskStatus(IdTask, IdAppUser) == 0)
                        {
                            tran.Complete();
                            return true;
                        }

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

        #region CancelRequestPM
        [RequiresAuthentication]
        public static bool CancelRequestPM(int IdTask,int IdTransition)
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
                    strSqlProcedureLog = "usp_PMP_CancelParentTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                    ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                    DataSet ds = DbHelperSQL.RunProcedure("usp_PMP_CancelParentTask", parameters.ToArray(), "ds");

                    if (TransitionTask(IdAppUser, IdTask, IdTransition))
                    {

                        if (ProjectTaskController.CheckAndUpdateParentTaskStatus(IdTask, IdAppUser) == 0)
                        {
                            tran.Complete();
                            return true;
                        }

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

        #region ReAssignTaskPM 
        [RequiresAuthentication]
        public static bool ReAssignTaskPM(int IdTask,  int NewAssigneeId)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            string strSqlProcedureLog = "";
            try
            {

                List<SqlParameter> parameters = new List<SqlParameter>()
                                               {
                                                   new SqlParameter("@IdTask", IdTask),
                                                   new SqlParameter("@NewAssigneeId", NewAssigneeId),
                                                   new SqlParameter("@IdAppUser", IdAppUser)

                                               };
                //strSqlProcedureLog = "usp_PMP_ReassignParentTask " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                //ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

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

        #region CompleteWithTimePM

        [RequiresAuthentication]
        public static bool CompleteWithTimePM(int IdTask,
            int IdTransition,
            string Comments,
            int TimeSpent)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {

                    int? IdSubmission = null;
                    bool doContinue = true;

                    bool skipSubmission = String.IsNullOrEmpty(Comments);

                    if (!skipSubmission)
                    {
                        //create submission
                        IdSubmission = ProjectTaskController.AddProjectSubmission(IdTask, Comments, null, null, IdAppUser);
                        doContinue = (IdSubmission > 0);
                    }
                    //log the reviews

                    doContinue = doContinue &&
                        LogTaskWork(IdTask, TimeSpent, IdAppUser, Comments);

                    if (doContinue)
                    {

                        if (TransitionTask(IdTask, IdTransition))
                        {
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

        #region AddProjectSubmissionPM
        [RequiresAuthentication]
        public static int AddProjectSubmissionPM(int IdTask,  int IdTransition, string Comments, string AttachmentUrl, string AttachmentName, int TimeSpent, int? IsFinal)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            string strSqlProcedureLog = "";
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    int IdSubmission = AddProjectSubmission(IdTask, Comments, AttachmentUrl, AttachmentName,  IsFinal);
                    bool doContinue = IdSubmission > 1;
                    if(TimeSpent>0)
                        doContinue = doContinue && LogTaskWork(IdTask, TimeSpent, IdAppUser, Comments);
                    if (doContinue && TransitionTask(IdTask, IdTransition))
                    {
                        tran.Complete();
                        return IdSubmission;

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_Project_CreateSubmission   Error [{1}]", strSqlProcedureLog), ex));

            }
            return -1;
        }

        #endregion

        #region CheckAndUpdateParentTaskStatus 
        public static int CheckAndUpdateParentTaskStatus(int IdTask, int IdAppUser)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@IdAppUser", IdAppUser)
                                       };

            try
            {
                string strSqlProcedureLog = "usp_PMP_CheckAndUpdateParentTaskStatus " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException("--- CheckAndUpdateParentTaskStatus --- " + strSqlProcedureLog));

                DataSet ds = DbHelperSQL.RunProcedure("usp_PMP_CheckAndUpdateParentTaskStatus", parameters, "ds");
                return Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error check and update parent task status project submission", ex));
            }
            return -1;
        }

        #endregion

        #region  GetPackageUploadPdfs
        public static List<Attachment> GetPackageUploadPdfs(int IdTask, int IdAppUser)
        {
            List<Attachment> attachments = new List<Attachment>();               
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdTask", IdTask),
                                                new SqlParameter("@IdAppUser", IdAppUser)
                                            };
            try
            {
                string strSqlProcedureLog = "usp_PMP_GetPackageUploadPdfs " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                DataSet dsattachments = DbHelperSQL.RunProcedure("usp_PMP_GetPackageUploadPdfs", parameters, "attachments");
                if (dsattachments != null)
                {
                    attachments.AddRange(from DataRow record in dsattachments.Tables[0].Rows select new Attachment(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Get Package Upload Pdfs for {0} Error ", IdTask), ex));

            }
            return attachments;
        }
        #endregion

        #region ImportToListingDocumentsPM
        [RequiresAuthentication]
        public static int ImportToListingDocumentsPM(int IdTask, int IdTransition)
        {
            //we will get final submission
            //and then call createlisting document
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            string strSqlProcedureLog = "";
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    bool doContinue = true;
                    List<ProjectSubmission> finalSubmission = GetProjectSubmissions(IdTask, 1);
                    if(finalSubmission.Count > 0)
                    {
                        List<Attachment> attachments = finalSubmission[0].Attachments;
                        if (attachments.Count > 0)
                        {
                            foreach(Attachment atch in attachments)
                            {
                                if (CreateListingDocument(IdTask, IdAppUser, atch.Name, atch.Url) < 0)
                                    doContinue = false;
                            }
                            
                            
                        }

                    }else
                    {
                        doContinue = false;
                    }                
                    
                    if (doContinue && TransitionTask(IdTask, IdTransition))
                    {
                        tran.Complete();
                        return 1;

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_Project_CreateSubmission   Error [{1}]", strSqlProcedureLog), ex));

            }
            return -1;
        }
        #endregion

        #region CreateListingDocument

        public static int CreateListingDocument(int IdTask, int IdAppUser, string DocumentName, string DocumentUrl)
        {
           List <SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            new SqlParameter("@IdTask", IdTask),
                                            new SqlParameter("@DocumentName", DocumentName),
                                            new SqlParameter("@DocumentUrl", DocumentUrl),
                                            new SqlParameter("@IdAppUser", IdAppUser)
                                       };
          

            string strSqlProcedureLog = "usp_PMP_CreateListingDocuments " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- usp_PMP_CreateListingDocuments --- " + strSqlProcedureLog));

            try
            {

                DbHelperSQL.RunProcedure("usp_PMP_CreateListingDocuments", parameters.ToArray(), "ds");
                return 1; 
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error Creating Listing Documents", ex));
            }
            return -1;
        }

        #endregion

    }

}
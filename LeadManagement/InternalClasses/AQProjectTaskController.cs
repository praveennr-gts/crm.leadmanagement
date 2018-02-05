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
 
    public static partial class ProjectTaskController
    {
    
        #region AQ_GetProjectTasks
        public static List<ProjectTask> GetAQTasks(int IdAppUser, string IdListing = null, int? Status = null, bool? ExcludeClosedTasks = false)
        {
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
                string strSqlProcedureLog = "usp_AQ_GetTasks " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DataSet projects = DbHelperSQL.RunProcedure("usp_AQ_GetTasks", parameters.ToArray(), "aqprojecttasks");

                if (projects != null)
                {
                    projectTasks.AddRange(from DataRow record in projects.Tables[0].Rows select new ProjectTask(record));
                }

            }
            catch (Exception ex)
            {
                if (ex.Message != "No Task found!") //raised by dbdev
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("CRM User Retrieving approval queue requests for {0} Error ", IdAppUser), ex));
                }

            }
            return projectTasks;
        }


        #endregion
        

    }

}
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
        public static List<ProjectTask> GetProjectTasks(int IdAppUser)
        {
            List<ProjectTask> projectTasks = new List<ProjectTask>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser)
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
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Agent Retrieving projects for {0} Error ", IdAppUser), ex));

            }
            return projectTasks;
        }
              

        public static bool AddProjectTask(string IdAgent, string IdListing, string Title, string Description, string Assignee, string DueDate, string CreatedBy)
        {
            List<SqlParameter> parameters = new List<SqlParameter>
                                       {
                                            new SqlParameter("@IdAgent", IdAgent),
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@Title", Title),
                                            new SqlParameter("@Description", Description),
                                            new SqlParameter("@Assignee", Assignee),
                                            new SqlParameter("@DueDate", DueDate),
                                            new SqlParameter("@CreatedBy", CreatedBy)                                            
                                       };
            SqlParameter p = new SqlParameter();
            p.SqlDbType = SqlDbType.Bit;
            p.Value = 0;
            p.ParameterName = "@IsAutoCreated";
            parameters.Add(p);
        
            try
            {
                
                DataSet ds = DbHelperSQL.RunProcedure("usp_AE_ProjectManager_CreateTask", parameters.ToArray(),"ds");
                return (Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) == 1);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Error adding project task", ex));
            }            
            return false;
        }
        /*public static Deal GetDeal(int IdDeal, Website Website, string AuthenticationToken)
{
Deal deal = null;
SqlParameter[] parameters = new SqlParameter[]
                          {
                              new SqlParameter("@IdDeal", IdDeal),
                              new SqlParameter("@AuthenticationToken", AuthenticationToken),
                          };
try
{
DataSet dealSet = DbHelperSQL.RunProcedure("usp_CRM_GetDealById", parameters, "deal");
if (dealSet != null)
{
  deal = new Deal(dealSet.Tables[0].Rows[0], Website.WebsiteUrl);
}

}
catch (Exception ex)
{
ExceptionLogger.LogException(
  new CRMException(String.Format("CRM Agent Retrieving deal IdDeal {0} Error ", IdDeal), ex));

}
return deal;
}*/
        #endregion
    }
}
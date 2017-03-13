using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public class AEProject
    {

        public int IDAEProject { get; set; }
        public string GroupName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }  

        public AEProject(DataRow Record)
        {
            this.IDAEProject = Convert.ToInt32(Record["IDAEProject"]);
            this.GroupName = Convert.ToString(Record["GroupName"]);
            this.Name = Convert.ToString(Record["Name"]);
            this.Description = Convert.ToString(Record["Description"]);
           
        }
    }
    public class AEProjectController {
        public static bool AppendAEProjectLog(int IdAppUser, int IdAEProject, 
            string Description, 
            int TimeSpent, 
            string InteractionVia, 
            int ProjectValue,
            string ProjectFiles,
            string ProjectUrls,
            string Category, 
            string IdAgents, 
            string IdListings, 
            int Rating, 
            string Comments,
            string IsCharged,
            string ShowOnListingReport)
        {
            string strSqlProcedureLog = "";
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdAEProject", IdAEProject),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@TimeSpent", TimeSpent),
                                                new SqlParameter("@InteractionVia", InteractionVia),
                                                new SqlParameter("@ProjectValue", ProjectValue),
                                                new SqlParameter("@ProjectFiles", ProjectFiles),
                                                new SqlParameter("@ProjectUrls", ProjectUrls),
                                                new SqlParameter("@Category", Category),
                                                new SqlParameter("@IdAgents", IdAgents),
                                                new SqlParameter("@IdListings", IdListings),
                                                new SqlParameter("@Rating", Rating),
                                                new SqlParameter("@Comments",Comments),
                                                new SqlParameter("@IsCharged",IsCharged),
                                                new SqlParameter("@ShowOnListingReport", ShowOnListingReport)
                                            };
            try
            {
                strSqlProcedureLog = "usp_Custom_KuperSIR_AppendAEProjectLog " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Custom_KuperSIR_AppendAEProjectLog", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AEProjectController  {0}", strSqlProcedureLog), ex));
            }
            return false;
            
        }
    }




}
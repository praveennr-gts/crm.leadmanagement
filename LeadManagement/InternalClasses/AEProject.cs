using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.Utilities;
// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
    public class AEProject
    {

        public int IdaeProject { get; set; }
        public string GroupName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public AEProject(DataRow record)
        {
            IdaeProject = Convert.ToInt32(record["IDAEProject"]);
            GroupName = Convert.ToString(record["GroupName"]);
            Name = Convert.ToString(record["Name"]);
            Description = Convert.ToString(record["Description"]);

        }
    }

    public class AEProjectController {
        [RequiresAuthenticationAttribute]
        public static bool AppendAEProjectLog(int idAeProject, string description, int timeSpent, string interactionVia, int projectValue,
            string projectFiles, string projectUrls, string category, string idAgents, string idListings, int rating, string comments, string isCharged, string showOnListingReport)
        {
            var currentUser = ApplicationUser.Current;
            int idAppUser = currentUser.IdAppUser; 


            string strSqlProcedureLog = "";
            IDataParameter[] parameters = {
                                            new SqlParameter("@IdAppUser", idAppUser),
                                            new SqlParameter("@IdAEProject", idAeProject),
                                            new SqlParameter("@Description", description),
                                            new SqlParameter("@TimeSpent", timeSpent),
                                            new SqlParameter("@InteractionVia", interactionVia),
                                            new SqlParameter("@ProjectValue", projectValue),
                                            new SqlParameter("@ProjectFiles", projectFiles),
                                            new SqlParameter("@ProjectUrls", projectUrls),
                                            new SqlParameter("@Category", category),
                                            new SqlParameter("@IdAgents", idAgents),
                                            new SqlParameter("@IdListings", idListings),
                                            new SqlParameter("@Rating", rating),
                                            new SqlParameter("@Comments",comments),
                                            new SqlParameter("@IsCharged",isCharged),
                                            new SqlParameter("@ShowOnListingReport", showOnListingReport)
                                        };

            try
            {
                strSqlProcedureLog = "usp_Custom_KuperSIR_AppendAEProjectLog " + string.Join(" ,", parameters.Select(T => string.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                int rowsAffected;
                
				DbHelperSQL.RunProcedure("usp_Custom_KuperSIR_AppendAEProjectLog", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(string.Format("AEProjectController  {0}", strSqlProcedureLog), ex));
            }
            return false;
            
        }

		public static List<AEProject> GetAEProjectConfig()
		{

			var config = new List<AEProject>();
			try
			{
				var configurationData = DbHelperSQL.RunProcedure("usp_Configuration_KuperSIR_AEProject", new IDataParameter[] { }, "agents");
				if (configurationData != null && configurationData.Tables.Count > 0 && configurationData.Tables[0].Rows.Count > 0)
				{
					config.AddRange(from DataRow record in configurationData.Tables[0].Rows select new AEProject(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException("usp_Configuration_KuperSIR_AEProject  {0} Error ", ex));
			}
			return config;
		}

		public static List<AETaskType> GetAETaskType()
		{
			var types = new List<AETaskType>();
			try
			{
				var configurationData = DbHelperSQL.RunProcedure("usp_Configuration_KuperSIR_AEProject", new IDataParameter[] { }, "aetasktype");
				if (configurationData != null && configurationData.Tables.Count > 0 && configurationData.Tables[0].Rows.Count > 0)
				{
					types.AddRange(from DataRow record in configurationData.Tables[0].Rows select new AETaskType(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("usp_Configuration_KuperSIR_AEProject  {0} Error ", ex));
			}
			return types;
		}

	}
    
}
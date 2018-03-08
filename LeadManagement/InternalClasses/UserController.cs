using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.Utilities;
using Gabriels.CRM.LeadCore;
using System.Security.Cryptography;
using System.Text;
using LeadManagement.InternalClasses;


namespace Gabriels.CRM.LeadManagement
{
    
    public static class UserController
    {
        #region helper methods
        private static List<AgentInfo> GetDbAgents(string IdAgent, int IdAccountGroup, int IdAccount, bool SetToken = false,  int Mode = 10)
        {
            var agents = new List<AgentInfo>();

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAgent", IdAgent),
                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                new SqlParameter("@IdAccount", IdAccount),
                new SqlParameter("@Mode", Mode)
            };

            try
            {
                var agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
                if (agentslist != null)
                {
                    agents.AddRange(from DataRow record in agentslist.Tables[0].Rows select new AgentInfo(record, SetToken));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("CRM UserController.GetDBAgents {0} Error", IdAccount), ex));
            }

            return agents;
        }
        #endregion
        [RequiresAuthentication]
        public static List<AgentInfo> GetAgents()
        {
            var currentUser = ApplicationUser.Current;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            return GetDbAgents(IdAgent, IdAccountGroup, IdAccount);
        }
        [RequiresAuthentication]
        public static List<AgentInfo> GetBrokerAgents()
        {
            var currentUser = ApplicationUser.Current;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            return GetDbAgents(null, IdAccountGroup, IdAccount);
        }
        [RequiresAuthentication]
        public static List<AgentInfo> GetRegisteredAgents()
        {
            var currentUser = ApplicationUser.Current;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            return GetDbAgents(IdAgent, IdAccountGroup, IdAccount, (currentUser.RecordType != RecordType.Agent));
        }
        [RequiresAuthentication]
        public static List<Dictionary<string, object>> GetDBAgentsAllFields()
        {
            var currentUser = ApplicationUser.Current;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            var agents = new List<Dictionary<string, object>>();

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAgent", IdAgent),
                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                new SqlParameter("@IdAccount", IdAccount)
            };

            try
            {
                var agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
                if (agentslist != null)
                {
                    var dt = agentslist.Tables[0];
                    var columns = dt.Columns.Cast<DataColumn>()
                        .Select(x => x.ColumnName)
                        .ToList();

                    agents.AddRange(from DataRow record in dt.Rows select columns.ToDictionary(c => c, c => record[c]));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("CRM UserController.GetDBAgentsAllFields {0} Error", IdAccount), ex));

            }

            return agents;
        }
        [RequiresAuthentication]
        public static List<OfficeInfo> GetOffices()
        {
            var currentUser = ApplicationUser.Current;
            int IdWebsite = currentUser.Website.IdWebsite;
            
            var offices = new List<OfficeInfo>();

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdWebsite", IdWebsite)
            };

            try
            {
                var officeslist = DbHelperSQL.RunProcedure("usp_CRM_GetClientOffice", parameters, "offices");
                if (officeslist != null)
                {
                    offices.AddRange(from DataRow record in officeslist.Tables[0].Rows select new OfficeInfo(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("CRM GetOffices {0} Error",IdWebsite), ex));
            }

            return offices;
        }

        [RequiresAuthentication]
        public static string GetAgentCMSWebsiteUrl()
        {
            var currentUser = ApplicationUser.Current;
            if (currentUser.RecordType == RecordType.Broker)
                return null;

            int IdAppUser = currentUser.IdAppUser;
            string AuthenticationToken = currentUser.Token;
            int IdWebsite = currentUser.Website.IdWebsite;
            string IdUser = currentUser.IdUser;

            IDataParameter[] parameters = { new SqlParameter("@AuthenticationToken", AuthenticationToken) };

            try
            {
                var website = DbHelperSQL.RunProcedure("usp_CRM_Kuper_GetAgentWebsite", parameters, "agentwebsite");
                if (website != null && website.Tables.Count > 0 && website.Tables[0].Rows.Count > 0)
                {
                    var websiteUrl = Convert.ToString(website.Tables[0].Rows[0]["WebsiteURL"]);
                    var secretKey = "ILkaserHLzposyhelAAsTLSDTtreiSZxMUyr";
                    var urlFormat = "{0}/authenticate?idagent={1}-a-{2}&time={3}&passcode={4}";
                    var timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm");
                    var s = string.Format("{0}-a-{1}|{2}|{3}", IdWebsite, IdUser, timestamp, secretKey);

                    var md5Hasher = MD5.Create();
                    // Convert the input string to a byte array and compute the hash.
                    var hashBytes = md5Hasher.ComputeHash(Encoding.Default.GetBytes(s));
                    // Create a new StringBuilder to collect the bytes
                    // and create a string.
                    var sBuilder = new StringBuilder();
                    // Loop through each byte of the hashed data 
                    // and format each one as a hexadecimal string.
                    foreach (var b in hashBytes)
                    {
                        sBuilder.Append(b.ToString("x2"));
                    }

                    // Return the hexadecimal string.
                    var hash = sBuilder.ToString();
                    return string.Format(urlFormat, websiteUrl, IdWebsite, IdUser, timestamp, hash);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("GetAgentCMSWebsiteUrl {0} Error", AuthenticationToken), ex));
            }

            return null;
        }

        [RequiresAuthentication]
        public static bool AppendAgentBlogLog(string idAgentPassed, string websiteUrl, string username, string password)
        {
            var currentUser = ApplicationUser.Current;
            idAgentPassed = (currentUser.RecordType == RecordType.Agent) ?
                currentUser.IdUser : idAgentPassed;
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAgent", idAgentPassed),
                new SqlParameter("@AgentBlogUrl", websiteUrl),
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password)
            };

            try
            {
                int rowsAffected;
                DbHelperSQL.RunProcedure("usp_TMP_BHHSNJ_AppendAgentBlogLog", parameters, out rowsAffected);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(
                        string.Format("CRM AppendAgentBlogLog {0},{1},{2},{3} Error ", idAgentPassed, websiteUrl, username, password), ex));

            }

            return false;
        }

        [RequiresAuthentication]
        public static AgentBlog GetAgentBlog(int idAppUserPassed)
        {
            //we will override the parameter with curLoginUser IdUser if it is Agent
            var currentUser = ApplicationUser.Current;
            idAppUserPassed = (currentUser.RecordType==RecordType.Agent)?
                currentUser.IdAppUser : idAppUserPassed;
            
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAppUser", idAppUserPassed)
            };

            var ab = new AgentBlog(-1);
            try
            {
                var agentBlog = DbHelperSQL.RunProcedure("usp_TMP_BHHSNJ_GetAgentBlogByIdAppUser", parameters, "blog");
                if (agentBlog != null && agentBlog.Tables.Count > 0 && agentBlog.Tables[0].Rows.Count > 0)
                {
                    ab = new AgentBlog(agentBlog.Tables[0].Rows[0]);
                }
                else
                {
                    ab = new AgentBlog(-10);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("CRM GetAgentBlog {0} Error", idAppUserPassed), ex));
            }

            return ab;
            
        }

        [RequiresAuthentication]
        public static Dictionary<string, object> GetRenderContext()
        {
            var currentUser = ApplicationUser.Current;
            string AuthenticationToken = currentUser.Token;
            int IdAppUser = currentUser.IdAppUser;
            var renderContext = new Dictionary<string, object>();
            IDataParameter[] parameters =
            {
                new SqlParameter("@AuthenticationToken", AuthenticationToken)
            };

            try
            {
                var result = DbHelperSQL.RunProcedure("usp_Utility_GetAgentByAuthenticationToken", parameters, "record");


                if (result != null && result.Tables.Count > 0)
                {
                    renderContext =
                        result.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>()
                            .ToDictionary(column => column.ColumnName, column => result.Tables[0].Rows[0][column.ColumnName]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("UserController.GetRenderContext for IdAppUser {0} Error ", IdAppUser), ex));
            }

            return renderContext;
        }
        [RequiresAuthentication]
        public static string GetPropertyWebsiteURL()
        {

            var currentUser = ApplicationUser.Current;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            var url = "";

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                new SqlParameter("@IdAccount", IdAccount)
            };

            try
            {
                var result = DbHelperSQL.RunProcedure("usp_Configuration_PropertyWebsite", parameters, "record");

                if (result != null && result.Tables[0] != null)
                {
                    url = Convert.ToString(result.Tables[0].Rows[0]["GeneratePropertyWebsiteAPI"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("UserController.GetPropertyWebsiteURL User {0} Error ", IdAppUser), ex));
            }

            return url;
        }

        [RequiresAuthentication]
        public static Dictionary<string, List<KeyValuePair<string, string>>> GetSearchFilters()
        {
            var currentUser = ApplicationUser.Current;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            Website Website = currentUser.Website;

            return EndecaUtility.GetWebsiteFilters(Website.IdWebsite, IdAccount, IdAccountGroup);
        }
     

    }
}
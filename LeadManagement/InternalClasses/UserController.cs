using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;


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

        public static Dictionary<string, object> GetXpressDocsSSOConfigurationByIssuer(string Issuer)
        {
            // we should change the function to return idwebsite (or IdAccount, IdAccountGroup) and XD SSO URL
            // the IdWebsite we can validate against the logged user ...
            // how to convert this task to async - can we use new AccountDAL for it? 

            Dictionary<string, object> config = new Dictionary<string, object>();
            config.Add("XpressDocsSSOUrl", "https://www.stage.xpressdocs.com/next/sso/saml.php?company=289PRUDENT");
            config.Add("XpressDocsOrderPrintUrlTemplate", "https://www.stage.xpressdocs.com/next/web_services/restful/distribution.php?uuid={0}&order={1}");
            config.Add("IdWebsite", 526);
            config.Add("IdAccount", 537);
            config.Add("IdAccountGroup", 526);
            return config;
            //if not found return null;
        }
        [RequiresAuthentication]
        public static Dictionary<string, object> GetXpressDocsSSOConfiguration()
        {
            // we should change the function to return idwebsite (or IdAccount, IdAccountGroup) and XD SSO URL
            // the IdWebsite we can validate against the logged user ...
            // how to convert this task to async - can we use new AccountDAL for it? 
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
           
            //we need procedure

            Dictionary<string, object> config = new Dictionary<string, object>();
            config.Add("XpressDocsSSOUrl", "https://www.stage.xpressdocs.com/next/sso/saml.php?company=289PRUDENT");
            config.Add("XpressDocsOrderPrintUrlTemplate", "https://www.stage.xpressdocs.com/next/web_services/restful/distribution.php?uuid={0}&order={1}");
            config.Add("IdWebsite", 526);
            config.Add("IdAccount", 537);
            config.Add("IdAccountGroup", 526);
            return config;
            //if not found return null;
        }

        [RequiresAuthentication]
        public static AppUserInfo UpdateAppUser(int IdAppUserPassed, int? IdPermissionGroup, bool Active, string Password, bool SendNotification)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser; //used to log
            
            
            var password = Password == null ?
                        null :
                        Password.Trim();
            var hashedPwd = password == null ?
                    null :
                    AuthenticationManager.GenerateMD5Hash(password);


            IDataParameter[] parameters =                {
                            new SqlParameter("@IdAppUser", IdAppUserPassed),
                            new SqlParameter("@Password", hashedPwd),
                            new SqlParameter("@IdPermissionGroup", IdPermissionGroup),
                            new SqlParameter("@Active", Active ? "Y" : "N")
                        };


            try
            {
                var aUser = DbHelperSQL.RunProcedure("usp_Admin_UpdateUser", parameters, "AppUser");
                if (aUser.Tables.Count > 0)
                {
                    var rows = aUser.Tables[0].Rows;
                    // the id is unique identifier we should have one contact
                    if (rows.Count > 0)
                    {
                        var record = rows[0];
                        if (SendNotification)
                        {
                            var nameparts = new List<string> { record["FirstName"].ToString(), record["LastName"].ToString() };
                            nameparts.RemoveAll(string.IsNullOrEmpty);

                            var agentName = string.Join(" ", nameparts.ToArray());
                            AuthenticationManager.SendUserConfirmationEmail(Convert.ToInt32(record["IdAppUser"]), agentName,
                                record["Email"].ToString(), password, false, record["TemplateHeaderLogo"].ToString());
                        }
                        
                        return new AppUserInfo(record);

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(string.Format("usp_Admin_UpdateUser {0}", IdAppUser.ToString()), ex));
            }

            return null;
        }
            

        [RequiresAuthentication]
        public static async Task<bool> UpdateUserProfile(string Password, 
            string FacebookUrl, 
            string TwitterUrl, 
            string IdNotificationPreference,
            string LinkedinUrl,
            string RealtorProfileUrl,
            string LeadRoutingEnabled, 
            string ContactEmail, 
            string ContactMobile, 
            string ContactWebsite, 
            string InstagramUrl, 
            string ProfileImageUrl) {

            var currentUser = AuthenticationManager.CurrentUser;
            string Email = currentUser.Email;
            string AuthenticationToken = currentUser.Token;
            try
            {
                var appUser = AuthenticationManager.UpdateAppUser(Email,
                            Password,
                            FacebookUrl,
                            TwitterUrl,
                            IdNotificationPreference,
                            LinkedinUrl,
                            RealtorProfileUrl,
                            leadRoutingEnabled: LeadRoutingEnabled,
                            contactEmail: ContactEmail,
                            contactMobile: ContactMobile,
                            contactWebsite: ContactWebsite,
                            instagramUrl: InstagramUrl,
                            profileImageUrl: ProfileImageUrl);

                if (appUser == null)
                    return false;
                //say if user is not null and updated
                //how do we update all properties
                /*
                  FacebookUrl 
                  TwitterUrl
                  LinkedInUrl 
                  RealtorProfileUrl
                  IdNotificationPreference
                  ContactEmail
                  ContactMobile
                  ContactWebsite
                  InstagramUrl
                  LeadRoutingEnabled
                  ProfileImageUrl
                 */
                var user = await AuthenticationManager.SetLoginUserAsync(new ActionParams(), AuthenticationToken);
                return user != null;

            } catch (Exception ex)
            {
                //catch exception
                return false;
            }
                         

        }
        [RequiresAuthentication]
        public static List<KeyValuePair<int, string>> GetPropertyWebsiteThemes()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdWebsite = currentUser.Website.IdWebsite;

            var themes = new List<KeyValuePair<int, string>>();

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdWebsite", IdWebsite)
            };
            try
            {
                var dsThemes = DbHelperSQL.RunProcedure("usp_Listing_GetPropertyWebsiteTheme", parameters, "themes");
                if (dsThemes != null && dsThemes.Tables.Count > 0 && dsThemes.Tables[0].Rows.Count > 0)
                {
                    themes.AddRange(from DataRow record in dsThemes.Tables[0].Rows
                                    select new KeyValuePair<int, string>(Convert.ToInt32(record["IdPropertyWebsiteTheme"]),
                                        Convert.ToString(record["ThemeName"].ToString())));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("LeadController GetPropertyWebsiteThemes Error IdWebsite {0}", IdWebsite), ex));
            }

            return themes;
        }

        [RequiresAuthentication]
        public static string GetTempAuthenticationToken(int idAppUserPassed)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAppUser", idAppUserPassed),
                new SqlParameter("@AuthenticationToken", AuthenticationToken)
            };

            try
            {
                var token = DbHelperSQL.RunProcedure("usp_Admin_GetTempAuthenticationToken", parameters, "token");
                if (token != null && token.Tables.Count > 0 && token.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToString(token.Tables[0].Rows[0]["TempAuthenticationToken"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("CRM GetTempAuthenticationToken  {0} Error ", idAppUserPassed), ex));

            }

            return null;
        }

        [RequiresAuthentication]
        public static List<KeyValuePair<int, string>> GetPermissionGroupsLookup()
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            var groups = new List<KeyValuePair<int, string>>();

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAccount", IdAccount),
                new SqlParameter("@IdAccountGroup", IdAccountGroup)
            };

            try
            {
                var grouplist = DbHelperSQL.RunProcedure("usp_Admin_GetUserPermissionGroups", parameters, "agents");
                if (grouplist != null)
                {
                    groups.AddRange(from DataRow record in grouplist.Tables[0].Rows
                                    select
                                        new KeyValuePair<int, string>(Convert.ToInt32(record["IdPermissionGroup"]),
                                            Convert.ToString(record["GroupName"])));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("CRM usp_Admin_GetUserPermissionGroups Error", ex));
            }
            return groups;
        }
        [RequiresAuthentication]
        public static List<AppUserInfo> GetAppUsers()
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            var users = new List<AppUserInfo>();

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                new SqlParameter("@IdAccount", IdAccount)
            };

            try
            {
                var userslist = DbHelperSQL.RunProcedure("usp_Admin_GetUsers", parameters, "agents");
                if (userslist != null)
                {
                    users.AddRange(from DataRow record in userslist.Tables[0].Rows select new AppUserInfo(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("CRM usp_Admin_GetUsers {0} Error", IdAccount), ex));

            }
            return users;
        }

        [RequiresAuthentication]
        public static SsoCredentials GetSSOLoginCredentials(SSOProvider ssoProvider)
        {
            var currentUser = AuthenticationManager.CurrentUser;            
            string Email = currentUser.Email;
            string AuthenticationToken = currentUser.Token;

            if (ssoProvider == SSOProvider.CloudCMA)
                return new SsoCredentials(Email);

            IDataParameter[] parameters =
            {
                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                new SqlParameter("@IdSSOProvider", (int) ssoProvider)
            };

            try
            {
                var loginData = DbHelperSQL.RunProcedure("usp_Utility_GetSSOMetaDataByAuthenticationToken", parameters, "ssologincredentials");
                if (loginData != null && loginData.Tables.Count > 0 && loginData.Tables[0].Rows.Count > 0)
                {
                    return new SsoCredentials(loginData.Tables[0].Rows[0], ssoProvider);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("usp_Utility_GetSSOMetaDataByAuthenticationToken {0} Error", AuthenticationToken), ex));

            }

            return new SsoCredentials();
        }
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetLeadType()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            Website Website = currentUser.Website;
            string WebsiteName = Website.WebsiteName;
            return LeadController.GetLeadType(IdAccount, IdAccountGroup, WebsiteName = null);

        }

        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetLeadStatus()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            Website Website = currentUser.Website;
            string WebsiteName = Website.WebsiteName;
            return LeadController.GetLeadStatus(IdAccount, IdAccountGroup);

        }


        [RequiresAuthentication]
        public static List<KeyValuePair<string, string>> GetLeadFlag()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            Website Website = currentUser.Website;
            string WebsiteName = Website.WebsiteName;
            return LeadController.GetLeadFlag(IdAccount, IdAccountGroup);

        }

        [RequiresAuthentication]
        public static List<AgentInfo> GetAgents()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            return GetDbAgents(IdAgent, IdAccountGroup, IdAccount);
        }
        [RequiresAuthentication]
        public static List<AgentInfo> GetBrokerAgents()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            return GetDbAgents(null, IdAccountGroup, IdAccount);
        }
        [RequiresAuthentication]
        public static List<AgentInfo> GetRegisteredAgents()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            return GetDbAgents(IdAgent, IdAccountGroup, IdAccount, (currentUser.RecordType != RecordType.Agent));
        }
        [RequiresAuthentication]
        public static List<Dictionary<string, object>> GetDBAgentsAllFields()
        {
            var currentUser = AuthenticationManager.CurrentUser;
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
            var currentUser = AuthenticationManager.CurrentUser;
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
            var currentUser = AuthenticationManager.CurrentUser;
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
            var currentUser = AuthenticationManager.CurrentUser;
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
            var currentUser = AuthenticationManager.CurrentUser;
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
            var currentUser = AuthenticationManager.CurrentUser;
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

            var currentUser = AuthenticationManager.CurrentUser;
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
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            Website Website = currentUser.Website;

            return EndecaUtility.GetWebsiteFilters(Website.IdWebsite, IdAccount, IdAccountGroup);
        }


       


    }
}
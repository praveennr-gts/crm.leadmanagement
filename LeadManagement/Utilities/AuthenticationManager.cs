using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.Includes.ajax;

namespace Gabriels.CRM.LeadManagement
{
   
    public static class AuthenticationManager
    {   
        private static List<ILoginUser> _loginUsers = new List<ILoginUser>();

        public static ILoginUser GetLoginUser(string Token)
        {       
            return _loginUsers.FirstOrDefault(User => User.Token == Token);                 
        }

        public static ILoginUser SetLoginUser(ActionParams ActionParameters, string AuthenticationToken = null )
        {
            ILoginUser user = null;
            string emailUser = ActionParameters.GetString("email") == null
                        ? null
                        : ActionParameters.GetString("email").ToLower().Trim();
            string password = ActionParameters.GetString("password") == null ? null : ActionParameters.GetString("password").Trim();
            string hashedPwd = password==null?null:GenerateMD5Hash(password);
            
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@Email", emailUser),
                                               new SqlParameter("@Password", hashedPwd),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                           }; 
            
            try
            {

                DataSet appUser = DbHelperSQL.RunProcedure("usp_CRM_GetAppUser", parameters, "appuser");
                if (appUser != null && appUser.Tables[0] != null)
                {
                    foreach(DataRow record in appUser.Tables[0].Rows)
                    {
       
                        //Email, FirstName, LastName, IdAccount, IdRecord, RecordType, FacebookUrl, TwitterUrl , LinkedInUrl
                        int idAppUser = Convert.ToInt32(record["IdAppUser"]); 
                        int idAccountGroup = Convert.ToInt32(record["idAccountGroup"]);                        
                        int idAccount = Convert.ToInt32(record["IdAccount"]);
                        string idRecord = Convert.ToString(record["idRecord"]);
                        string facebookUrl = Convert.ToString(record["FacebookUrl"]);
                        string twitterUrl = Convert.ToString(record["TwitterUrl"]);
                        string linkedInUrl = Convert.ToString(record["LinkedInUrl"]);
                        string realtorProfileUrl = Convert.ToString(record["RealtorProfileUrl"]);
                                                

                        string contactEmail = Convert.ToString(record["ContactEmail"]);
                        string contactMobile = Convert.ToString(record["ContactMobile"]);
                        string contactWebsite = Convert.ToString(record["ContactWebsite"]);
                        string instagramUrl = Convert.ToString(record["InstagramUrl"]);

                        string featureConfiguration = Convert.ToString(record["FeatureConfiguration"]);
                        string token = Convert.ToString(record["AuthenticationToken"]);
                        string email = Convert.ToString(record["Email"]);
                        string leadRoutingEnabled = Convert.ToString(record["LeadRoutingEnabled"]);
                        string templateHeaderLogo = Convert.ToString(record["TemplateHeaderLogo"]);
                        bool googleSyncEnabled = Convert.ToString(record["GoogleSyncEnabled"]) == "Y";
                        int idPermissionGroup = Convert.ToInt32(record["IdPermissionGroup"]);
                        string restrictedViews = Convert.ToString(record["RestrictedViews"]);
                        string idNotificationPreference = Convert.ToString(record["IdNotificationPreference"]);

                        Website website = LeadManagementHelper.GetAccountWebsite(idAccountGroup, idAccount);
                        string AppUserName = Convert.ToString(record["FirstName"]) + " " + Convert.ToString(record["LastName"]);
                        string AppUserFirstName = Convert.ToString(record["FirstName"]);
                        string AppUserLastName = Convert.ToString(record["LastName"]);
                        string AppUserProfileImageUrl = Convert.ToString(record["ProfileImageUrl"]);
                        if (website != null)
                        {
                            RecordType recordType = (RecordType) (Convert.ToInt32(record["RecordType"]));
                            
                            switch(recordType)
                            {
                                case RecordType.Broker:
                                case RecordType.Virtual :
                                    {
                                        user =
                                            (ILoginUser)
                                            new Broker(idAppUser, AppUserName, AppUserProfileImageUrl, AppUserFirstName, AppUserLastName, idAccountGroup, idAccount, email, token, idPermissionGroup, restrictedViews, facebookUrl, twitterUrl,
                                                       linkedInUrl, realtorProfileUrl, leadRoutingEnabled, website, recordType, featureConfiguration, googleSyncEnabled, templateHeaderLogo, 
                                                       idNotificationPreference, contactEmail, contactMobile, contactWebsite, instagramUrl);
                                     break; 
                                    }
                                   
                                case RecordType.Agent:
                                    user = (ILoginUser)new Agent(idAppUser, AppUserName, AppUserProfileImageUrl, AppUserFirstName, AppUserLastName, idAccountGroup, idRecord, idAccount, token, idPermissionGroup, restrictedViews, email, 
                                        facebookUrl, twitterUrl, linkedInUrl, realtorProfileUrl,
                                        leadRoutingEnabled, website, featureConfiguration, googleSyncEnabled, templateHeaderLogo, idNotificationPreference,
                                        contactEmail, contactMobile, contactWebsite, instagramUrl);
                                    break;                              


                            }
                           if (user.Exists())
                            {
                               _loginUsers.Add(user);
                            }
                        }
                    }
                    
                    
                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DB Get AppUser "), ex));

            }
            
            return user;
        }

        public static void Remove(string Token)
        {
            _loginUsers.RemoveAll(user => user.Token == Token);
        }

        
        public static KeyValuePair< bool, string> ResetPasswordByEmail(ActionParams ActionParameters)
        {
            string email = ActionParameters.GetString("email").Trim().ToLower();
            //try to find user - reset his password to a new one and email the same password to user
            //IF WE CANNOT FIND USER - error
            if (!GetUserCountByEmail(email))
                return new KeyValuePair<bool, string>(false, "The account with the provided email does not exists. Please try again. ");

            string tempPwd = Guid.NewGuid().ToString("d").Substring(1, 7);

            DataRow record = UpdateAppUser(email, tempPwd);

            if (record != null)
            {
                SendUserConfirmationEmail(record["AgentName"].ToString(), email, tempPwd, false, record["TemplateHeaderLogo"].ToString());
                return new KeyValuePair<bool, string>(true, "");
            }

            return new KeyValuePair<bool, string>(false, "Error updating the profile.");
        }


        private static Dictionary<string, string> GetAgentByIdWebsite(int IdWebsite, string AgentName, string AgentEmail)
        {
            Dictionary<string, string> record = new Dictionary<string, string>();
            List<Dictionary<string, string>> agents = new List<Dictionary<string, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdWebsite", IdWebsite)                
                                           };

            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_GetAgentsByIdWebsite", parameters, "agents");
                if(ds != null && ds.Tables.Count > 0)
                {
                    foreach(DataRow row in ds.Tables[0].Rows)
                    {
                        Dictionary<string, string> temp = new Dictionary<string, string>();
                        temp.Add("IdAccount", Convert.ToString(row["IdAccount"]));
                        temp.Add("IdAccountGroup", Convert.ToString(row["IdAccountGroup"]));
                        temp.Add("IdAgent", Convert.ToString(row["IdAgent"]));
                        temp.Add("AgentEmail", Convert.ToString(row["AgentEmail"]));
                        temp.Add("AgentName", String.Format("{0} {1}", Convert.ToString(row["AgentNameFirst"]), Convert.ToString(row["AgentNameLast"])));
                        agents.Add(temp);

                    }
                    record = agents.FirstOrDefault(A => A["AgentName"] == AgentName && A["AgentEmail"] == AgentEmail);
                    return record;

                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DB GetAgentByIdWebsite "), ex));
            }
            return null;
        }
        //returns the success and the reason (if sign up fails)
        public static KeyValuePair<int, string> CreateAppUser(ActionParams ActionParameters)
        {
            string username = string.Format("{0} {1}", ActionParameters.GetString("firstname").Trim(), ActionParameters.GetString("lastname").Trim());
            string email = ActionParameters.GetString("email").Trim().ToLower();
            string websiteurl = ActionParameters.GetString("hostname");
            int idWebsite = -1;
            //GET IDWEBSITE for endeca connection

            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@WebsiteUrl", websiteurl)
                  
                                           };
            try
            {

                DataSet website = DbHelperSQL.RunProcedure("usp_CRM_GetIdWebsiteByUrl", parameters, "website");
                if (website != null && website.Tables[0] != null)
                {
                    foreach (DataRow record in website.Tables[0].Rows)
                    {
                        idWebsite = Convert.ToInt32(record["IdWebsite"]);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DB Get Website by Website URL {0}", websiteurl), ex));
            }
            //FOR DEV environement hardcode the IdWebsite here 
            //IF ALREADY REGISTERED
            //TODO - use hardcoded value for idWebsite = 533; if testing locally.
            
            if (GetUserCountByEmail(email))
                return new KeyValuePair<int, string>(-1, "User has been already registered.");
            
            int idAccount = 0;
            int idAccountGroup = 0;
            string idRecord = "";
            string tempPwd = Guid.NewGuid().ToString("d").Substring(1, 7);
            string tempPwdEncrypted = GenerateMD5Hash(tempPwd);


            /*
            List<Dictionary<string, string>> foundAgents = EndecaUtility.GetRecordsBySearchTerm(idWebsite, username, "SI_AgentName", RecordType.Agent,
                                                    new List<string>
                                                     {
                                                         "IdClient, IdListing, Agent1Email, Agent1Email2, Agent1Name, Agent1NameLast"
                                                     });


            //IF NOT FOUND IN ENDECA
            if(foundAgents.Count == 0) return new KeyValuePair<int, string>(-1, "User not found");
            
            Dictionary<string, string> eneAgent = foundAgents[0];
             */

            Dictionary<string, string> eneAgent = GetAgentByIdWebsite(idWebsite, username, email);
            if (eneAgent == null) return new KeyValuePair<int, string>(-1, "User not found");

            idAccount = Convert.ToInt32(eneAgent["IdAccount"]);
            idAccountGroup = Convert.ToInt32(eneAgent["IdAccountGroup"]);
            idRecord = eneAgent["IdAgent"];

            //IF PROVIDED EMAIL IS NOT MATCHING WITH THE ONE ON THE ENDECA RECORD FOUND BY A NAME
            if(string.IsNullOrEmpty( idRecord)) return new KeyValuePair<int, string>(-1, "Email does not match");
            
            var appUserCreateStatus = SaveAppUser(email, ActionParameters.GetString("firstname"),
                                                                         ActionParameters.GetString("lastname"),
                                                                         tempPwdEncrypted, idRecord, idAccount,
                                                                         idAccountGroup);
            if (appUserCreateStatus.Keys.Count > 0)
            {
                SendUserConfirmationEmail(username, email, tempPwd, true, appUserCreateStatus["TemplateHeaderLogo"].ToString(), websiteurl);
            }

            return new KeyValuePair<int, string>((int)appUserCreateStatus["IdAppUser"], "Sign Up Succeeded.");
        }

        public static DataRow UpdateAppUser(
            string Email = null, 
            string Password = null, 
            string FacebookUrl = null, 
            string TwitterUrl = null,
            string IdNotificationPreference = null,
            string LinkedInUrl = null,
            string RealtorProfileUrl = null,
            string AuthenticationToken = null,
            string GoogleSyncEnabled = null, 
            string GoogleSyncAccessToken = null,
            string GoogleSyncExpirationDate = null,
            string GoogleSyncRefreshToken = null,
            string LeadRoutingEnabled = null,
            string InstagramUrl = null,
            string ContactEmail = null,
            string ContactMobile = null,
            string ContactWebsite = null,
            string ProfileImageUrl = null)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@Email", Email),
                                                new SqlParameter("@Password",
                                                                 !string.IsNullOrEmpty(Password)
                                                                     ? GenerateMD5Hash(Password)
                                                                     : null),
                                                new SqlParameter("@FacebookUrl", FacebookUrl),
                                                new SqlParameter("@TwitterUrl", TwitterUrl),
                                                new SqlParameter("@IdNotificationPreference" , IdNotificationPreference),
                                                new SqlParameter("@LinkedInUrl", LinkedInUrl),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@GoogleSyncEnabled", GoogleSyncEnabled),
                                                new SqlParameter("@GoogleSyncAccessToken", GoogleSyncAccessToken),
                                                new SqlParameter("@GoogleSyncExpirationDate", GoogleSyncExpirationDate),
                                                new SqlParameter("@GoogleSyncRefreshToken", GoogleSyncRefreshToken),
                                                new SqlParameter("@LeadRoutingEnabled", LeadRoutingEnabled),
                                                new SqlParameter("@InstagramUrl", InstagramUrl),
                                                new SqlParameter("@ContactEmail", ContactEmail),
                                                new SqlParameter("@ContactMobile", ContactMobile),
                                                new SqlParameter("@ContactWebsite", ContactWebsite),
                                                new SqlParameter("@RealtorProfileUrl", RealtorProfileUrl),
                                                new SqlParameter("@ProfileImageUrl", ProfileImageUrl)
                                            };


            string strSqlProcedureLog = "usp_CRM_UpdateAppUser " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException("--- usp_CRM_UpdateAppUser --- " + strSqlProcedureLog));

            try
            {
                DataSet appUser = DbHelperSQL.RunProcedure("usp_CRM_UpdateAppUser", parameters, "appuser");
                return appUser.Tables[0].Rows[0];

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DB Update AppUser User[{0}] AccessToken[{1}] Expires [{2}] Refresh[{3}] ", AuthenticationToken ?? "", GoogleSyncAccessToken?? "", GoogleSyncExpirationDate ?? "", GoogleSyncRefreshToken ?? ""), ex));
            }

            return null;
        }

        public static string GenerateMD5Hash(string Input)
        {
            // Create a new instance of the MD5CryptoServiceProvider object.
            MD5 md5Hasher = MD5.Create();
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(Input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            // Return the hexadecimal string.
            return sBuilder.ToString();

        }
        #region Helper Methods
        private static bool GetUserCountByEmail(string Email)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@Email", Email)                
                                           };

            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_Utility_GetAppUserCountByEmail", parameters, "Count");
                return Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DB GetEmailCountByEmail "), ex));

            }
            return false;
        }

        private static Dictionary<string, object> SaveAppUser(string Email, 
            string FirstName, 
            string LastName, 
            string PwdEnc, 
            string IdRecord, 
            int IdAccount, 
            int IdAccountGroup,
            string ContactEmail = null,
            string ContactMobile = null,
            string ContactWebsite = null,
            string InstagramUrl = null,
            string RealtorProfileUrl = null)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@Email", Email),
                                               new SqlParameter("@FirstName", FirstName),
                                               new SqlParameter("@LastName", LastName), 
                                               new SqlParameter("@Password", PwdEnc ),
                                               new SqlParameter("@IdRecord", IdRecord ),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@ContactEmail", ContactEmail ),
                                               new SqlParameter("@ContactMobile", ContactMobile ),
                                               new SqlParameter("@ContactWebsite", ContactWebsite),
                                               new SqlParameter("@InstagramUrl", InstagramUrl),
                                               new SqlParameter("@RealtorProfileUrl", RealtorProfileUrl)
                                           };

            DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_CreateAppUser", parameters, "user");

            try
            {
                result["IdAppUser"] = int.Parse(ds.Tables[0].Rows[0]["IdAppUser"].ToString());
                result["TemplateHeaderLogo"] = ds.Tables[1].Rows[0]["TemplateHeaderLogo"].ToString();
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Error SaveAppUser"), ex));

            }

            return result;
        }
       
        
        internal static void SendUserConfirmationEmail(String Username, string UserEmail, string UserPassword, bool IsSignUp = true, string TemplateHeaderLogo = "", string HostName = "")
        {
            var userSignUpData = new
            {
                Name = Username,
                Email = UserEmail,
                Password = UserPassword,
                HostName = HostName,
                isSignUpConfirmation = IsSignUp
            };

            Dictionary<string, object> renderData = new Dictionary<string, object>();
            renderData.Add("Message", userSignUpData);
            renderData.Add("TemplateHeaderLogo", TemplateHeaderLogo);

            // 0 For Reassign, 1 for Sign Up, 2 for Password Reset, 3 for Support
            int idNotificationType = (IsSignUp) ? 1 : 2;


            Template dbtemplate = TemplateController.GetNotificationTemplate(idNotificationType);
            string message =
                Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);

            try
            {
                SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                MailMessage mailMessage = MailUtility.GetMailMessage(UserEmail, dbtemplate.Subject, message, LocalTestEmail: BaseConfiguration.LocalTestEmail);
                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(string.Format("AuthenticationManager.SendSignUpConfirmationEmail  {0}-{1}", Username, UserEmail), ex));
            }

        }
    }
    #endregion
}
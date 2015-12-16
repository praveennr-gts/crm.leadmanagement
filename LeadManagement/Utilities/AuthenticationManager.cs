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

                        int idAccountGroup = Convert.ToInt32(record["idAccountGroup"]);                        
                        int idAccount = Convert.ToInt32(record["IdAccount"]);
                        string idRecord = Convert.ToString(record["idRecord"]);
                        string facebookUrl = Convert.ToString(record["FacebookUrl"]);
                        string twitterUrl = Convert.ToString(record["TwitterUrl"]);
                        string linkedInUrl = Convert.ToString(record["LinkedInUrl"]);
                        string featureConfiguration = Convert.ToString(record["FeatureConfiguration"]);
                        string token = Convert.ToString(record["AuthenticationToken"]);
                        string email = Convert.ToString(record["Email"]);
                        string leadRoutingEnabled = Convert.ToString(record["LeadRoutingEnabled"]);
                        string templateHeaderLogo = Convert.ToString(record["TemplateHeaderLogo"]);
                        bool googleSyncEnabled = Convert.ToString(record["GoogleSyncEnabled"]) == "Y";
                        int idPermissionGroup = Convert.ToInt32(record["IdPermissionGroup"]);
                        string restrictedViews = Convert.ToString(record["RestrictedViews"]);

                        Website website = LeadManagementHelper.GetAccountWebsite(idAccountGroup, idAccount);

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
                                            new Broker(idAccountGroup, idAccount, email, token, idPermissionGroup, restrictedViews, facebookUrl, twitterUrl,
                                                       linkedInUrl, leadRoutingEnabled, website, recordType, featureConfiguration, googleSyncEnabled, templateHeaderLogo);
                                     break; 
                                    }
                                   
                                case RecordType.Agent:
                                    user = (ILoginUser)new Agent(idAccountGroup, idRecord, idAccount, token, idPermissionGroup, restrictedViews, email, facebookUrl, twitterUrl, linkedInUrl, leadRoutingEnabled, website, featureConfiguration, googleSyncEnabled, templateHeaderLogo);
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
        
        public static KeyValuePair< bool, string> FindAppUserByEmail(ActionParams ActionParameters)
        {
            string email = ActionParameters.GetString("email").Trim().ToLower();
            //try to find user - reset his password to a new one and email the same password to user
            //IF WE CANNOT FIND USER - error
            if (!GetUserCountByEmail(email))
                return new KeyValuePair<bool, string>(false, "The account with the provided email does not exists. Please try again. ");

            string tempPwd = Guid.NewGuid().ToString("d").Substring(1, 7);

            DataRow record = UpdateAppUser(email, tempPwd);

            if (record == null) return new KeyValuePair<bool, string>(false, "Error updating the profile.");

            string name = String.Format("{0} {1}", Convert.ToString(record["FirstName"]), Convert.ToString(record["LastName"]));
           
            if(!string.IsNullOrEmpty(name))
            {
                SendUserConfirmationEmail(name, email, tempPwd, false);
                return new KeyValuePair<bool, string>(true, "");
            }

            return new KeyValuePair<bool, string>(false, "Error has occured while retrieving password.");

        }

        //returns the success and the reason (if sign up fails)
        public static KeyValuePair<int, string> CreateAppUser(int idWebsite, string firstname, string lastname, string email)
        {
            //IF ALREADY REGISTERED
            string username = string.Format("{0} {1}", firstname, lastname);
            if (GetUserCountByEmail(email))
                return new KeyValuePair<int, string>(-1, "User has been already registered.");

            int idAccount = 0;
            int idAccountGroup = 0;
            string idRecord = "";
            string tempPwd = Guid.NewGuid().ToString("d").Substring(1, 7);
            string tempPwdEncrypted = GenerateMD5Hash(tempPwd);


            List<Dictionary<string, string>> foundAgents = EndecaUtility.GetRecordsBySearchTerm(idWebsite, username, "SI_AgentName", RecordType.Agent,
                                                    new List<string>
                                                     {
                                                         "IdClient, IdListing, Agent1Email, Agent1Email2, Agent1Name, Agent1NameLast"
                                                     });
            //IF NOT FOUND IN ENDECA
            if (foundAgents.Count == 0) return new KeyValuePair<int, string>(-1, "User not found");


            Dictionary<string, string> eneAgent = foundAgents[0];

            idAccount = Convert.ToInt32(eneAgent["IdAccount"]);
            idAccountGroup = Convert.ToInt32(eneAgent["IdAccountGroup"]);
            if (eneAgent.ContainsKey("Agent1Email") && email == Convert.ToString(eneAgent["Agent1Email"]).ToLower())
            {
                string[] parts = Convert.ToString(eneAgent["IdListing"]).Split('-');
                idRecord = (parts.Length > 3) ? String.Format("{0}-{1}", parts[2], parts[3]) : "";
            }
            if (eneAgent.ContainsKey("Agent1Email2") && email == Convert.ToString(eneAgent["Agent1Email2"]).ToLower())
            {
                string[] parts = Convert.ToString(eneAgent["IdListing"]).Split('-');
                idRecord = (parts.Length > 3) ? String.Format("{0}-{1}", parts[2], parts[3]) : "";
            }

            //IF PROVIDED EMAIL IS NOT MATCHING WITH THE ONE ON THE ENDECA RECORD FOUND BY A NAME
            if (string.IsNullOrEmpty(idRecord)) return new KeyValuePair<int, string>(-1, "Email does not match");
            KeyValuePair<int, string> appUserCreateStatus = SaveAppUser(email, firstname,
                                                                         lastname,
                                                                         tempPwdEncrypted, idRecord, idAccount,
                                                                         idAccountGroup);
            if (appUserCreateStatus.Key > -1)
            {
                SendUserConfirmationEmail(username, email, tempPwd);
            }
            return appUserCreateStatus;

        }
        public static KeyValuePair<int, string> CreateAppUser(ActionParams ActionParameters)
        {
            string username = string.Format("{0} {1}", ActionParameters.GetString("firstname").Trim(), ActionParameters.GetString("lastname").Trim());
            string firstname = ActionParameters.GetString("firstname").Trim();
            string lastname = ActionParameters.GetString("lastname").Trim();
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

            return CreateAppUser(idWebsite, firstname, lastname, email);
        }

        public static DataRow UpdateAppUser(
            string Email = null, 
            string Password = null, 
            string FacebookUrl = null, 
            string TwitterUrl = null, 
            string LinkedInUrl = null, 
            string AuthenticationToken = null,
            string GoogleSyncEnabled = null, 
            string GoogleSyncAccessToken = null,
            string GoogleSyncExpirationDate = null,
            string GoogleSyncRefreshToken = null,
            string LeadRoutingEnabled = null)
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
                                                new SqlParameter("@LinkedInUrl", LinkedInUrl),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@GoogleSyncEnabled", GoogleSyncEnabled),
                                                new SqlParameter("@GoogleSyncAccessToken", GoogleSyncAccessToken),
                                                new SqlParameter("@GoogleSyncExpirationDate", GoogleSyncExpirationDate),
                                                new SqlParameter("@GoogleSyncRefreshToken", GoogleSyncRefreshToken),
                                                new SqlParameter("@LeadRoutingEnabled", LeadRoutingEnabled),
                                                
                                            };
                                               
	
            try
            {

                DataSet appUser = DbHelperSQL.RunProcedure("usp_CRM_UpdateAppUser", parameters, "appuser");
                if (appUser != null && appUser.Tables[0] != null)
                {
                    foreach (DataRow record in appUser.Tables[0].Rows)
                    {
                        return record; //String.Format("{0} {1}", Convert.ToString(record["FirstName"]),  Convert.ToString(record["LastName"]));
                    }

                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {

                ExceptionLogger.LogException(new CRMException(String.Format("DB Update AppUser User[{0}] AccessToken[{1}] Expires [{2}] Refresh[{3}] ", AuthenticationToken ?? "", GoogleSyncAccessToken?? "", GoogleSyncExpirationDate ?? "", GoogleSyncRefreshToken ?? ""), ex));
                return null;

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
        private static KeyValuePair<int, string> SaveAppUser(string Email, string FirstName, string LastName, string PwdEnc, string IdRecord, int IdAccount, int IdAccountGroup)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@Email", Email),
                                               new SqlParameter("@FirstName", FirstName),
                                               new SqlParameter("@LastName", LastName), 
                                               new SqlParameter("@Password", PwdEnc ),
                                               new SqlParameter("@IdRecord", IdRecord ),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                           };
            try
            {
                //IdAppUser = -1 (failed) or newly created ID (success)
                //ErrorMessage = Error details (failed) or empty (success)

                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_CreateAppUser", parameters, "user");
                DataRow record = ds.Tables[0].Rows[0];
                return new KeyValuePair<int, string>(Convert.ToInt32(record["IdAppUser"]),Convert.ToString(record["ErrorMessage"]));
            }
            catch (Exception ex)
            {

                ExceptionLogger.LogException(new CRMException(String.Format("DB Create AppUser "), ex));
                return new KeyValuePair<int, string>(-1,"DB Error - please contact technical support");

            }
           
        }
       
        
        private static void SendUserConfirmationEmail(String Username, string UserEmail, string UserPassword, bool IsSignUp = true)
        {
            var userSignUpData = new
            {
                Name = Username,
                Email = UserEmail,
                Password = UserPassword,
                isSignUpConfirmation = IsSignUp
            };

            Dictionary<string, object> renderData = new Dictionary<string, object>();
            renderData.Add("Message", userSignUpData);

            // 0 For Reassign, 1 for Sign Up, 2 for Password Reset, 3 for Support
            int idNotificationType = (IsSignUp) ? 1 : 2;


            Template dbtemplate = TemplateController.GetNotificationTemplate(idNotificationType);
            string message =
                Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);


            try
            {
                SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                MailMessage mailMessage = MailUtility.GetMailMessage("crm@gabriels.net", UserEmail, BaseConfiguration.SmtpSenderEmail, dbtemplate.Subject , message,
                    Username, LocalTestEmail: BaseConfiguration.LocalTestEmail);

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
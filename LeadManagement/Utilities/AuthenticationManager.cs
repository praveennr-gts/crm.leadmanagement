using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Services;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Utilities;
using Microsoft.AspNet.SignalR;
using Newtonsoft.Json.Linq;

// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
	public static class AuthenticationManager
	{
		public const string DefaultLoginPage = "/Home";
		public const string DefaultLandingPage = "/Dashboard";

		private static readonly ConcurrentDictionary<string, AuthenticatedUser> AuthenticatedUsers = new ConcurrentDictionary<string, AuthenticatedUser>();

		public static ApplicationUser GetLoginUser(string securityIdentifier)
		{
			// get current session id
			var currentSessionId = HttpContext.Current.Session?.SessionID;

			AuthenticatedUser authenticatedUser;
			if (!AuthenticatedUsers.TryGetValue(securityIdentifier, out authenticatedUser) || !authenticatedUser.IsValidForSession(currentSessionId))
			{
				// get user details
				var user = AsyncPump.Run(() => Container.Resolve<IAccountBL>().GetApplicationUserInfoByIdAppUserAsync(int.Parse(securityIdentifier)));
				// add user configuration
				AddUserConfiguration(user);
				// build new authenticated user object
				authenticatedUser = new AuthenticatedUser(user, currentSessionId);
				// update the authenticated user collection to use the newly created authenticated user
				AuthenticatedUsers.AddOrUpdate(securityIdentifier, authenticatedUser, (userToken, oldLoginUserValue) => authenticatedUser);
			}

			return authenticatedUser.ApplicationUser;
		}

		public static ApplicationUser CurrentUser 
		{
			get
			{
				if(HttpContext.Current?.User?.Identity != null && HttpContext.Current.User.Identity.IsAuthenticated && HttpContext.Current.User.Identity is ClaimsIdentity)
					return GetLoginUser(((ClaimsIdentity) HttpContext.Current.User.Identity).FindFirst(ClaimTypes.Sid).Value);
				
				return null;
			}
		}

		public static async Task<ApplicationUser> SetLoginUserByUsernameAndPasswordAsync(string username, string password)
		{
			var hashedPwd = password == null ? null : GenerateMD5Hash(password);

			try
			{
				var user = await Container.Resolve<IAccountBL>().GetApplicationUserInfoByUsernameAndPasswordAsync(username, hashedPwd);

				if (user != null)
				{
					SignInUser(user);
				}

				return user;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("SetLoginUser ", ex));
			}

			return null;
		}

		public static async Task<ApplicationUser> SetLoginUserByTokenAsync(string authenticationToken)
		{
			try
			{
				var user = await Container.Resolve<IAccountBL>().GetApplicationUserInfoByTokenAsync(authenticationToken);

				if (user != null)
				{
					SignInUser(user);
				}

				return user;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("SetLoginUser ", ex));
			}

			return null;
		}

		private static void AddUserConfiguration(ApplicationUser user)
		{
			// add configuration
			user.Configuration = Container.Resolve<IConfigurationBL>().GetConfiguration(user.UnparsedConfiguration,
					JToken.FromObject(LeadController.GetLeadType(user.IdAccount, user.IdAccountGroup, user.Website.WebsiteUrl == null ? null : user.Website.WebsiteUrl.Replace("www.", "").Split('?')[0])),
					JToken.FromObject(LeadController.GetLeadFlag(user.IdAccount, user.IdAccountGroup)),
					JToken.FromObject(LeadController.GetLeadStatus(user.IdAccount, user.IdAccountGroup)),
					LeadManagementHelper.CustomTemplateCollection.ContainsKey(user.Website.IdWebsite) ? JToken.FromObject(LeadManagementHelper.CustomTemplateCollection[user.Website.IdWebsite]) : null,
					LeadManagementHelper.CustomViewsCollection.ContainsKey(user.Website.IdWebsite) ? JToken.FromObject(LeadManagementHelper.CustomViewsCollection[user.Website.IdWebsite]) : null,
					user.IdAccountGroup, user.IdAccount
					);
		}

		public static void SignInUser(ApplicationUser user) 
		{
			// add user configuration
			AddUserConfiguration(user);
			// build a new authenticated user collection
			var authenticatedUser = new AuthenticatedUser(user, HttpContext.Current.Session?.SessionID);
			// add user to the login users collection
			AuthenticatedUsers.AddOrUpdate(user.IdAppUser.ToString(), authenticatedUser, (userToken, oldLoginUserValue) => authenticatedUser);

			// create claims
			var claims = new List<Claim>(new []
			{
				new Claim(ClaimTypes.Name, user.AppUserName),
				new Claim(ClaimTypes.Sid, user.IdAppUser.ToString()),
				new Claim(ClaimTypes.UserData, string.Format("IdAccountGroup:{0}", user.IdAccountGroup)),
				new Claim(ClaimTypes.UserData, string.Format("IdAccount:{0}", user.IdAccount))
			});

			// generate identity
			var identity = new ClaimsIdentity(claims, "Forms");
			var principal = new ClaimsPrincipal(identity);

			// write cookie
			var ticket = new SessionSecurityToken(principal);
			FederatedAuthentication.SessionAuthenticationModule.WriteSessionTokenToCookie(ticket);

			GlobalHost.ConnectionManager.GetHubContext<NotificationsHub>().Clients.All.Notify("new user login: " + user.AppUserName);
		}

		public static void SignOutCurrentUser()
		{
			var currentUser = CurrentUser;
			if (currentUser != null)
			{
				AuthenticatedUser authenticatedUser;
				AuthenticatedUsers.TryRemove(currentUser.IdAppUser.ToString(), out authenticatedUser);
			}

			// clear session
			if (HttpContext.Current.Session != null)
				HttpContext.Current.Session.Clear();


			// change the session id to force fresh data on all servers
			var sessionManager = new SessionIDManager();
			var newSessionId = sessionManager.CreateSessionID(HttpContext.Current);
			bool redirected;
			bool cookieAdded;
			sessionManager.SaveSessionID(HttpContext.Current, newSessionId, out redirected, out cookieAdded);

			// sign out user
			FederatedAuthentication.SessionAuthenticationModule.SignOut();
		}


		public static KeyValuePair<bool, string> ResetPasswordByEmail(ActionParams actionParameters)
		{
			var email = actionParameters.GetString("email").Trim().ToLower();

			//try to find user - reset his password to a new one and email the same password to user
			//IF WE CANNOT FIND USER - error
			if (!GetUserCountByEmail(email))
				return new KeyValuePair<bool, string>(false, "The account with the provided email does not exists. Please try again. ");

			var tempPwd = Guid.NewGuid().ToString("d").Substring(1, 7);

			var record = UpdateAppUser(email, tempPwd);

			if (record != null)
			{
				SendUserConfirmationEmail(Convert.ToInt32(record["IdAppUser"]), record["AgentName"].ToString(), email, tempPwd, false, record["TemplateHeaderLogo"].ToString());
				return new KeyValuePair<bool, string>(true, "");
			}

			return new KeyValuePair<bool, string>(false, "Error updating the profile.");
		}

		private static Dictionary<string, string> GetAgentByIdWebsite(int idWebsite, string agentName, string agentEmail)
		{
			var agents = new List<Dictionary<string, string>>();
			IDataParameter[] parameters = { new SqlParameter("@IdWebsite", idWebsite) };

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_CRM_GetAgentsByIdWebsite", parameters, "agents");
				if (ds != null && ds.Tables.Count > 0)
				{
					foreach (DataRow row in ds.Tables[0].Rows)
					{
						var temp = new Dictionary<string, string>
	                    {
		                    {"IdAccount", Convert.ToString(row["IdAccount"])},
		                    {"IdAccountGroup", Convert.ToString(row["IdAccountGroup"])},
		                    {"IdAgent", Convert.ToString(row["IdAgent"])},
		                    {"AgentEmail", Convert.ToString(row["AgentEmail"])},
		                    { "AgentName", string.Format("{0} {1}", Convert.ToString(row["AgentNameFirst"]), Convert.ToString(row["AgentNameLast"])) }
	                    };
						agents.Add(temp);
					}

					var record = agents.FirstOrDefault(agent => agent["AgentName"] == agentName && agent["AgentEmail"] == agentEmail);
					return record;
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("DB GetAgentByIdWebsite", ex));
			}

			return null;
		}

		// returns the success and the reason (if sign up fails)
		public static KeyValuePair<int, string> CreateAppUser(ActionParams actionParameters)
		{
			var username = string.Format("{0} {1}", actionParameters.GetString("firstname").Trim(), actionParameters.GetString("lastname").Trim());
			var email = actionParameters.GetString("email").Trim().ToLower();
			var websiteurl = actionParameters.GetString("hostname");
			var idWebsite = -1;
			IDataParameter[] parameters = { new SqlParameter("@WebsiteUrl", websiteurl) };

			try
			{
				var website = DbHelperSQL.RunProcedure("usp_CRM_GetIdWebsiteByUrl", parameters, "website");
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
				ExceptionLogger.LogException(new CRMException(string.Format("DB Get Website by Website URL {0}", websiteurl), ex));
			}

			if (GetUserCountByEmail(email))
				return new KeyValuePair<int, string>(-1, "User has been already registered.");

			var tempPwd = Guid.NewGuid().ToString("d").Substring(1, 7);
			var tempPwdEncrypted = GenerateMD5Hash(tempPwd);


			var eneAgent = GetAgentByIdWebsite(idWebsite, username, email);
			if (eneAgent == null) return new KeyValuePair<int, string>(-1, "User not found");

			var idAccount = Convert.ToInt32(eneAgent["IdAccount"]);
			var idAccountGroup = Convert.ToInt32(eneAgent["IdAccountGroup"]);
			var idRecord = eneAgent["IdAgent"];

			//IF PROVIDED EMAIL IS NOT MATCHING WITH THE ONE ON THE ENDECA RECORD FOUND BY A NAME
			if (string.IsNullOrEmpty(idRecord)) return new KeyValuePair<int, string>(-1, "Email does not match");

			var appUserCreateStatus = SaveAppUser(email, actionParameters.GetString("firstname"),
																		 actionParameters.GetString("lastname"),
																		 tempPwdEncrypted, idRecord, idAccount,
																		 idAccountGroup);
			if (appUserCreateStatus.Keys.Count > 0)
			{
				SendUserConfirmationEmail(Convert.ToInt32(appUserCreateStatus["IdAppUser"]), username, email, tempPwd, true, appUserCreateStatus["TemplateHeaderLogo"].ToString(), websiteurl);
			}

			return new KeyValuePair<int, string>((int)appUserCreateStatus["IdAppUser"], "Sign Up Succeeded.");
		}

		public static DataRow UpdateAppUser(
			string email = null,
			string password = null,
			string facebookUrl = null,
			string twitterUrl = null,
			string idNotificationPreference = null,
			string linkedInUrl = null,
			string realtorProfileUrl = null,
			string authenticationToken = null,
			string googleSyncEnabled = null,
			string googleSyncAccessToken = null,
			string googleSyncExpirationDate = null,
			string googleSyncRefreshToken = null,
			string leadRoutingEnabled = null,
			string instagramUrl = null,
			string contactEmail = null,
			string contactMobile = null,
			string contactWebsite = null,
			string profileImageUrl = null)
		{

			IDataParameter[] parameters = {
                                    new SqlParameter("@Email", email),
                                    new SqlParameter("@Password", string.IsNullOrEmpty(password) ? null : GenerateMD5Hash(password)),
                                    new SqlParameter("@FacebookUrl", facebookUrl),
                                    new SqlParameter("@TwitterUrl", twitterUrl),
                                    new SqlParameter("@IdNotificationPreference" , idNotificationPreference),
                                    new SqlParameter("@LinkedInUrl", linkedInUrl),
                                    new SqlParameter("@AuthenticationToken", authenticationToken),
                                    new SqlParameter("@GoogleSyncEnabled", googleSyncEnabled),
                                    new SqlParameter("@GoogleSyncAccessToken", googleSyncAccessToken),
                                    new SqlParameter("@GoogleSyncExpirationDate", googleSyncExpirationDate),
                                    new SqlParameter("@GoogleSyncRefreshToken", googleSyncRefreshToken),
                                    new SqlParameter("@LeadRoutingEnabled", leadRoutingEnabled),
                                    new SqlParameter("@InstagramUrl", instagramUrl),
                                    new SqlParameter("@ContactEmail", contactEmail),
                                    new SqlParameter("@ContactMobile", contactMobile),
                                    new SqlParameter("@ContactWebsite", contactWebsite),
                                    new SqlParameter("@RealtorProfileUrl", realtorProfileUrl),
                                    new SqlParameter("@ProfileImageUrl", profileImageUrl)
                                };


			var strSqlProcedureLog = "usp_CRM_UpdateAppUser " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
			ExceptionLogger.LogException(new CRMException("--- usp_CRM_UpdateAppUser --- " + strSqlProcedureLog));

			try
			{
				var appUser = DbHelperSQL.RunProcedure("usp_CRM_UpdateAppUser", parameters, "appuser");
				return appUser.Tables[0].Rows[0];
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("DB Update AppUser User[{0}] AccessToken[{1}] Expires [{2}] Refresh[{3}] ", authenticationToken ?? "", googleSyncAccessToken ?? "", googleSyncExpirationDate ?? "", googleSyncRefreshToken ?? ""), ex));
			}

			return null;
		}

		public static string GenerateMD5Hash(string input)
		{
			// Create a new instance of the MD5CryptoServiceProvider object.
			var md5Hasher = MD5.Create();
			// Convert the input string to a byte array and compute the hash.
			var data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));

			// Create a new string builder to collect the bytes
			// and create a string.
			var sBuilder = new StringBuilder();

			// Loop through each byte of the hashed data 
			// and format each one as a hexadecimal string.
			foreach (byte t in data)
			{
				sBuilder.Append(t.ToString("x2"));
			}
			// Return the hexadecimal string.
			return sBuilder.ToString();

		}

		#region Helper Methods

		private static bool GetUserCountByEmail(string email)
		{

			IDataParameter[] parameters = { new SqlParameter("@Email", email) };
			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_Utility_GetAppUserCountByEmail", parameters, "Count");
				return Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]) > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("DB GetEmailCountByEmail", ex));

			}

			return false;
		}

		private static Dictionary<string, object> SaveAppUser(string email,
			string firstName,
			string lastName,
			string pwdEnc,
			string idRecord,
			int idAccount,
			int idAccountGroup,
			string contactEmail = null,
			string contactMobile = null,
			string contactWebsite = null,
			string instagramUrl = null,
			string realtorProfileUrl = null)
		{
			var result = new Dictionary<string, object>();

			IDataParameter[] parameters = {
                                               new SqlParameter("@Email", email),
                                               new SqlParameter("@FirstName", firstName),
                                               new SqlParameter("@LastName", lastName), 
                                               new SqlParameter("@Password", pwdEnc ),
                                               new SqlParameter("@IdRecord", idRecord ),
                                               new SqlParameter("@IdAccount", idAccount),
                                               new SqlParameter("@IdAccountGroup", idAccountGroup),
                                               new SqlParameter("@ContactEmail", contactEmail ),
                                               new SqlParameter("@ContactMobile", contactMobile ),
                                               new SqlParameter("@ContactWebsite", contactWebsite),
                                               new SqlParameter("@InstagramUrl", instagramUrl),
                                               new SqlParameter("@RealtorProfileUrl", realtorProfileUrl)
                                           };

			var ds = DbHelperSQL.RunProcedure("usp_CRM_CreateAppUser", parameters, "user");

			try
			{
				result["IdAppUser"] = int.Parse(ds.Tables[0].Rows[0]["IdAppUser"].ToString());
				result["TemplateHeaderLogo"] = ds.Tables[1].Rows[0]["TemplateHeaderLogo"].ToString();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Error SaveAppUser", ex));

			}

			return result;
		}

		internal static void SendUserConfirmationEmail(int idAppUser, string username, string userEmail, string userPassword, bool isSignUp = true, string templateHeaderLogo = "", string hostName = "")
		{
			var userSignUpData = new
			{
				Name = username,
				Email = userEmail,
				Password = userPassword,
				HostName = hostName,
				isSignUpConfirmation = isSignUp
			};

			var renderData = new Dictionary<string, object>
	        {
		        {"Message", userSignUpData},
		        {"TemplateHeaderLogo", templateHeaderLogo}
	        };
			var notificationdata = LeadManagementHelper.Serialize(renderData);
			var idNotificationType = (isSignUp) ? 1 : 2;

			NotificationController.AddEmailNotification(idNotificationType, "", idAppUser, notificationdata);
		}

		#endregion
	}
}
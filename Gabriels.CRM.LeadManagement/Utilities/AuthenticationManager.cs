using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Utilities;
using Microsoft.AspNet.SignalR;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Services;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
	public static class AuthenticationManager
	{
		public const string DefaultLoginPage = "/Login";
		public const string DefaultLandingPage = "/Dashboard";
		public const string DefaultResetPasswordPage = "/ResetPassword";
		public const string DefaultEmailConfirmationPage = "/RequestHandler.ashx?view=Dashboard&status=EmailConfirmed";

		private static readonly ConcurrentDictionary<string, AuthenticatedUser> AuthenticatedUsers =
			new ConcurrentDictionary<string, AuthenticatedUser>();

		public static ApplicationUser CurrentUser => HttpContext.Current?.User?.Identity != null &&
		                                             HttpContext.Current.User.Identity.IsAuthenticated &&
		                                             HttpContext.Current.User.Identity is ClaimsIdentity
			? GetLoginUser(((ClaimsIdentity)HttpContext.Current.User.Identity).FindFirst(ClaimTypes.Sid).Value)
			: null;

		public static ApplicationUser GetLoginUser(string securityIdentifier)
		{
			// get current session id
			var currentSessionId = HttpContext.Current.Session?.SessionID;
			var dynamicDataProviderFactory = Container.Resolve<IDynamicDataProviderFactory>();

			var existsUser = AuthenticatedUsers.TryGetValue(securityIdentifier, out var authenticatedUser);

			DateTime.TryParse(dynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime,
				out DateTime updateDateTime);

			if (!existsUser || !authenticatedUser.IsValidForSession(currentSessionId) ||
			    authenticatedUser.AuthenticationDateTime < updateDateTime ||
			    ((bool?)dynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload ?? false))
			{
				// get user details
				var user = AsyncPump.Run(() => Container.Resolve<IAccountBL>()
					.GetApplicationUserInfoByIdAppUserAsync(int.Parse(securityIdentifier)));
				if (user != null)
				{
					// add user configuration
					AddUserConfiguration(user);
					// build new authenticated user object
					authenticatedUser = new AuthenticatedUser(user, currentSessionId);
					// update the authenticated user collection to use the newly created authenticated user
					AuthenticatedUsers.AddOrUpdate(securityIdentifier, authenticatedUser,
						(userToken, oldLoginUserValue) => authenticatedUser);
				}
			}

			return authenticatedUser?.ApplicationUser;
		}

		public static async Task<ApplicationUser> SetLoginUserByUsernameAndPasswordAsync(string username,
			string password)
		{
			var hashedPwd = password == null ? null : Container.Resolve<IMD5Hasher>().GetHash(password);

			try
			{
				var user = await Container.Resolve<IAccountBL>()
					.GetApplicationUserInfoByUsernameAndPasswordAsync(username, hashedPwd);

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
				var user = await Container.Resolve<IAccountBL>().GetApplicationUserInfoByTokenAsync(
					authenticationToken);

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
			var configurationBL = Container.Resolve<IConfigurationBL>();
			var leadBL = Container.Resolve<ILeadBL>();

			var leadType = AsyncPump.Run(() => configurationBL.GetLeadTypeByContextAsync(user));
			var leadTypeKvp = leadType.Select(t => new KeyValuePair<string, int>(t.Name, t.IdLeadType));

			var leadFlag = AsyncPump.Run(() => leadBL.GetLeadFlagAsync(user.CurrentContext.IdAccount,
				user.CurrentContext.IdAccountGroup));
			var leadFlagKvp = leadFlag.Select(t => new KeyValuePair<string, string>(t.LabelClass, t.LeadFlag));
			var statuses = AsyncPump.Run(() => configurationBL.GetContactStatusesAsync(
				user.CurrentContext.IdAppUserContext));

			// add configuration
			user.Configuration = configurationBL.GetConfiguration(user.UnparsedConfiguration,
				JToken.FromObject(leadTypeKvp),
				JToken.FromObject(leadFlagKvp),
				JToken.FromObject(statuses.Select(item => new KeyValuePair<string, int>(item.Name,
					item.IdContactStatus))),
				LeadManagementHelper.CustomTemplateCollection.TryGetValue(user.Website.IdWebsite, out var idWebsite1)
					? JToken.FromObject(idWebsite1)
					: null,
				LeadManagementHelper.CustomViewsCollection.TryGetValue(user.Website.IdWebsite, out var idWebsite2)
					? JToken.FromObject(idWebsite2)
					: null,
				user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount
			);
		}

		public static void SignInUser(ApplicationUser user)
		{
			// add user configuration
			AddUserConfiguration(user);
			// build a new authenticated user collection
			var authenticatedUser = new AuthenticatedUser(user, HttpContext.Current.Session?.SessionID);
			// add user to the login users collection
			AuthenticatedUsers.AddOrUpdate(user.IdAppUser.ToString(), authenticatedUser,
				(userToken, oldLoginUserValue) => authenticatedUser);

			// create claims
			var claims = new List<Claim>(new[]
			{
				new Claim(ClaimTypes.Name, user.AppUserName),
				new Claim(ClaimTypes.Sid, user.IdAppUser.ToString()),
				new Claim(ClaimTypes.UserData, $"IdAccountGroup:{user.CurrentContext.IdAccountGroup}"),
				new Claim(ClaimTypes.UserData, $"IdAccount:{user.CurrentContext.IdAccount}")
			});

			// generate identity
			var identity = new ClaimsIdentity(claims, "Forms");
			var principal = new ClaimsPrincipal(identity);

			// write cookie
			var ticket = new SessionSecurityToken(principal);
			FederatedAuthentication.SessionAuthenticationModule.WriteSessionTokenToCookie(ticket);
			GlobalHost.ConnectionManager.GetHubContext<NotificationsHub>().Clients.All
				.Notify("new user login: " + user.AppUserName);
		}

		public static void SignOutCurrentUser()
		{
			var currentUser = CurrentUser;
			if (currentUser != null)
			{
				AuthenticatedUsers.TryRemove(currentUser.IdAppUser.ToString(), out _);
			}

			// clear session
			if (HttpContext.Current.Session != null)
			{
				HttpContext.Current.Session.Clear();
			}

			// change the session id to force fresh data on all servers
			var sessionManager = new SessionIDManager();
			var newSessionId = sessionManager.CreateSessionID(HttpContext.Current);
			sessionManager.SaveSessionID(HttpContext.Current, newSessionId, out _, out _);

			// sign out user
			FederatedAuthentication.SessionAuthenticationModule.SignOut();
		}


		/// <summary>
		/// Registers the AppUser based on ActionParams values
		/// </summary>
		/// <param name="actionParameters"></param>
		/// <returns>the success and the reason (if sign up fails)</returns>
		public static KeyValuePair<int, string> RegisterAppUser(ActionParams actionParameters)
		{
			var firstName = actionParameters.GetString("firstname").Trim();
			var lastName = actionParameters.GetString("lastname").Trim();
			var email = actionParameters.GetString("email").Trim().ToLower();
			var websiteUrl = actionParameters.GetString("hostname");
			var idWebsite = actionParameters.GetInt("idwebsite");
			var idAgent = actionParameters.GetString("idRecord");

			return CreateAppUser(idAgent, firstName, lastName, email, idWebsite, websiteUrl);
		}

		public static string GetHttpExtension(bool isSecureConnection) 
			=> isSecureConnection ? "https://" : "http://";


		#region Helper Methods

		/// <summary>
		/// Creates a new AppUser record
		/// </summary>
		/// <param name="idAgent"></param>
		/// <param name="firstName"></param>
		/// <param name="lastName"></param>
		/// <param name="email"></param>
		/// <param name="idWebsite"></param>
		/// <param name="websiteUrl"></param>
		/// <returns>the success and the reason (if sign up fails)</returns>
		private static KeyValuePair<int, string> CreateAppUser(string idAgent, string firstName, string lastName,
			string email, int idWebsite, string websiteUrl)
		{
			var username = $"{firstName} {lastName}";

			var appUser = AsyncPump.Run(() => Container.Resolve<IAccountBL>()
				.GetApplicationUserInfoByEmailAsync(email));
			if (appUser != null)
			{
				return new KeyValuePair<int, string>(-1, "User has been already registered.");
			}

			var tempPwd = Guid.NewGuid().ToString("d").Substring(1, 7);
			var tempPwdEncrypted = Container.Resolve<IMD5Hasher>().GetHash(tempPwd);

			var eneAgent = GetAgentByIdAgent(idAgent);
			if (eneAgent == null)
			{
				return new KeyValuePair<int, string>(-1, "User not found");
			}

			var idAccount = Convert.ToInt32(eneAgent["IdAccount"]);
			var idAccountGroup = Convert.ToInt32(eneAgent["IdAccountGroup"]);
			var idRecord = eneAgent["IdAgent"];

			//IF PROVIDED EMAIL IS NOT MATCHING WITH THE ONE ON THE ENDECA RECORD FOUND BY A NAME
			if (string.IsNullOrEmpty(idRecord))
			{
				return new KeyValuePair<int, string>(-1, "Email does not match");
			}

			var savedAppUser = SaveAppUser(email, firstName, lastName, tempPwdEncrypted,
				idRecord, idAccount, idAccountGroup, idWebsite);
			if (savedAppUser.Keys.Count > 0)
			{
				SendUserConfirmationEmail(savedAppUser, username, email, tempPwd, websiteUrl);
			}

			return new KeyValuePair<int, string>((int)savedAppUser["IdAppUser"], "Sign Up/Register Succeeded.");
		}

		private static Dictionary<string, string> GetAgentByIdAgent(string idAgent)
		{
			IDataParameter[] parameters = { new SqlParameter("@IdAgent", idAgent) };

			try
			{
				var ds = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
				if (ds != null && ds.Tables.Count > 0)
				{
					foreach (DataRow row in ds.Tables[0].Rows)
					{
						return new Dictionary<string, string>
						{
							{ "IdAccount", Convert.ToString(row["IdAccount"]) },
							{ "IdAccountGroup", Convert.ToString(row["IdAccountGroup"]) },
							{ "IdAgent", Convert.ToString(row["IdAgent"]) },
							{ "AgentEmail", Convert.ToString(row["AgentEmail"]) },
							{
								"AgentName",
								$"{Convert.ToString(row["AgentNameFirst"])} {Convert.ToString(row["AgentNameLast"])}"
							}
						};
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("DB GetAgentByIdWebsite", ex));
			}

			return null;
		}

		private static Dictionary<string, object> SaveAppUser(string email, string firstName, string lastName,
			string pwdEnc, string idRecord, int idAccount, int idAccountGroup, int? idWebsite = null,
			string primaryEmail = null, string primaryPhone = null, string websiteName = null,
			string instagramUrl = null, string realtorProfileUrl = null)
		{
			var result = new Dictionary<string, object>();

			IDataParameter[] parameters =
			{
				new SqlParameter("@Email", email),
				new SqlParameter("@FirstName", firstName),
				new SqlParameter("@LastName", lastName),
				new SqlParameter("@Password", pwdEnc),
				new SqlParameter("@IdRecord", idRecord),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdWebsite", idWebsite),
				new SqlParameter("@PrimaryEmail", primaryEmail),
				new SqlParameter("@PrimaryPhone", primaryPhone),
				new SqlParameter("@WebsiteName", websiteName),
				new SqlParameter("@InstagramUrl", instagramUrl),
				new SqlParameter("@RealtorProfileUrl", realtorProfileUrl)
			};

			var ds = DbHelperSQL.RunProcedure("usp_CRM_CreateAppUser", parameters, "user");

			try
			{
				result["IdAppUser"] = int.Parse(ds.Tables[0].Rows[0]["IdAppUser"].ToString());
				result["IdAppUserContext"] = int.Parse(ds.Tables[0].Rows[0]["IdAppUserContext"].ToString());
				result["TemplateHeaderLogo"] = ds.Tables[1].Rows[0]["TemplateHeaderLogo"].ToString();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Error SaveAppUser", ex));
			}

			return result;
		}

		private static bool SendUserConfirmationEmail(IReadOnlyDictionary<string, object> appUser, string username,
			string email, string password, string websiteUrl)
		{
			var headerLogo = string.Empty;
			if (appUser.TryGetValue("TemplateHeaderLogo", out var templateHeaderLogo))
			{
				var headerLogoString = templateHeaderLogo.ToString();
				headerLogo = !string.IsNullOrWhiteSpace(headerLogoString) ? headerLogoString : string.Empty;
			}
			var idAppUserContext = Convert.ToInt32(appUser["IdAppUserContext"]);

			return SendUserConfirmationEmail(idAppUserContext, username, email, password, websiteUrl, headerLogo);
		}

		private static bool SendUserConfirmationEmail(int idAppUserContext, string username, string email,
			string password, string hostname = "", string templateHeaderLogo = "", bool isSignUp = true)
		{
			var userSignUpData = new
			{
				Name = username,
				Email = email,
				Password = password,
				HostName = hostname,
				isSignUpConfirmation = isSignUp
			};

			var renderData = new Dictionary<string, object>
			{
				{ "Message", userSignUpData },
				{ "TemplateHeaderLogo", templateHeaderLogo }
			};

			var notificationData = LeadManagementHelper.Serialize(renderData);
			var idNotificationType = isSignUp ? 1 : 2;

			return NotificationController.AddEmailNotification(idNotificationType, string.Empty, idAppUserContext,
				notificationData);
		}

		#endregion
	}
}

using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Gabriels.CRM.LeadManagement
{

	public static class UserController
	{
		#region Authorization

		public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

		#endregion
		
		public static string GetTempAuthenticationToken(int idAppUserPassed)
		{
			if (!AuthorizationManager.IsUserAuthorized(PermissionKey.ManageUsers)) return null;

			var authenticationToken = AuthenticationManager.CurrentUser.Token;
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAppUser", idAppUserPassed),
				new SqlParameter("@AuthenticationToken", authenticationToken)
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
				ExceptionLogger.LogException(new CRMException(
					$"CRM GetTempAuthenticationToken  {idAppUserPassed} Error ", ex));
			}

			return null;
		}

		public static SsoCredentials GetSSOLoginCredentials(SSOProvider ssoProvider)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var email = currentUser.Email;
			var authenticationToken = currentUser.Token;

			if (ssoProvider == SSOProvider.CloudCMA)
			{
				return new SsoCredentials(email);
			}

			IDataParameter[] parameters =
			{
				new SqlParameter("@AuthenticationToken", authenticationToken),
				new SqlParameter("@IdSSOProvider", (int) ssoProvider)
			};

			try
			{
				var loginData = DbHelperSQL.RunProcedure("usp_Utility_GetSSOMetaDataByAuthenticationToken", parameters,
					"ssologincredentials");
				if (loginData != null && loginData.Tables.Count > 0 && loginData.Tables[0].Rows.Count > 0)
				{
					return new SsoCredentials(loginData.Tables[0].Rows[0], ssoProvider);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"usp_Utility_GetSSOMetaDataByAuthenticationToken {authenticationToken} Error", ex));
			}

			return new SsoCredentials();
		}

		public static List<KeyValuePair<string, int>> GetLeadType()
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var configurationBL = Container.Resolve<IConfigurationBL>();

			var leadType = AsyncPump.Run(() => configurationBL.GetLeadTypesAsync(
				currentUser.CurrentContext.IdAccountGroup, currentUser.CurrentContext.IdAccount));
			var leadTypeKvp = leadType.Select(t => new KeyValuePair<string, int>(t.Name, t.IdLeadType)).ToList();
			return leadTypeKvp;
		}

		public static string GetAgentCMSWebsiteUrl()
		{
			var currentUser = AuthenticationManager.CurrentUser;
			if (currentUser.RecordType == RecordType.Broker)
			{
				return null;
			}

			var authenticationToken = currentUser.Token;
			var idWebsite = currentUser.Website.IdWebsite;
			var idUser = currentUser.IdUser;

			IDataParameter[] parameters = { new SqlParameter("@AuthenticationToken", authenticationToken) };

			try
			{
				var website = DbHelperSQL.RunProcedure("usp_CRM_Kuper_GetAgentWebsite", parameters, "agentwebsite");
				if (website != null && website.Tables.Count > 0 && website.Tables[0].Rows.Count > 0)
				{
					var websiteUrl = Convert.ToString(website.Tables[0].Rows[0]["WebsiteURL"]);
					var secretKey = "ILkaserHLzposyhelAAsTLSDTtreiSZxMUyr";
					var urlFormat = "{0}/authenticate?idagent={1}-a-{2}&time={3}&passcode={4}";
					var timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm");
					var s = $"{idWebsite}-a-{idUser}|{timestamp}|{secretKey}";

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
					return string.Format(urlFormat, websiteUrl, idWebsite, idUser, timestamp, hash);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException($"GetAgentCMSWebsiteUrl {authenticationToken} Error", ex));
			}

			return null;
		}

		public static bool AppendAgentBlogLog(string idAgentPassed, string websiteUrl, string username, string password)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			idAgentPassed = !string.IsNullOrEmpty(currentUser.CurrentContext.IdAgent) ? currentUser.CurrentContext.IdAgent : idAgentPassed;

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAgent", idAgentPassed),
				new SqlParameter("@AgentBlogUrl", websiteUrl),
				new SqlParameter("@Username", username),
				new SqlParameter("@Password", password)
			};

			try
			{
				DbHelperSQL.RunProcedure("usp_TMP_BHHSNJ_AppendAgentBlogLog", parameters, out var rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM AppendAgentBlogLog {idAgentPassed},{websiteUrl},{username},{password} Error ", ex));
			}

			return false;
		}

		public static AgentBlog GetAgentBlog(int idAppUserPassed)
		{
			//we will override the parameter with curLoginUser IdUser if it is Agent
			var currentUser = AuthenticationManager.CurrentUser;
			idAppUserPassed = currentUser.RecordType == RecordType.Agent ? currentUser.IdAppUser : idAppUserPassed;

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAppUser", idAppUserPassed)
			};

			var ab = new AgentBlog(-1);
			try
			{
				var agentBlog = DbHelperSQL.RunProcedure("usp_TMP_BHHSNJ_GetAgentBlogByIdAppUser", parameters, "blog");
				ab = agentBlog != null && agentBlog.Tables.Count > 0 && agentBlog.Tables[0].Rows.Count > 0
					? new AgentBlog(agentBlog.Tables[0].Rows[0])
					: new AgentBlog(-10);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException($"CRM GetAgentBlog {idAppUserPassed} Error", ex));
			}

			return ab;

		}

		public static Dictionary<string, object> GetRenderContext()
		{
			var idAppUserContext = AuthenticationManager.CurrentUser.CurrentContext.IdAppUserContext;
			var renderContext = new Dictionary<string, object>();
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAppUserContext", idAppUserContext)
			};

			try
			{
				var result = DbHelperSQL.RunProcedure("usp_Utility_GetAgentByIdAppUserContext", parameters, "record");


				if (result != null && result.Tables.Count > 0)
				{
					renderContext = result.Tables[0].Rows[0].Table.Columns.Cast<DataColumn>()
						.ToDictionary(column => column.ColumnName,
							column => result.Tables[0].Rows[0][column.ColumnName]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"UserController.GetRenderContext for IdAppUserContext {idAppUserContext} Error ", ex));
			}

			return renderContext;
		}
	}
}

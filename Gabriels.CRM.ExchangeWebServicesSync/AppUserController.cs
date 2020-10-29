using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	public class AppUser
	{
		#region Fields and Properties
		public int IdAppUser { get; set; }


		public int IdWebsite { get; set; }

		public int ClientIdWebsite { get; set; }

		public int IdAppUserContext { get; set; }

		public int IdAccount { get; set; }

		public int IdAccountGroup { get; set; }

		public string IdAgent { get; set; }

		public string AccountHierarchy { get; set; }

		public string AuthenticationToken { get; set; }

		public string ExchangeSyncIdCalendar { get; set; }

		public string ExchangeSyncIdContactFolder { get; set; }

		public string ExchangeSyncSentEmail { get; set; }

		public bool ShouldSyncXceleratetoExchange { get; set; }

		public string ExchangeSyncLastModifiedToken { get; set; }

		public string Email { get; set; }

		public string LastSyncTimeStamp { get; set; }

		public bool ExchangeSyncEnabled { get; set; }

		public bool ExchangeFolderEnabled { get; set; }

		public string ExchangeSyncRefreshToken { get; set; }

		public bool UseTokenAuthentication { get { return !string.IsNullOrEmpty(ExchangeSyncRefreshToken); } }

		public bool ExchangeServerSyncEnabled { get; set; }

		public string ExchangeServer { get; set; }

		public string ExchangeServerEmail { get; set; }

		public string ExchangeServerLogin { get; set; }

		public string ExchangeServerPassword { get; set; }

		#endregion

		#region Constructors

		public AppUser(DataRow Record)
		{
			Email = (!Record.Table.Columns.Contains("Email") || Record["Email"] is DBNull) ? null : Convert.ToString(Record["Email"]);
			IdAppUser = !Record.Table.Columns.Contains("IdAppUser")  ? -1 : Convert.ToInt32(Record["IdAppUser"]);
			IdWebsite = (!Record.Table.Columns.Contains("IdWebsite") || Record["IdWebsite"] is DBNull) ? 0 : Convert.ToInt32(Record["IdWebsite"]);
			ClientIdWebsite = (!Record.Table.Columns.Contains("ClientIdWebsite") || Record["ClientIdWebsite"] is DBNull) ? 0 : Convert.ToInt32(Record["ClientIdWebsite"]);
			IdAppUserContext = !Record.Table.Columns.Contains("IdAppUserContext") ? -1 : Convert.ToInt32(Record["IdAppUserContext"]);
			IdAccount = !Record.Table.Columns.Contains("IdAccount") ? -1 : Convert.ToInt32(Record["IdAccount"]);
			IdAccountGroup = !Record.Table.Columns.Contains("IdAccountGroup") ? -1 : Convert.ToInt32(Record["IdAccountGroup"]);
			AuthenticationToken = Convert.ToString(Record["AuthenticationToken"]);
			IdAgent = (!Record.Table.Columns.Contains("IdAgent") || Record["IdAgent"] is DBNull) ? "" : Convert.ToString(Record["IdAgent"]);
			AccountHierarchy = (!Record.Table.Columns.Contains("AccountHierarchy") || Record["AccountHierarchy"] is DBNull) ? "" : Convert.ToString(Record["AccountHierarchy"]);
			ExchangeSyncIdCalendar = (!Record.Table.Columns.Contains("ExchangeSyncIdCalendar") || Record["ExchangeSyncIdCalendar"] is DBNull) ? null : Convert.ToString(Record["ExchangeSyncIdCalendar"]);

			//we are not using at the moment ExchangeSyncSentEmail and field is empty -  as the sent email folder belongs to well-known folders and we get reference using the enum for well-known folders ...
			ExchangeSyncSentEmail = (!Record.Table.Columns.Contains("ExchangeSyncSentEmail") || Record["ExchangeSyncSentEmail"] is DBNull) ? null : Convert.ToString(Record["ExchangeSyncSentEmail"]);
			ShouldSyncXceleratetoExchange = (Record.Table.Columns.Contains("ExchangeSyncIdCalendar") && Record.Table.Columns.Contains("ShouldSyncXcelerateToExchange") && (Convert.ToChar(Record["ShouldSyncXcelerateToExchange"]) == 'Y')) || (Record.Table.Columns.Contains("ExchangeSyncIdContactFolder") && Record.Table.Columns.Contains("ShouldSyncXcelerateToExchange") && (Convert.ToChar(Record["ShouldSyncXcelerateToExchange"]) == 'Y'));
			ExchangeSyncLastModifiedToken = (!Record.Table.Columns.Contains("ExchangeSyncLastModifiedToken") || Record["ExchangeSyncLastModifiedToken"] is DBNull) ? null : Convert.ToString(Record["ExchangeSyncLastModifiedToken"]);
			ExchangeSyncIdContactFolder = (!Record.Table.Columns.Contains("ExchangeSyncIdContactFolder") || Record["ExchangeSyncIdContactFolder"] is DBNull) ? null : Convert.ToString(Record["ExchangeSyncIdContactFolder"]);
			LastSyncTimeStamp = (!Record.Table.Columns.Contains("ExchangeSyncLastSyncTimeStamp") || Record["ExchangeSyncLastSyncTimeStamp"] is DBNull) ? null : Convert.ToString(Record["ExchangeSyncLastSyncTimeStamp"]);

			//Exchange Office365
			ExchangeFolderEnabled = (!Record.Table.Columns.Contains("ExchangeFolderEnabled") || Record["ExchangeFolderEnabled"] is DBNull) ? true : Convert.ToBoolean(Record["ExchangeFolderEnabled"]);
			ExchangeFolderEnabled = (!Record.Table.Columns.Contains("ExchangeFolderEnabled") || Record["ExchangeFolderEnabled"] is DBNull) ? true : Convert.ToBoolean(Record["ExchangeFolderEnabled"]);
			ExchangeSyncEnabled = (!Record.Table.Columns.Contains("ExchangeSyncEnabled") || Record["ExchangeSyncEnabled"] is DBNull) ? false : Convert.ToBoolean(Record["ExchangeSyncEnabled"]);
			ExchangeSyncRefreshToken = (!Record.Table.Columns.Contains("ExchangeSyncRefreshToken") || Record["ExchangeSyncRefreshToken"] is DBNull) ? null : Convert.ToString(Record["ExchangeSyncRefreshToken"]);

			//Exchange Server
			ExchangeServerSyncEnabled = (!Record.Table.Columns.Contains("ExchangeServerSyncEnabled") || Record["ExchangeServerSyncEnabled"] is DBNull) ? false : Convert.ToBoolean(Record["ExchangeServerSyncEnabled"]);
			ExchangeServer = (!Record.Table.Columns.Contains("ExchangeServer") || Record["ExchangeServer"] is DBNull) ? null : Convert.ToString(Record["ExchangeServer"]);
			ExchangeServerEmail = (!Record.Table.Columns.Contains("ExchangeServerEmail") || Record["ExchangeServerEmail"] is DBNull) ? null : Convert.ToString(Record["ExchangeServerEmail"]);
			ExchangeServerLogin = (!Record.Table.Columns.Contains("ExchangeServerLogin") || Record["ExchangeServerLogin"] is DBNull) ? null : Convert.ToString(Record["ExchangeServerLogin"]);
			ExchangeServerPassword = (!Record.Table.Columns.Contains("ExchangeServerPassword") || Record["ExchangeServerPassword"] is DBNull) ? null : Convert.ToString(Record["ExchangeServerPassword"]);
			if(!string.IsNullOrEmpty(ExchangeServerPassword)){
				ExchangeServerPassword = Encrypt.DecryptString(ExchangeServerPassword);
			}
		}
		#endregion
	}
	public static class AppUserController
	{
		public static List<AppUser> GetRenameExchangeFolderAppUsers()
		{
			List<AppUser> users = new List<AppUser>();

			SqlParameter[] parameters = new SqlParameter[]
												{
													new SqlParameter("@SyncType", Base.SyncType),
													new SqlParameter("@SyncProviderType", Base.SyncProviderType)
												};

			try
			{
				DataSet dsusers = DbHelperSQL.RunProcedure("usp_Temp_GetRenameExchangeFolderAppUsers", parameters, "Users");
				if (dsusers != null && dsusers.Tables != null && dsusers.Tables.Count > 0 && dsusers.Tables[0] != null && dsusers.Tables[0].Rows != null)
				{
					users.AddRange(from DataRow record in dsusers.Tables[0].Rows select new AppUser(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("ERROR IN GetRenameExchangeFolderAppUsers [usp_Utility_GetRenameExchangeFolderAppUsers @SyncType={0}  @SyncProviderType={1}]", Base.SyncType, Base.SyncProviderType), ex));
			}

			return users;
		}
		public static bool ResetExchangeSync(String AuthenticationToken, int SyncType, bool deleteExchangeFolder = false)
		{
			List<SqlParameter> parameters = new List<SqlParameter>
												{
													new SqlParameter("@AuthenticationToken", AuthenticationToken),
													new SqlParameter("@SyncType", SyncType),
													new SqlParameter("@RemoveFolder", deleteExchangeFolder),
													new SqlParameter("@SyncProviderType", Base.SyncProviderType)
												};

			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_Utility_ResetExchangeSync", parameters.ToArray(), out rowsAffected);
				return true;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("ERROR IN ResetExchangeSync [{0}] User[{1}]", SyncType, AuthenticationToken), ex));
			}
			return false;
		}

		public static bool SaveSyncLastModifiedToken(string AuthenticationToken, DateTime? ProcessedTimeStamp, string SyncLastModifiedToken)
		{
			List<SqlParameter> parameters = new List<SqlParameter>
												{
												new SqlParameter("@AuthenticationToken", AuthenticationToken)
												};

			if (Base.SyncType == SyncType.Calendar)
			{
				parameters.Add(new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncCalendarLastModifiedToken" : "@ExchangeServerSyncCalendarLastModifiedToken", SyncLastModifiedToken));
				parameters.Add(new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncCalendarLastSyncTimeStamp" : "@ExchangeServerSyncCalendarLastSyncTimeStamp", ProcessedTimeStamp));
			}
			else if (Base.SyncType == SyncType.Contacts)
			{
				parameters.Add(new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncContactFolderLastModifiedToken" : "@ExchangeServerSyncContactFolderLastModifiedToken", SyncLastModifiedToken));
				parameters.Add(new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncContactFolderLastSyncTimeStamp" : "@ExchangeServerSyncContactFolderLastSyncTimeStamp", ProcessedTimeStamp));
			}
			else if (Base.SyncType == SyncType.SentMailMessages)
			{
				parameters.Add(new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncSentMailFolderLastModifiedToken" : "@ExchangeServerSyncSentMailFolderLastModifiedToken", SyncLastModifiedToken));
				parameters.Add(new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncSentMailFolderLastSyncTimeStamp" : "@ExchangeServerSyncSentMailFolderLastSyncTimeStamp", ProcessedTimeStamp));
			}
			else if (Base.SyncType == SyncType.InboxMailMessages)
			{
				parameters.Add(new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncInboxLastModifiedToken" : "@ExchangeServerSyncInboxLastModifiedToken", SyncLastModifiedToken));
				parameters.Add(new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncInboxLastSyncTimeStamp" : "@ExchangeServerSyncInboxLastSyncTimeStamp", ProcessedTimeStamp));
			}

			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateAppUser", parameters.ToArray(), out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("SaveSyncLastModifiedToken ExchangeSyncLastModifiedToken [{0}] User[{1}]", SyncLastModifiedToken, AuthenticationToken), ex));
			}
			return false;
		}

		public static AppUser GetSyncAppUser(string AuthenticationToken, DateTime? LastSync = null)
		{

			try
			{
				//TODO - ask Brian to add one more parameter optional AuthenticationToken
				SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@SyncType", (int)Base.SyncType),
												new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											};

				DataSet users = DbHelperSQL.RunProcedure("usp_Utility_GetExchangeSyncAppUserByAuthenticationToken", parameters, "Users");
				if (users != null && users.Tables != null && users.Tables.Count > 0 && users.Tables[0].Rows != null && users.Tables[0].Rows.Count > 0)
				{
					return new AppUser(users.Tables[0].Rows[0]);
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException("Integration CalendarEventController.GetSyncAppUser Error", ex));

			}

			return null;

		}

		public static AppUser GetCreateCalendarUser(string AuthenticationToken)
		{

			try
			{
				SqlParameter[] parameters = new SqlParameter[]
										   {
												new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
										   };
				DataSet users = DbHelperSQL.RunProcedure("usp_Utility_CreateExchangeCalendar", parameters, "Users");
				if (users != null && users.Tables != null && users.Tables.Count > 0 && users.Tables[0].Rows != null && users.Tables[0].Rows.Count > 0)
				{
					return new AppUser(users.Tables[0].Rows[0]);
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException("Integration CalendarEventController.GetCreateCalendarUser  Error", ex));

			}

			return null;
		}

		public static bool CreateExchangeCalendar(string SyncIdCalendar, string AuthenticationToken)
		{
			//return true;
			//TODO: question about google syncid calendar

			var parameters = new List<SqlParameter>()
											{
												new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncIdCalendar" : "@ExchangeServerSyncIdCalendar", SyncIdCalendar),
												new SqlParameter("@AuthenticationToken", AuthenticationToken)
											};

			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateAppUser", parameters.ToArray(), out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("CreateCalendar {0} [user - {1}]", SyncIdCalendar, AuthenticationToken), ex));
			}
			return false;
		}

		public static bool SaveExchangeContactFolderData(string SyncIdFolder, string AuthenticationToken)
		{

			var parameters = new List<SqlParameter>()
											{
												new SqlParameter(Base.SyncProviderType == SyncProviderType.ExchangeOffice365 ? "@ExchangeSyncIdContactFolder" : "@ExchangeServerSyncIdContactFolder", SyncIdFolder),
												new SqlParameter("@AuthenticationToken", AuthenticationToken)
											};

			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateAppUser", parameters.ToArray(), out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("CreateContactFolder {0} [user - {1}]", SyncIdFolder, AuthenticationToken), ex));
			}
			return false;
		}

		public static AppUser GetCreateExchangeContactFolderUser(string AuthenticationToken)
		{
			try
			{
				SqlParameter[] parameters = new SqlParameter[]
											   {
												new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											   };

				DataSet users = DbHelperSQL.RunProcedure("usp_Utility_CreateExchangeContactFolder", parameters, "Users");
				if (users != null && users.Tables != null && users.Tables.Count > 0 && users.Tables[0].Rows != null && users.Tables[0].Rows.Count > 0)
				{
					return new AppUser(users.Tables[0].Rows[0]);

				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException("Integration ContactController.CreateExchangeContactFolderUser  Error", ex));

			}

			return null;
		}

		public static void LogFailedExchangeSync(string authenticationToken, string exceptionMessage)
		{

			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@SyncType", (int)Base.SyncType),
												new SqlParameter("@AuthenticationToken", authenticationToken),
												new SqlParameter("@ResponseLog", exceptionMessage),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											};
			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_LogExchangeSyncFailed", parameters, out rowsAffected);

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("LogFailedExchangeSync ERROR [user - {0}]", authenticationToken), ex));
			}

		}

		public static void LogMailMessage(int IdAppUserContext, String ContactEmails, string Body, bool EmailSent)
		{
			SqlParameter[] parameters = new SqlParameter[]
											 {
												new SqlParameter("@IdAppUserContext", IdAppUserContext),
												new SqlParameter("@ContactEmail", ContactEmails),
												new SqlParameter("@Message", Body),
												new SqlParameter("@EmailSent", EmailSent)
											 };

			string parametersValues = String.Join(",", parameters.Where(P => P.Value != null).Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());

			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_Utility_LogECSMessage", parameters, out rowsAffected);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("LogMailMessage error = params [{0}] ", parametersValues), ex));
			}

		}

		public static DateTime GetServerCurrentDate()
		{
			try
			{
				return (DateTime)DbHelperSQL.GetSingle("SELECT GETDATE()");
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException("GetServerCurrentDate  Error", ex));
			}

			return DateTime.Now;
		}
	}
}

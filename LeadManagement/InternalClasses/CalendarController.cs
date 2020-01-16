using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
	public static class CalendarController
	{
		#region Authorization

		public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

		#endregion

		#region Update Calendar Event
		public static bool UpdateEvent(int IdCalendarEvent,
										string Title,
										string Description,
										string IsPrivate,
										string StartDate,
										string EndDate,
										string IsAllDay,
										string IdEventType,
										string IdLead)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			string AuthenticationToken = currentUser.Token;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdCalendarEvent", IdCalendarEvent),
												new SqlParameter("@IdEventType", IdEventType),
												new SqlParameter("@Title", Title),
												new SqlParameter("@Description", Description),
												new SqlParameter("@IsPrivate", IsPrivate),
												new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(StartDate), currentUser.UTCOffsetMinutes)),
												new SqlParameter("@EndDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(EndDate), currentUser.UTCOffsetMinutes)),
												new SqlParameter("@IsAllDay", IsAllDay),
												new SqlParameter("@IdLead", IdLead ),
												new SqlParameter("@AuthenticationToken", AuthenticationToken)
											};

			string parametersValues = String.Join(",", parameters.Where(P => P.Value != null).Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
			// ExceptionLogger.LogException(new CRMException(String.Format("UpdateCalendarEvent parameters for testing - remove null parameters [usp_CRM_UpdateCalendarEvent {0}]", parametersValues)));
			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarEvent", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("UpdateCalendarEvent [{0}]", parametersValues), ex));
			}
			return false;

		}
		#endregion

		#region Add Calendar Event
		public static int AddEvent(string Title,
									string Description,
									char IsPrivate,
									string StartDate,
									string EndDate,
									char IsAllDay,
									int IdEventType = 10,
									int IdLead = 0,
									string IdListing = null)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			int IdAccount = currentUser.IdAccount;
			int IdAccountGroup = currentUser.IdAccountGroup;
			string IdAgent = currentUser.IdAgent;
			int IdAppUser = currentUser.IdAppUser;

			string parametersValues = "";
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdAppUser", IdAppUser ),
												new SqlParameter("@IdAccountGroup", IdAccountGroup ),
												new SqlParameter("@IdAccount", IdAccount ),
												new SqlParameter("@IdAgent", IdAgent  ),
												new SqlParameter("@IdEventType", IdEventType),
												new SqlParameter("@Title", Title),
												new SqlParameter("@Description", Description),
												new SqlParameter("@IsPrivate", IsPrivate),
												new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(StartDate), currentUser.UTCOffsetMinutes)),
												new SqlParameter("@EndDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(EndDate), currentUser.UTCOffsetMinutes)),
												new SqlParameter("@IsAllDay", IsAllDay),
												new SqlParameter("@IdLead", IdLead ),
												new SqlParameter("@IdListing", IdListing )

											};
			try
			{
				parametersValues = String.Join(",", parameters.Where(P => P.Value != null).Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
				ExceptionLogger.LogException(new CRMException(parametersValues));
				DataSet newEvent = DbHelperSQL.RunProcedure("usp_CRM_CreateCalendarEvent", parameters, "Event");
				if (newEvent != null)
				{
					DataRow row = newEvent.Tables[0].Rows[0];
					return Convert.ToInt32(row["IdCalendarEvent"]);
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("CRM Adding Calendar Events for {0} Error [parameters value {1}]", IdAgent ?? IdAccount.ToString(), parametersValues), ex));

			}
			return -1;
		}

		#endregion

		#region Get Events
		public static List<CalendarEvent> GetCalendarEvents(string IdListing = null)
		{
			AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewCalendar });

			var currentUser = AuthenticationManager.CurrentUser;
			int IdAppUser = currentUser.IdAppUser;
			int IdAccount = currentUser.IdAccount;
			int IdAccountGroup = currentUser.IdAccountGroup;
			string IdAgent = currentUser.IdAgent;


			List<CalendarEvent> events = new List<CalendarEvent>();
			SqlParameter[] parameters = {
												new SqlParameter("@IdAppUser", IdAppUser),
												new SqlParameter("@IdAccountGroup", IdAccountGroup),
												new SqlParameter("@IdAccount", IdAccount),
												new SqlParameter("@IdAgent", IdAgent),
												new SqlParameter("@IdListing", IdListing)
											};
			try
			{
				DataSet eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetCalendarEvent", parameters, "Events");
				if (eventResult != null)
				{
					events.AddRange(from DataRow record in eventResult.Tables[0].Rows select new CalendarEvent(record));
					//changes to Google Sync - now we return all events, for .net lets filter to only active events
					events = events.Where(R => R.IdEventStatus > 0).ToList();
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM Retrieving Calendar Events for {IdAgent ?? IdAccount.ToString()} Error ", ex));
			}

			return events;
		}

		public static RecurringEvent GetRecurringEventById(int idRecurringEvent)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idAgent = currentUser.IdAgent;

			var parameters = new[]
			{
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent),
				new SqlParameter("@IdRecurringEvent", idRecurringEvent)
			};
			try
			{
				var eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetCalendarRecurringEventById",
					parameters, "Event");
				if (eventResult != null && eventResult.Tables[0].Rows.Count > 0)
				{
					return new RecurringEvent(eventResult.Tables[0].Rows[0]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM Retrieving Calendar RecurringEvent id = {idRecurringEvent.ToString()} Error ", ex));
			}

			return null;
		}
		
		#endregion

		#region DeleteEvent, Mark as Completed
		public static bool UpdateEventStatus(int IdCalendarEvent, EventStatus EventStatus)
		{
			//return true;
			//TODO: the procedure
			var currentUser = AuthenticationManager.CurrentUser;
			string AuthenticationToken = currentUser.Token;

			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdCalendarEvent", IdCalendarEvent),
												new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@IdEventStatus", (int)EventStatus)
											};
			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarEvent", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("DeleteCalendarEvent {0}", IdCalendarEvent), ex));
			}
			return false;
		}
		#endregion

		#region CreateCalendarRecurringEvent

		public static int CreateCalendarRecurringEvent(
			string title,
			string description,
			char isPrivate,
			char isAllDay,
			char isRepeating,
			string repeatType,
			string repeatDays,
			string startDate,
			string endDate,
			string startTime,
			string endTime,
			int idEventType = 10,
			int idLead = 0,
			string idListing = null)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idAgent = currentUser.IdAgent;
			var idAppUser = currentUser.IdAppUser;

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var startDateTimeZoneConverted = timezoneBL.ConvertToServerTimeZone(
				timezoneBL.ConvertStringToDateTime(startDate), currentUser.UTCOffsetMinutes);
			var endDateTimeZoneConverted = timezoneBL.ConvertToServerTimeZone(
				timezoneBL.ConvertStringToDateTime(endDate), currentUser.UTCOffsetMinutes);
			var parameters = new[]
			{
				new SqlParameter("@IdAppUser", idAppUser),
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent),
				new SqlParameter("@Title", title),
				new SqlParameter("@Description", description),
				new SqlParameter("@IsPrivate", isPrivate),
				new SqlParameter("@IsAllDay", isAllDay),
				new SqlParameter("@IsRepeating", isRepeating),
				new SqlParameter("@RepeatType", repeatType),
				new SqlParameter("@RepeatDays", repeatDays),
				new SqlParameter("@StartDate", startDateTimeZoneConverted),
				new SqlParameter("@EndDate", endDateTimeZoneConverted),
				new SqlParameter("@StartTime", startDateTimeZoneConverted != null
					? startDateTimeZoneConverted.Value.ToShortTimeString()
					: string.Empty),
				new SqlParameter("@EndTime", endDateTimeZoneConverted != null
					? endDateTimeZoneConverted.Value.ToShortTimeString()
					: string.Empty),
				new SqlParameter("@IdEventType", idEventType),
				new SqlParameter("@IdLead", idLead),
				new SqlParameter("@IdListing", idListing)
			};
			try
			{
				var parametersValues = string.Join(",", parameters.Where(
						sqlParameter => sqlParameter.Value != null).Select(parameter =>
						$" {parameter.ParameterName}='{((parameter.Value != null) ? parameter.Value.ToString() : "null")}'")
					.ToArray());
				ExceptionLogger.LogException(new CRMException(parametersValues));
				var newRecurringEvent = DbHelperSQL.RunProcedure("usp_CRM_CreateCalendarRecurringEvent", parameters,
					"RecurringEvent");
				if (newRecurringEvent != null)
				{
					var row = newRecurringEvent.Tables[0].Rows[0];
					return Convert.ToInt32(row["IdRecurringEvent"]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CreateCalendarRecurringEvent {title} - {Convert.ToString(idAccount)}  {(string.IsNullOrEmpty(idAgent) ? "Admin" : idAgent)} {ex.Message}"));
			}

			return -1;
		}

		#endregion

		#region Update RecurringEvent

		public static bool UpdateRecurringEvent(
			int idRecurringEvent,
			string title,
			string description,
			char isPrivate,
			char isAllDay,
			char isRepeating,
			string repeatType,
			string repeatDays,
			char forceUpdate,
			string startDate,
			string endDate,
			string startTime,
			string endTime,
			int idEventType = 10,
			string idLead = null)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idAgent = currentUser.IdAgent;
			var idAppUser = currentUser.IdAppUser;

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var startDateTimeZoneConverted = timezoneBL.ConvertToServerTimeZone(
				timezoneBL.ConvertStringToDateTime(startDate), currentUser.UTCOffsetMinutes);
			var endDateTimeZoneConverted = timezoneBL.ConvertToServerTimeZone(
				timezoneBL.ConvertStringToDateTime(endDate), currentUser.UTCOffsetMinutes);
			var parameters = new[]
			{
				new SqlParameter("@IdRecurringEvent", idRecurringEvent),
				new SqlParameter("@IdEventType", idEventType),
				new SqlParameter("@Title", title),
				new SqlParameter("@Description", description),
				new SqlParameter("@IsPrivate", isPrivate),
				new SqlParameter("@IsRepeating", isRepeating),
				new SqlParameter("@RepeatType", repeatType),
				new SqlParameter("@RepeatDays", repeatDays),
				new SqlParameter("@ForceUpdate", forceUpdate),
				new SqlParameter("@StartDate", startDateTimeZoneConverted),
				new SqlParameter("@EndDate", endDateTimeZoneConverted),
				new SqlParameter("@StartTime", startDateTimeZoneConverted != null
						? startDateTimeZoneConverted.Value.ToShortTimeString()
						: string.Empty),
				new SqlParameter("@EndTime", endDateTimeZoneConverted != null
						? endDateTimeZoneConverted.Value.ToShortTimeString()
						: string.Empty),
				new SqlParameter("@IsAllDay ", isAllDay),
				new SqlParameter("@IdLead", idLead),
				new SqlParameter("@IdAppUser", idAppUser),
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent)
			};

			var parametersValues = string.Join(",", parameters.Select(sqlParameter =>
					$"{sqlParameter.ParameterName}='{((sqlParameter.Value != null) ? sqlParameter.Value.ToString() : "null")}',")
				.ToArray());
			try
			{
				var rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarRecurringEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"UpdateRecurringEvent {title} - {Convert.ToString(idAccount)}  {(string.IsNullOrEmpty(idAgent) ? "Admin" : idAgent)} {ex.Message}"));
			}
			return false;
		}

		#endregion

		#region Delete RecurringEvent

		public static bool DeleteRecurringEvent(int idRecurringEvent, char forceUpdate)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idAgent = currentUser.IdAgent;
			var idAppUser = currentUser.IdAppUser;

			var parameters = new[]
			{
				new SqlParameter("@IdRecurringEvent", idRecurringEvent),
				new SqlParameter("@ForceUpdate", forceUpdate),
				new SqlParameter("@IdAppUser", idAppUser),
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent)
			};

			var parametersValues = string.Join(",", parameters.Select(sqlParameter =>
					$"{sqlParameter.ParameterName}='{(sqlParameter.Value != null ? sqlParameter.Value.ToString() : "null")}',")
				.ToArray());
			try
			{
				var rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteCalendarRecurringEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DeleteRecurringEvent {(string.IsNullOrEmpty(idAgent) ? "Admin" : idAgent)} {ex}"));
			}

			return false;
		}

		#endregion
		
		#region Get RSVPEvents
		public static List<RsvpEvent> GetRsvpEvents()
		{
			var currentUser = AuthenticationManager.CurrentUser;
			int IdAppUser = currentUser.IdAppUser;
			int IdAccount = currentUser.IdAccount;
			int IdAccountGroup = currentUser.IdAccountGroup;
			string IdAgent = currentUser.IdAgent;

			List<RsvpEvent> events = new List<RsvpEvent>();
			SqlParameter[] parameters = new SqlParameter[]
											  {
													new SqlParameter("@IdAppUser", IdAppUser),
													new SqlParameter("@IdAccountGroup", IdAccountGroup),
													new SqlParameter("@IdAccount", IdAccount),
													new SqlParameter("@IdAgent", IdAgent)

											  };
			try
			{
				DataSet eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetRSVPEvents", parameters, "Events");
				if (eventResult != null)
				{
					events.AddRange(from DataRow record in eventResult.Tables[0].Rows select new RsvpEvent(record));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("CRM Retrieving RSVP Events for {0} Error ", IdAccount.ToString()), ex));

			}

			return events;
		}

		#endregion

		#region Get RSVP Event Recipients
		public static List<string> GetRsvpEventRecipientsById(int IdRSVPEvent)
		{
			List<string> recipients = new List<string>();
			SqlParameter[] parameters = new SqlParameter[]
											  {
												new SqlParameter("@IdRSVPEvent", IdRSVPEvent)

											  };
			try
			{
				DataSet eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetRSVPEventRecipientsById", parameters, "Events");
				if (eventResult != null)
				{
					recipients.AddRange(from DataRow record in eventResult.Tables[0].Rows select Convert.ToString(record["Name"]));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("CRM GetRsvpEventRecipientsById {0} Error ", IdRSVPEvent.ToString()), ex));

			}

			return recipients;
		}
		#endregion

		#region AddRsvpEvent
		public static int AddRsvpEvent(string Name,
									  string Description,
									  string StartDate,
									  string EndDate,
									  char IsAllDay,
									  int ParticipantLimit = 0)
		{

			var currentUser = AuthenticationManager.CurrentUser;
			int IdAccount = currentUser.IdAccount;
			int IdAccountGroup = currentUser.IdAccountGroup;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			SqlParameter[] parameters = new SqlParameter[]
												{
													new SqlParameter("@IdAccountGroup", IdAccountGroup ),
													new SqlParameter("@IdAccount", IdAccount ),
													new SqlParameter("@Name", Name),
													new SqlParameter("@Description", Description),
													new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(StartDate), currentUser.UTCOffsetMinutes)),
													new SqlParameter("@EndDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(EndDate), currentUser.UTCOffsetMinutes)),
													new SqlParameter("@IsAllDay", IsAllDay),
													new SqlParameter("@ParticipantLimit", ParticipantLimit)


												};
			try
			{
				DataSet newEvent = DbHelperSQL.RunProcedure("usp_CRM_CreateRSVPEvent", parameters, "Event");
				if (newEvent != null)
				{
					DataRow row = newEvent.Tables[0].Rows[0];
					return Convert.ToInt32(row["IdRSVPEvent"]);
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("CRM Adding RSVP Events for {0} Error ", IdAccount.ToString()), ex));

			}
			return -1;
		}

		#endregion

		#region Delete RSVP Event
		public static bool DeleteRsvpEvent(int IdRsvpEvent)
		{
			//usp_CRM_DeleteRSVPEvent
			//@IdRSVPEvent
			SqlParameter[] parameters = new SqlParameter[]
										   {
												new SqlParameter("@IdRSVPEvent", IdRsvpEvent)
										   };

			//string parametersValues = String.Join(",", parameters.Where(P => P.Value != null).Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());

			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteRSVPEvent", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("DeleteRSVPEvent [{0}]", IdRsvpEvent), ex));
			}
			return false;
		}
		#endregion

		#region Update RSVP Event
		public static bool UpdateRsvpEvent(int IdRsvpEvent,
										string Name,
										string Description,
										string StartDate,
										string EndDate,
										string IsAllDay,
										int ParticipantLimit,
										string Active = null
									   )
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();

			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdRsvpEvent", IdRsvpEvent),
												new SqlParameter("@Name", Name),
												new SqlParameter("@Description", Description),
												new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(StartDate), currentUser.UTCOffsetMinutes)),
												new SqlParameter("@EndDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(EndDate), currentUser.UTCOffsetMinutes)),
												new SqlParameter("@IsAllDay", IsAllDay),
												new SqlParameter("@ParticipantLimit", ParticipantLimit ),
												new SqlParameter("@Active", Active )
											};

			string parametersValues = String.Join(",", parameters.Where(P => P.Value != null).Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());

			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateRSVPEvent", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("UpdateRsvpEvent [{0}]", parametersValues), ex));
			}
			return false;

		}
		#endregion
		
		#region Acknowledge RSVPEvent

		//
		public static bool AcknowledgeRsvpEvent(int IdRsvpEvent)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			int IdAppUser = currentUser.IdAppUser;
			int IdAccount = currentUser.IdAccount;
			int IdAccountGroup = currentUser.IdAccountGroup;
			string IdAgent = currentUser.IdAgent;
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdAccountGroup", IdAccountGroup),
												new SqlParameter("@IdAccount", IdAccount),
												new SqlParameter("@IdAgent", IdAgent),
												new SqlParameter("@IdRsvpEvent", IdRsvpEvent),
												new SqlParameter("@IdAppUser", IdAppUser)
											};

			string parametersValues = String.Join(",", parameters.Where(P => P.Value != null).Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());

			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_AcknowledgeRSVPEvent", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("AcknowledgeRSVPEvent [{0}]", parametersValues), ex));
			}
			return false;

		}
		#endregion
		public static RsvpEvent GetRsvpEventById(int IdRSVPEvent)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			string AuthenticationToken = currentUser.Token;

			SqlParameter[] parameters = new SqlParameter[]
											{
											   new SqlParameter("@IdRSVPEvent", IdRSVPEvent),
											  new SqlParameter("@AuthenticationToken", AuthenticationToken),
											};
			try
			{
				DataSet eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetRSVPEventById", parameters, "Events");
				if (eventResult != null && eventResult.Tables.Count > 0 && eventResult.Tables[0].Rows.Count > 0)
				{
					return new RsvpEvent(eventResult.Tables[0].Rows[0]);
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("CRM GetRsvpEventRecipientsById {0} Error ", IdRSVPEvent.ToString()), ex));
				return null;
			}

			return null;
		}
	}
}
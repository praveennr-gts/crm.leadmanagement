using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Gabriels.CRM.LeadManagement
{
	public static class CalendarController
	{
		#region Authorization

		public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

		#endregion

		#region Update Calendar Event

		public static bool UpdateEvent(int idCalendarEvent,
			string title,
			string description,
			string isPrivate,
			string startDate,
			string endDate,
			string isAllDay,
			string idEventType,
			string idLead)
		{
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var parameters = new[]
			{
				new SqlParameter("@IdCalendarEvent", idCalendarEvent),
				new SqlParameter("@IdEventType", idEventType),
				new SqlParameter("@Title", title),
				new SqlParameter("@Description", description),
				new SqlParameter("@IsPrivate", isPrivate),
				new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(
					timezoneBL.ConvertStringToDateTime(startDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
				new SqlParameter("@EndDate", timezoneBL.ConvertToServerTimeZone(
					timezoneBL.ConvertStringToDateTime(endDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
				new SqlParameter("@IsAllDay", isAllDay),
				new SqlParameter("@IdLead", idLead),
				new SqlParameter("@AuthenticationToken", AuthenticationManager.CurrentUser.Token)
			};

			var parametersValues = string.Join(",", parameters.Where(p => p.Value != null).Select(p =>
					$" {p.ParameterName}='{((p.Value != null) ? p.Value.ToString() : "null")}'")
				.ToArray());
			// ExceptionLogger.LogException(new CRMException(string.Format("UpdateCalendarEvent parameters for testing - remove null parameters [usp_CRM_UpdateCalendarEvent {0}]", parametersValues)));
			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"UpdateCalendarEvent [{parametersValues}]", ex));
			}

			return false;
		}

		#endregion

		#region Add Calendar Event

		public static int AddEvent(string title,
			string description,
			char isPrivate,
			string startDate,
			string endDate,
			char isAllDay,
			int idEventType = 10,
			int idLead = 0,
			string idListing = null)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idAgent = currentUser.IdAgent;
			var idAppUser = currentUser.IdAppUser;

			var parametersValues = string.Empty;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var parameters = new[]
			{
				new SqlParameter("@IdAppUser", idAppUser),
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent),
				new SqlParameter("@IdEventType", idEventType),
				new SqlParameter("@Title", title),
				new SqlParameter("@Description", description),
				new SqlParameter("@IsPrivate", isPrivate),
				new SqlParameter("@StartDate",
					timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(startDate),
						currentUser.UTCOffsetMinutes)),
				new SqlParameter("@EndDate",
					timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(endDate),
						currentUser.UTCOffsetMinutes)),
				new SqlParameter("@IsAllDay", isAllDay),
				new SqlParameter("@IdLead", idLead),
				new SqlParameter("@IdListing", idListing)
			};
			try
			{
				parametersValues = string.Join(",", parameters.Where(p => p.Value != null).Select(p =>
						$" {p.ParameterName}='{((p.Value != null) ? p.Value.ToString() : "null")}'")
					.ToArray());
				ExceptionLogger.LogException(new CRMException(parametersValues));
				var newEvent = DbHelperSQL.RunProcedure("usp_CRM_CreateCalendarEvent", parameters, "Event");
				if (newEvent != null)
				{
					var row = newEvent.Tables[0].Rows[0];
					return Convert.ToInt32(row["IdCalendarEvent"]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM Adding Calendar Events for {idAgent ?? idAccount.ToString()} Error [parameters value {parametersValues}]",
					ex));
			}

			return -1;
		}

		#endregion

		#region Get Events

		public static List<CalendarEvent> GetCalendarEvents(string idListing = null)
		{
			AuthorizationManager.UserHasPermissions(new[] {PermissionKey.ViewCalendar});

			var currentUser = AuthenticationManager.CurrentUser;
			var idAppUser = currentUser.IdAppUser;
			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idAgent = currentUser.IdAgent;

			var events = new List<CalendarEvent>();
			var parameters = new[]
			{
				new SqlParameter("@IdAppUser", idAppUser),
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent),
				new SqlParameter("@IdListing", idListing)
			};
			try
			{
				var eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetCalendarEvent", parameters, "Events");
				if (eventResult != null)
				{
					events.AddRange(from DataRow record in eventResult.Tables[0].Rows select new CalendarEvent(record));
					//changes to Google Sync - now we return all events, for .net lets filter to only active events
					events = events.Where(r => r.IdEventStatus > 0).ToList();
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM Retrieving Calendar Events for {idAgent ?? idAccount.ToString()} Error ", ex));
			}

			return events;
		}

		public static RecurringEvent GetRecurringEventById(int idRecurringEvent)
		{
			var parameters = new[]
			{
				new SqlParameter("@IdAccountGroup", AuthenticationManager.CurrentUser.IdAccountGroup),
				new SqlParameter("@IdAccount", AuthenticationManager.CurrentUser.IdAccount),
				new SqlParameter("@IdAgent", AuthenticationManager.CurrentUser.IdAgent),
				new SqlParameter("@IdRecurringEvent", idRecurringEvent)
			};
			try
			{
				var eventResult = DbHelperSQL.RunProcedure(
					"usp_CRM_GetCalendarRecurringEventById", parameters, "Event");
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

		public static bool UpdateEventStatus(int idCalendarEvent, EventStatus eventStatus)
		{
			//return true;
			//TODO: the procedure
			var parameters = new[]
			{
				new SqlParameter("@IdCalendarEvent", idCalendarEvent),
				new SqlParameter("@AuthenticationToken", AuthenticationManager.CurrentUser.Token),
				new SqlParameter("@IdEventStatus", (int) eventStatus)
			};
			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"DeleteCalendarEvent {idCalendarEvent}", ex));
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
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var startDateTimeZoneConverted = timezoneBL.ConvertToServerTimeZone(
				timezoneBL.ConvertStringToDateTime(startDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes);
			var endDateTimeZoneConverted = timezoneBL.ConvertToServerTimeZone(
				timezoneBL.ConvertStringToDateTime(endDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes);
			var parameters = new[]
			{
				new SqlParameter("@IdAppUser", AuthenticationManager.CurrentUser.IdAppUser),
				new SqlParameter("@IdAccountGroup", AuthenticationManager.CurrentUser.IdAccountGroup),
				new SqlParameter("@IdAccount", AuthenticationManager.CurrentUser.IdAccount),
				new SqlParameter("@IdAgent", AuthenticationManager.CurrentUser.IdAgent),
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
				ExceptionLogger.LogException(new CRMException(string.Format(
					"CreateCalendarRecurringEvent {0} - {1}  {2} {3}",
					title,
					Convert.ToString(AuthenticationManager.CurrentUser.IdAccount),
					string.IsNullOrEmpty(AuthenticationManager.CurrentUser.IdAgent)
						? "Admin"
						: AuthenticationManager.CurrentUser.IdAgent, ex.Message)));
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
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var startDateTimeZoneConverted = timezoneBL.ConvertToServerTimeZone(
				timezoneBL.ConvertStringToDateTime(startDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes);
			var endDateTimeZoneConverted = timezoneBL.ConvertToServerTimeZone(
				timezoneBL.ConvertStringToDateTime(endDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes);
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
				new SqlParameter("@IdAppUser", AuthenticationManager.CurrentUser.IdAppUser),
				new SqlParameter("@IdAccountGroup", AuthenticationManager.CurrentUser.IdAccountGroup),
				new SqlParameter("@IdAccount", AuthenticationManager.CurrentUser.IdAccount),
				new SqlParameter("@IdAgent", AuthenticationManager.CurrentUser.IdAgent)
			};

			var parametersValues = string.Join(",", parameters.Select(sqlParameter =>
					$"{sqlParameter.ParameterName}='{((sqlParameter.Value != null) ? sqlParameter.Value.ToString() : "null")}',")
				.ToArray());
			ExceptionLogger.LogException(new CRMException(parametersValues));

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarRecurringEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("UpdateRecurringEvent {0} - {1}  {2} {3}",
					title,
					Convert.ToString(AuthenticationManager.CurrentUser.IdAccount),
					string.IsNullOrEmpty(AuthenticationManager.CurrentUser.IdAgent)
						? "Admin"
						: AuthenticationManager.CurrentUser.IdAgent, ex.Message)));
			}

			return false;
		}

		#endregion

		#region Delete RecurringEvent

		public static bool DeleteRecurringEvent(int idRecurringEvent, char forceUpdate)
		{
			var parameters = new[]
			{
				new SqlParameter("@IdRecurringEvent", idRecurringEvent),
				new SqlParameter("@ForceUpdate", forceUpdate),
				new SqlParameter("@IdAppUser", AuthenticationManager.CurrentUser.IdAppUser),
				new SqlParameter("@IdAccountGroup", AuthenticationManager.CurrentUser.IdAccountGroup),
				new SqlParameter("@IdAccount", AuthenticationManager.CurrentUser.IdAccount),
				new SqlParameter("@IdAgent", AuthenticationManager.CurrentUser.IdAgent)
			};

			var parametersValues = string.Join(",", parameters.Select(sqlParameter =>
					$"{sqlParameter.ParameterName}='{(sqlParameter.Value != null ? sqlParameter.Value.ToString() : "null")}',")
				.ToArray());
			ExceptionLogger.LogException(new CRMException(parametersValues));
			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteCalendarRecurringEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("DeleteRecurringEvent {0} {1}",
					string.IsNullOrEmpty(AuthenticationManager.CurrentUser.IdAgent)
						? "Admin"
						: AuthenticationManager.CurrentUser.IdAgent, ex)));
			}

			return false;
		}

		#endregion

		#region Get RSVPEvents

		public static List<RsvpEvent> GetRsvpEvents()
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var idAppUser = currentUser.IdAppUser;
			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idAgent = currentUser.IdAgent;

			var events = new List<RsvpEvent>();
			var parameters = new[]
			{
				new SqlParameter("@IdAppUser", idAppUser),
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent)
			};

			var eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetRSVPEvents", parameters, "Events");
			try
			{
				if (eventResult != null)
				{
					events.AddRange(from DataRow record in eventResult.Tables[0].Rows select new RsvpEvent(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM Retrieving RSVP Events for {idAccount.ToString()} Error ", ex));
			}

			return events;
		}

		#endregion

		#region Get RSVP Event Recipients

		public static List<string> GetRsvpEventRecipientsById(int idRsvpEvent)
		{
			var recipients = new List<string>();
			var parameters = new[]
			{
				new SqlParameter("@IdRSVPEvent", idRsvpEvent)
			};

			try
			{
				var eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetRSVPEventRecipientsById", parameters, "Events");
				if (eventResult != null)
				{
					recipients.AddRange(from DataRow record in eventResult.Tables[0].Rows
						select Convert.ToString(record["Name"]));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM GetRsvpEventRecipientsById {idRsvpEvent.ToString()} Error ", ex));
			}

			return recipients;
		}

		#endregion

		#region AddRsvpEvent

		public static int AddRsvpEvent(string name,
			string description,
			string startDate,
			string endDate,
			char isAllDay,
			int participantLimit = 0)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var parameters = new[]
			{
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@Name", name),
				new SqlParameter("@Description", description),
				new SqlParameter("@StartDate",
					timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(startDate),
						currentUser.UTCOffsetMinutes)),
				new SqlParameter("@EndDate",
					timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(endDate),
						currentUser.UTCOffsetMinutes)),
				new SqlParameter("@IsAllDay", isAllDay),
				new SqlParameter("@ParticipantLimit", participantLimit)
			};
			try
			{
				var newEvent = DbHelperSQL.RunProcedure("usp_CRM_CreateRSVPEvent", parameters, "Event");
				if (newEvent != null)
				{
					var row = newEvent.Tables[0].Rows[0];
					return Convert.ToInt32(row["IdRSVPEvent"]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM Adding RSVP Events for {idAccount.ToString()} Error ", ex));
			}

			return -1;
		}

		#endregion

		#region Delete RSVP Event

		public static bool DeleteRsvpEvent(int idRsvpEvent)
		{
			//usp_CRM_DeleteRSVPEvent
			//@IdRSVPEvent
			var parameters = new[]
			{
				new SqlParameter("@IdRSVPEvent", idRsvpEvent)
			};

			//string parametersValues = string.Join(",", parameters.Where(P => P.Value != null).Select(P => string.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteRSVPEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"DeleteRSVPEvent [{idRsvpEvent}]", ex));
			}

			return false;
		}

		#endregion

		#region Update RSVP Event

		public static bool UpdateRsvpEvent(int idRsvpEvent,
			string name,
			string description,
			string startDate,
			string endDate,
			string isAllDay,
			int participantLimit,
			string active = null
		)
		{
			if (isAllDay == null)
			{
				throw new ArgumentNullException(nameof(isAllDay));
			}

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			var parameters = new[]
			{
				new SqlParameter("@IdRsvpEvent", idRsvpEvent),
				new SqlParameter("@Name", name),
				new SqlParameter("@Description", description),
				new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(
					timezoneBL.ConvertStringToDateTime(startDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
				new SqlParameter("@EndDate", timezoneBL.ConvertToServerTimeZone(
					timezoneBL.ConvertStringToDateTime(endDate), AuthenticationManager.CurrentUser.UTCOffsetMinutes)),
				new SqlParameter("@IsAllDay", isAllDay),
				new SqlParameter("@ParticipantLimit", participantLimit),
				new SqlParameter("@Active", active)
			};

			var parametersValues = string.Join(",", parameters.Where(p => p.Value != null).Select(p =>
					$" {p.ParameterName}='{((p.Value != null) ? p.Value.ToString() : "null")}'")
				.ToArray());

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateRSVPEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"UpdateRsvpEvent [{parametersValues}]", ex));
			}

			return false;
		}

		#endregion

		#region Acknowledge RSVPEvent

		//
		public static bool AcknowledgeRsvpEvent(int idRsvpEvent)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var idAppUser = currentUser.IdAppUser;
			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idAgent = currentUser.IdAgent;
			var parameters = new[]
			{
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent),
				new SqlParameter("@IdRsvpEvent", idRsvpEvent),
				new SqlParameter("@IdAppUser", idAppUser)
			};

			var parametersValues = string.Join(",", parameters.Where(p => p.Value != null).Select(p =>
					$" {p.ParameterName}='{((p.Value != null) ? p.Value.ToString() : "null")}'")
				.ToArray());

			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_AcknowledgeRSVPEvent", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"AcknowledgeRSVPEvent [{parametersValues}]", ex));
			}

			return false;
		}

		#endregion

		public static RsvpEvent GetRsvpEventById(int idRsvpEvent)
		{
			var parameters = new[]
			{
				new SqlParameter("@IdRSVPEvent", idRsvpEvent),
				new SqlParameter("@AuthenticationToken", AuthenticationManager.CurrentUser.Token),
			};
			try
			{
				var eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetRSVPEventById", parameters, "Events");
				if (eventResult != null && eventResult.Tables.Count > 0 && eventResult.Tables[0].Rows.Count > 0)
				{
					return new RsvpEvent(eventResult.Tables[0].Rows[0]);
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM GetRsvpEventRecipientsById {idRsvpEvent.ToString()} Error ", ex));
				return null;
			}

			return null;
		}
	}
}
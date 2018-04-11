using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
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
        [RequiresAuthentication]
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
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCalendarEvent", IdCalendarEvent),
                                                new SqlParameter("@IdEventType", IdEventType),
                                                new SqlParameter("@Title", Title),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@IsPrivate", IsPrivate),
                                                new SqlParameter("@StartDate", StartDate),
                                                new SqlParameter("@EndDate", EndDate),
                                                new SqlParameter("@IsAllDay", IsAllDay),
                                                new SqlParameter("@IdLead", IdLead ),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken)                                               
                                            };

            string parametersValues = String.Join(",", parameters.Where(P => P.Value!=null).Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
            //ExceptionLogger.LogException(new CRMException(String.Format("UpdateCalendarEvent parameters for testing - remove null parameters [usp_CRM_UpdateCalendarEvent {0}]", parametersValues)));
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
        [RequiresAuthentication]
        public static int AddEvent( string Title, 
                                    string Description, 
                                    char IsPrivate,
                                    string StartDate,
                                    string EndDate, 
                                    char IsAllDay ,
                                    int IdEventType = 10,
                                    int IdLead = 0,                                    
                                    string IdListing = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null; 
            int IdAppUser = currentUser.IdAppUser;

            string parametersValues = "";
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
                                                new SqlParameter("@StartDate", StartDate),
                                                new SqlParameter("@EndDate", EndDate),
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
        [RequiresAuthentication]
        public static List<CalendarEvent> GetCalendarEvents(string IdListing = null)
        {
			AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewCalendar });

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;            
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;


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
                ExceptionLogger.LogException(new CRMException($"CRM Retrieving Calendar Events for {IdAgent ?? IdAccount.ToString()} Error ", ex));
            }

            return events;
        }
        [RequiresAuthentication]
        public static List<RecurringEvent> GetRecurringEvents()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            List<RecurringEvent> events = new List<RecurringEvent>();

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAgent", IdAgent)
                                            };
            try
            {
                DataSet eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetCalendarRecurringEvent", parameters, "Events");
                if (eventResult != null)
                {
                    events.AddRange(from DataRow record in eventResult.Tables[0].Rows select new RecurringEvent(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Retrieving Calendar RecurringEvents for {0} Error ", IdAgent ?? IdAccount.ToString()), ex));

            }

            return events;
        }
        [RequiresAuthentication]
        public static RecurringEvent GetRecurringEventById(int IdRecurringEvent)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdRecurringEvent", IdRecurringEvent)
                                            };
            try
            {
                DataSet eventResult = DbHelperSQL.RunProcedure("usp_CRM_GetCalendarRecurringEventById", parameters, "Event");
                if (eventResult != null && eventResult.Tables[0].Rows.Count > 0 )
                {
                    return new RecurringEvent(eventResult.Tables[0].Rows[0]);
                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Retrieving Calendar RecurringEvent id = {0} Error ", IdRecurringEvent.ToString()), ex));

            }

            return null;
        }
        #endregion

        #region DeleteEvent, Mark as Completed
        [RequiresAuthentication]
        public static bool UpdateEventStatus( int IdCalendarEvent, EventStatus EventStatus)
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
        [RequiresAuthentication]
        public static int CreateCalendarRecurringEvent(
                                    string Title,
                                    string Description,
                                    char IsPrivate,
                                    char IsAllDay,
                                    char IsRepeating,
                                    string RepeatType,
                                    string RepeatDays,
                                    string StartDate,
                                    string EndDate,
                                    string StartTime,
                                    string EndTime,
                                    int IdEventType = 10,
                                    int IdLead = 0)
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            int IdAppUser = currentUser.IdAppUser;

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@Title", Title),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@IsPrivate", IsPrivate),
                                                new SqlParameter("@IsAllDay", IsAllDay),
                                                new SqlParameter("@IsRepeating", IsRepeating),
                                                new SqlParameter("@RepeatType", RepeatType),
                                                new SqlParameter("@RepeatDays", RepeatDays),
                                                new SqlParameter("@StartDate", StartDate),
                                                new SqlParameter("@EndDate", EndDate),
                                                new SqlParameter("@StartTime", StartTime),
                                                new SqlParameter("@EndTime", EndTime),
                                                new SqlParameter("@IdEventType", IdEventType),
                                                new SqlParameter("@IdLead", IdLead)
                                            };
            try
            {
                string parametersValues = String.Join(",", parameters.Where(P => P.Value != null).Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
                ExceptionLogger.LogException(new CRMException(parametersValues));
                DataSet newRecurringEvent = DbHelperSQL.RunProcedure("usp_CRM_CreateCalendarRecurringEvent", parameters, "RecurringEvent");
                if (newRecurringEvent != null)
                {
                    DataRow row = newRecurringEvent.Tables[0].Rows[0];
                    return Convert.ToInt32(row["IdRecurringEvent"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CreateCalendarRecurringEvent {0} - {1}  {2}", Title, Convert.ToString(IdAccount), String.IsNullOrEmpty(IdAgent)? "Admin" : IdAgent, ex)));
            }
            return -1;
        }
        #endregion

        #region Update RecurringEvent
        [RequiresAuthentication]
        public static bool UpdateRecurringEvent(
                                        int IdRecurringEvent,
                                        string Title,
                                        string Description,
                                        char IsPrivate,
                                        char IsAllDay, 
                                        char IsRepeating,
                                        string RepeatType,
                                        string RepeatDays,
                                        char ForceUpdate, 
                                        string StartDate,
                                        string EndDate,
                                        string StartTime,
                                        string EndTime,
                                        int IdEventType = 10,
                                        string IdLead = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdRecurringEvent", IdRecurringEvent),
                                                new SqlParameter("@IdEventType", IdEventType),
                                                new SqlParameter("@Title", Title),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@IsPrivate", IsPrivate),
                                                new SqlParameter("@IsRepeating", IsRepeating),
                                                new SqlParameter("@RepeatType", RepeatType),
                                                new SqlParameter("@RepeatDays", RepeatDays),
                                                new SqlParameter("@ForceUpdate", ForceUpdate),
                                                new SqlParameter("@StartDate", StartDate),
                                                new SqlParameter("@EndDate", EndDate),
                                                new SqlParameter("@StartTime", StartTime),
                                                new SqlParameter("@EndTime", EndTime),
                                                new SqlParameter("@IsAllDay ", IsAllDay),
                                                new SqlParameter("@IdLead", IdLead ),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken)                                               
                                            };

            string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}',", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarRecurringEvent", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CreateCalendarEvent", ex));
            }
            return false;

        }
        #endregion

        #region Delete RecurringEvent
        [RequiresAuthentication]
        public static bool DeleteRecurringEvent(int IdRecurringEvent,char ForceUpdate)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdRecurringEvent", IdRecurringEvent),
                                                new SqlParameter("@ForceUpdate", ForceUpdate),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken)                                               
                                            };

            string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}',", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteCalendarRecurringEvent", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteRecurringEvent - {0}", AuthenticationToken), ex));
            }
            return false;

        }
        #endregion


        #region Get RSVPEvents
        [RequiresAuthentication]
        public static List<RsvpEvent> GetRsvpEvents ()
          {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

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
        [RequiresAuthentication]
        public static int AddRsvpEvent(string Name,
                                      string Description,
                                      string StartDate,
                                      string EndDate,
                                      char IsAllDay,
                                      int ParticipantLimit = 0){

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                    new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                    new SqlParameter("@IdAccount", IdAccount ),
                                                    new SqlParameter("@Name", Name),
                                                    new SqlParameter("@Description", Description),
                                                    new SqlParameter("@StartDate", StartDate),
                                                    new SqlParameter("@EndDate", EndDate),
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
                    ExceptionLogger.LogException(new CRMException(String.Format("CRM Adding RSVP Events for {0} Error ",IdAccount.ToString()), ex));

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
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdRsvpEvent", IdRsvpEvent),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@StartDate", StartDate),
                                                new SqlParameter("@EndDate", EndDate),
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
        [RequiresAuthentication]
        public static bool AcknowledgeRsvpEvent(int IdRsvpEvent)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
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
        [RequiresAuthentication]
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
                if (eventResult != null && eventResult.Tables.Count > 0 && eventResult.Tables[0].Rows.Count > 0 )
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Microsoft.Exchange.WebServices.Data;


namespace Gabriels.CRM.ExchangeWebServicesSync
{

    public class CalendarEvent
    {
        #region Fields and Properties

        public int IdCalendarEvent { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string IdAgent { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsAllDay { get; set; }
        public bool IsPrivate { get; set; }
        public bool AllowUpdate { get; set; }
        public int IdEventType { get; set; }
        public int IdEventStatus { get; set; }
        public string ExternalSyncId { get; set; }
        public DateTime DateModified { get; set; }

        #endregion

        #region Constructor


        public CalendarEvent()
        {
        }

        public CalendarEvent(DataRow Record)
        {
            IdCalendarEvent = Convert.ToInt32(Record["IdCalendarEvent"]);
            IdEventType = Convert.ToInt32(Record["IdEventType"]);
            Title = Convert.ToString(Record["Title"]);
            Description = Convert.ToString(Record["Description"]);
            IdAgent = (Record["IdAgent"] is DBNull) ? null : Convert.ToString(Record["IdAgent"]);
            StartDate = Convert.ToDateTime(Record["StartDate"]);
            EndDate = Convert.ToDateTime(Record["EndDate"]);
            IsPrivate = Convert.ToChar(Record["IsPrivate"]) == 'Y';
            DateCreated = Convert.ToDateTime(Record["DateCreated"]);
            IsAllDay = Convert.ToChar(Record["IsAllDay"]) == 'Y';
            IdEventStatus = Convert.ToInt32(Record["IdEventStatus"]);
            //AllowUpdate = (Convert.ToString(Record["AllowUpdate"]) == "Y");
            ExternalSyncId = Convert.ToString(Record["ExternalSyncId"]);
            DateModified = Convert.ToDateTime(Record["DateModified"]);
        }

        
        #endregion
    }

    

    static class CalendarEventController
    {

        #region Update Calendar Event
        public static bool UpdateCalendarExternalSyncId(int IdCalendarEvent, string ExternalSyncId, string AuthenticationToken)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCalendarEvent", IdCalendarEvent),
                                                new SqlParameter("@ExternalSyncId", ExternalSyncId),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType),                                              
                                            };
            string parametersValues = String.Join(",", parameters.Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());

            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarExternalSyncId", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("UpdateCalendarExternalSyncId [{0}]", parametersValues), ex));
            }
            return false;
        }
        public static bool UpdateEvent(int IdAppUser, string AuthenticationToken,
                                        int IdCalendarEvent,
                                        DateTime DateModified,
                                        string ExternalSyncId = null,
                                        string Title = null,
                                        string Description = null,
                                        char? IsPrivate = null,
                                        DateTime? StartDate = null,
                                        DateTime? EndDate = null,
                                        char? IsAllDay = null,
                                        int? IdEventStatus = null
                                        )
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCalendarEvent", IdCalendarEvent),
                                                new SqlParameter("@ExternalSyncId", ExternalSyncId),
                                                new SqlParameter("@IdEventStatus", IdEventStatus),
                                                new SqlParameter("@Title", Title),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@IsPrivate", IsPrivate),
                                                new SqlParameter("@StartDate", StartDate),
                                                new SqlParameter("@EndDate", EndDate),
                                                new SqlParameter("@IsAllDay", IsAllDay),
                                                new SqlParameter("@DateModified", DateModified),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", (int)SyncProviderType.ExchangeOffice365)
											};

            string parametersValues = String.Join(",", parameters.Select(P => String.Format(" {0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
            
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateCalendarEvent", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("UpdateCalendarEvent [{0}]", parametersValues), ex));
            }
            return false;

        }
        #endregion
        
        #region Add Calendar Event
        public static void AddEvents(List<Appointment> NewExchangeAppointment, AppUser User )
        {
            foreach(Appointment apt in NewExchangeAppointment)
            {
                AddEvent(User.IdAppUser, User.IdAccountGroup, User.IdAccount, apt.Subject, apt.Body.Text, apt.Sensitivity == Sensitivity.Normal ? 'N' : 'Y', apt.Start, apt.End, apt.IsAllDayEvent ? 'Y' : 'N', User.IdAgent, apt.Id.UniqueId, apt.LastModifiedTime);
            }
        }
        public static int AddEvent(int IdAppUser, int IdAccountGroup,
                                    int IdAccount,
                                    string Title,
                                    string Description,
                                    char IsPrivate,
                                    DateTime StartDate,
                                    DateTime EndDate,
                                    char IsAllDay,
                                    string IdAgent,
                                    string ExternalSyncId, 
                                    DateTime DateModified
            )
        {

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser ),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                new SqlParameter("@IdAccount", IdAccount ),
                                                new SqlParameter("@IdAgent", IdAgent  ),
                                                new SqlParameter("@IdEventType", 10),
                                                new SqlParameter("@Title", Title),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@IsPrivate", IsPrivate),
                                                new SqlParameter("@StartDate", StartDate),
                                                new SqlParameter("@EndDate", EndDate),
                                                new SqlParameter("@IsAllDay", IsAllDay),
                                                new SqlParameter("@ExternalSyncId", ExternalSyncId ),
                                                new SqlParameter("@DateModified", DateModified ),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType )

											};
            try
            {
                DataSet newEvent = DbHelperSQL.RunProcedure("usp_CRM_CreateCalendarEvent", parameters, "Event");
                if (newEvent != null && newEvent.Tables != null && newEvent.Tables.Count > 0 && newEvent.Tables[0].Rows != null && newEvent.Tables[0].Rows.Count > 0)
                {
                    DataRow row = newEvent.Tables[0].Rows[0];
                    return Convert.ToInt32(row["IdCalendarEvent"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("CRM Adding Calendar Event for {0} [{1}] Error ", (IdAgent ?? IdAccount.ToString()), ExternalSyncId), ex));

            }
            return -1;
        }

        #endregion

        #region GetEvents
        public static List<CalendarEvent> GetEvents(string AuthenticationToken)
        {
            List<CalendarEvent> events = new List<CalendarEvent>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
												new SqlParameter("@AuthenticationToken", AuthenticationToken),
												new SqlParameter("@SyncProviderType", Base.SyncProviderType)
											};
            try
            {
                DataSet eventResult = DbHelperSQL.RunProcedure("usp_Utility_ProcessExchangeCalendarEvent", parameters, "Events");
                if (eventResult != null && eventResult.Tables != null && eventResult.Tables.Count > 0 && eventResult.Tables[0].Rows != null && eventResult.Tables[0].Rows.Count > 0)
                {
                    events.AddRange(from DataRow record in eventResult.Tables[0].Rows select new CalendarEvent(record));
                    return events;
                }
				return new List<CalendarEvent>();

			}
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new EWSException(String.Format("CRM Retrieving Calendar Events for {0} Error ", AuthenticationToken ), ex));
               
            }
            return null;
            
        }
        #endregion

        #region DeleteEvents
        public static void DeleteEvents(IEnumerable<CalendarEvent> ToBeDeletedInCrm,  AppUser AppUser)
        {
			Parallel.ForEach(ToBeDeletedInCrm, crmEvent =>
			{
				UpdateEvent(AppUser.IdAppUser, AppUser.AuthenticationToken, crmEvent.IdCalendarEvent, crmEvent.DateModified, IdEventStatus: -10);
			});
        }
        #endregion
    }
}

using Gabriels.CRM.BusinessLayer.Calendar;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for CalendarHandler
    /// </summary>
    public class CalendarHandler : AjaxHandler, IReadOnlySessionState
    {
        private const string AcknowledgeRsvpEvent = "AcknowledgeRsvpEvent";
        internal const string CreateRsvpEvent = "CreateRsvpEvent";
        private const string DeleteRsvpEvent = "DeleteRsvpEvent";
        private const string GetRsvpEventRecipientsById = "GetRsvpEventRecipientsById";
        internal const string UpdateRsvpEvent = "UpdateRsvpEvent";
        internal const string ViewAllRsvpEvents = "ViewAllRsvpEvents";
        private const string ViewRsvpEventDetail = "ViewRsvpEventDetail";

        internal const string AddEvent = "AddEvent";
        private const string DeleteEvent = "DeleteEvent";
        private const string MarkAsCompleted = "MarkAsCompleted";
        private const string UpdateEvent = "UpdateEvent";
        internal const string ViewAll = "ViewAll";
        internal const string ViewAllEvents = "ViewAllEvents";
        internal const string ViewScheduled = "ViewScheduled";
        
        internal const string AddRecurringEvent = "AddRecurringEvent";
        private const string UpdateRecurringEvent = "UpdateRecurringEvent";
        private const string DeleteRecurringEvent = "DeleteRecurringEvent";
        private const string GetRecurringEventById = "GetRecurringEventById";

        public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public ICalendarBL CalendarBL { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            var status = false;

            switch (action)
            {
                case AcknowledgeRsvpEvent:
                {
                    var acknowledged = CalendarController.AcknowledgeRsvpEvent(ActionParameters.GetInt("IdRsvpEvent"));
                    return new ProcessActionResult
                    {
                        Status = acknowledged
                    };
                }

                case ViewRsvpEventDetail:
                {
                    var rsvpEvent = CalendarController.GetRsvpEventById(ActionParameters.GetInt("id"));
                    if (rsvpEvent != null)
                    {
                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new {rsvpEvent}
                        };
                    }

                    HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized to view event");
                    break;
                }

                case ViewAllRsvpEvents:
                {
                    var rsvpEvents = CalendarController.GetRsvpEvents();
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {rsvpEvents}
                    };
                }

                case GetRsvpEventRecipientsById:
                {
                    var recipients = CalendarController.GetRsvpEventRecipientsById(
                        ActionParameters.GetInt("IdRsvpEvent"));
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {participants = recipients}
                    };
                }

                case AddRecurringEvent:
                {
                    var idRecurringEvent = CalendarController.CreateCalendarRecurringEvent(
                        ActionParameters.GetString("title"),
                        ActionParameters.GetString("description"),
                        ActionParameters.Exists("isprivate")
                            ? (ActionParameters.GetString("isPrivate") == "Y" ? 'Y' : 'N')
                            : 'Y',
                        ActionParameters.Exists("isallday")
                            ? (ActionParameters.GetString("isallday") == "Y" ? 'Y' : 'N')
                            : 'N',
                        ActionParameters.Exists("isrepeating")
                            ? (ActionParameters.GetString("isrepeating") == "Y" ? 'Y' : 'N')
                            : 'N',
                        ActionParameters.GetString("repeattype"),
                        ActionParameters.GetString("repeatdays"),
                        ActionParameters.GetString("startdate"),
                        ActionParameters.GetString("enddate"),
                        ActionParameters.GetString("starttime"),
                        ActionParameters.GetString("endtime"),
                        !ActionParameters.Exists("ideventtype")
                            ? 10
                            : ActionParameters.GetInt("ideventtype"),
                        !ActionParameters.Exists("idlead")
                            ? -1
                            : ActionParameters.GetInt("idlead"),
                        ActionParameters.GetString("idlisting"));

                    if (idRecurringEvent > 0)
                    {
                        status = true;
                    }

                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? "New recurring event is added" : "Error recurring calendar event",
                        Data = new {IdRecurringEvent = idRecurringEvent}
                    };
                }

                case AddEvent:
                {
                    var idCalendarEvent = await CalendarBL.AddCalendarEventAsync(
                        ActionParameters.GetString("eventtitle"),
                        ActionParameters.GetString("description"),
                        ActionParameters.Exists("isprivate")
                            ? (ActionParameters.GetString("isPrivate") == "Y" ? 'Y' : 'N')
                            : 'Y',
                        ActionParameters.GetString("startdate"),
                        ActionParameters.GetString("enddate"),
                        ActionParameters.Exists("isallday")
                            ? (ActionParameters.GetString("isallday") == "Y" ? 'Y' : 'N')
                            : 'N',
                        !ActionParameters.Exists("ideventtype")
                            ? 10
                            : ActionParameters.GetInt("ideventtype"),
                        !ActionParameters.Exists("idlead")
                            ? 0
                            : ActionParameters.GetInt("idlead"),
                        ActionParameters.GetString("idlisting"));

                    if (idCalendarEvent > 0)
                    {
                        status = true;
                    }

                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? "New calendar event is added" : "Error creating calendar event",
                        Data = new {IdCalendarEvent = idCalendarEvent}
                    };
                }

                case UpdateRecurringEvent:
                {
                    status = CalendarController.UpdateRecurringEvent(
                        ActionParameters.GetInt("idrecurringevent"),
                        ActionParameters.GetString("title"),
                        ActionParameters.GetString("description"),
                        ActionParameters.Exists("isprivate")
                            ? (ActionParameters.GetString("isPrivate") == "Y" ? 'Y' : 'N')
                            : 'Y',
                        ActionParameters.Exists("isallday")
                            ? (ActionParameters.GetString("isallday") == "Y" ? 'Y' : 'N')
                            : 'N',
                        ActionParameters.Exists("isrepeating")
                            ? (ActionParameters.GetString("isrepeating") == "Y" ? 'Y' : 'N')
                            : 'N',
                        ActionParameters.GetString("repeattype"),
                        ActionParameters.GetString("repeatdays"),
                        ActionParameters.Exists("forceupdate")
                            ? (ActionParameters.GetString("forceupdate") == "Y" ? 'Y' : 'N')
                            : 'N',
                        ActionParameters.GetString("startdate"),
                        ActionParameters.GetString("enddate"),
                        ActionParameters.GetString("starttime"),
                        ActionParameters.GetString("endtime"),
                        !ActionParameters.Exists("ideventtype")
                            ? 10
                            : ActionParameters.GetInt("ideventtype"),
                        ActionParameters.GetString("idlead"));

                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "Success updating calendar event"
                            : "Error updating calendar event"
                    };
                }

                case DeleteEvent:
                {
                    status = await CalendarBL.DeleteEventAsync(ActionParameters.GetInt("idevent"), ActionParameters.GetString("idListing"));
                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "Success deleting calendar event"
                            : "Error deleting calendar event"
                    };
                }

                case DeleteRecurringEvent:
                {
                    status = CalendarController.DeleteRecurringEvent(
                        ActionParameters.GetInt("idrecurringevent"),
                        ActionParameters.Exists("forceupdate")
                            ? (ActionParameters.GetString("forceupdate") == "Y" ? 'Y' : 'N')
                            : 'N');
                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "Success deleting recurring event"
                            : "Error deleting recurring event"
                    };
                }

                case MarkAsCompleted:
                {
                    status = await CalendarBL.MarkAsCompletedAsync(ActionParameters.GetInt("idevent"),
                       ActionParameters.GetString("idListing"));
                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "Success completing calendar event"
                            : "Error completing calendar event"
                    };
                }

                case UpdateEvent:
                {
						var updateEventResult = await CalendarBL.UpdateCalendarEventAsync(
                        ActionParameters.GetInt("idevent"),
                        ActionParameters.GetString("title"),
                        ActionParameters.GetString("description"),
                        ActionParameters.Exists("isprivate")
                            ? (ActionParameters.GetString("isPrivate") == "Y" ? "Y" : "N")
                            : null,
                        ActionParameters.GetString("startdate"),
                        ActionParameters.GetString("enddate"),
                        ActionParameters.Exists("isallday")
                            ? (ActionParameters.GetString("isallday") == "Y" ? "Y" : "N")
                            : null,
						ActionParameters.Exists("ideventtype")
							? ActionParameters.GetIntOrNull("ideventtype")
							: null,
						ActionParameters.Exists("idlead")
						? ActionParameters.GetIntOrNull("idlead")
						: null,
						ActionParameters.GetString("idListing"));

                    return new ProcessActionResult
                    {
                        Status = updateEventResult,
                        Message = updateEventResult
                            ? "Success updating calendar event"
                            : "Error updating calendar event"
                    };
                }

                case UpdateRsvpEvent:
                {
                    var updateStatus = CalendarController.UpdateRsvpEvent(
                        ActionParameters.GetInt("idRsvpEvent"),
                        ActionParameters.GetString("name"),
                        ActionParameters.GetString("description"),
                        ActionParameters.GetString("startdate"),
                        ActionParameters.GetString("enddate"),
                        (ActionParameters.Exists("isallday")
                            ? (ActionParameters.GetString("isallday") == "Y" ? "Y" : "N")
                            : null),
                        ActionParameters.GetInt("ParticipantLimit"),
                        ActionParameters.GetString("Active"));

                    return new ProcessActionResult
                    {
                        Status = updateStatus,
                        Message = updateStatus
                            ? "Success updating calendar event"
                            : "Error updating calendar event"
                    };
                }

                case CreateRsvpEvent:
                {
                    var idRsvpEvent = CalendarController.AddRsvpEvent(
                        ActionParameters.GetString("Name"),
                        ActionParameters.GetString("Description"),
                        ActionParameters.GetString("startdate"),
                        ActionParameters.GetString("enddate"),
                        ActionParameters.Exists("isallday")
                            ? (ActionParameters.GetString("isallday") == "Y" ? 'Y' : 'N')
                            : 'N',
                        !ActionParameters.Exists("ParticipantLimit")
                            ? 0
                            : ActionParameters.GetInt("ParticipantLimit"));

                    return new ProcessActionResult
                    {
                        Status = (idRsvpEvent > 0),
                        Message = (idRsvpEvent > 0) ? "New RSVP Event is added" : "Error creating RSVP Event",
                        Data = new {idRsvpEvent}
                    };
                }

                case DeleteRsvpEvent:
                {
                    var stat = CalendarController.DeleteRsvpEvent(ActionParameters.GetInt("IdRsvpEvent"));
                    return new ProcessActionResult
                    {
                        Status = stat
                    };
                }

                case ViewAllEvents:
                    var myAODAvailEvents = new List<AODAssistantAvailability>();
                {
                    var myEvents = await CalendarBL.GetCalendarEventsAsync(); 
                    var listingShowings = new List<Showing>();

                    if (ActionParameters.GetBool("IncludeListingShowing"))
                    {
                        listingShowings = ListingController.GetAllShowings();
                    }

                    if (ActionParameters.GetBool("IncludeAODAssistantEvents") &&
                        FeatureConfiguration.IsFeatureEnabled("enableAssistanceOnDemandManager"))
                    {
                        myAODAvailEvents = ProjectTaskController.AODAssistantAvailabilityCalendar();
                    }

                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new
                        {
                            calendarEvents = myEvents.ToArray(),
                            showings = listingShowings.ToArray(),
                            aodevents = myAODAvailEvents.ToArray()
                        }
                    };
                }

                case ViewAll:
                case ViewScheduled:
                {
                    var myEvents = await CalendarBL.GetCalendarEventsAsync();
						//TODO: check if this is possible

						if (action == ViewScheduled)
                    {
                        myEvents = myEvents.Where(e => e.IdEventStatus == (int) EventStatus.Scheduled).ToList();
                    }

                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {calendarEvents = myEvents.ToArray()}
                    };
                }

                case GetRecurringEventById:
                {
                    var idRecurringEvent = ActionParameters.GetInt("IdRecurringEvent");
                    if (idRecurringEvent > 0)
                    {

                        var recurringEvent = await CalendarBL.GetRecurringEventByIdAsync(idRecurringEvent);
                        return new ProcessActionResult
                        {
                            Status = (recurringEvent != null),
                            Data = new {recurringEvent}
                        };
                    }

                    HandleError((int) HttpStatusCode.InternalServerError,
                        "Invalid parameters for action - IdRecurringEvent is required!");
                    break;
                }

                default:
                {
                    throw new Exception($"Action implementation is missing for {action}.");
                }
            }

            if (!HttpContext.Current.Response.IsClientConnected)
            {
                return new ProcessActionResult
                {
                    Status = false,
                    Message = "Error Processing Calendar - Client is not connected."
                };
            }

            return new ProcessActionResult
            {
                Status = false,
                Message = "Error Processing Calendar."
            };
        }
    }
}
using System;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
using System.Net;
using System.Linq;
using LeadManagement.Utilities;
using Gabriels.CRM.Common.Authorization;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for CalendarHandler
    /// </summary>
    public class CalendarHandler : AjaxHandler
    {
        private const string AcknowledgeRsvpEventAction = "AcknowledgeRsvpEvent";
        private const string ViewRsvpEventDetailAction = "ViewRsvpEventDetail";
        private const string ViewAllRsvpEventsAction = "ViewAllRsvpEvents";
        private const string GetRsvpEventRecipientsByIdAction = "GetRsvpEventRecipientsById";
        private const string AddRecurringEventAction = "AddRecurringEvent";
        private const string AddEventAction = "AddEvent";
        private const string UpdateRecurringEventAction = "UpdateRecurringEvent";
        private const string DeleteEventAction = "DeleteEvent";
        private const string DeleteRecurringEventAction = "DeleteRecurringEvent";
        private const string MarkAsCompletedAction = "MarkAsCompleted";
        private const string UpdateEventAction = "UpdateEvent";
        private const string UpdateRsvpEventAction = "UpdateRsvpEvent";
        private const string CreateRsvpEventAction = "CreateRsvpEvent";
        private const string DeleteRsvpEventAction = "DeleteRsvpEvent";
        private const string ViewAllEventsAction = "ViewAllEvents";
        private const string ViewAllAction = "ViewAll";
        private const string ViewScheduledAction = "ViewScheduled";
        private const string GetRecurringEventByIdAction = "GetRecurringEventById";

        public IApplicationUserProvider ApplicationUserProvider { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            var status = false;

            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            // await Task.Delay((int)TimeSpan.FromSeconds(3).TotalMilliseconds);

            switch (action)
            {
                case AcknowledgeRsvpEventAction:
                    {
                        var acknowledged = CalendarController.AcknowledgeRsvpEvent(ActionParameters.GetInt("IdRsvpEvent"));
                        return new ProcessActionResult
                        {
                            Status = acknowledged
                        };
                    }

                case ViewRsvpEventDetailAction:
                    {
                        var rsvpEvent = CalendarController.GetRsvpEventById(ActionParameters.GetInt("id"));
                        if (rsvpEvent != null)
                        {
                            return new ProcessActionResult
                            {
                                Status = true,
                                Data = new { rsvpEvent }
                            };
                        }

                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized to view event");
                        break;
                    }

                case ViewAllRsvpEventsAction:
                    {
                        var rsvpEvents = CalendarController.GetRsvpEvents();
                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new { rsvpEvents }
                        };
                    }

                case GetRsvpEventRecipientsByIdAction:
                    {
                        var recipients = CalendarController.GetRsvpEventRecipientsById(
                            ActionParameters.GetInt("IdRsvpEvent"));
                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new { participants = recipients }
                        };
                    }

                case AddRecurringEventAction:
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
                            Data = new { IdRecurringEvent = idRecurringEvent }
                        };
                    }

                case AddEventAction:
                    {
                        var idCalendarEvent = CalendarController.AddEvent(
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
                            Data = new { IdCalendarEvent = idCalendarEvent }
                        };
                    }

                case UpdateRecurringEventAction:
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

                case DeleteEventAction:
                    {
                        status = CalendarController.UpdateEventStatus(ActionParameters.GetInt("idevent"),
                            EventStatus.Deleted);
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = status
                                ? "Success deleting calendar event"
                                : "Error deleting calendar event"
                        };
                    }

                case DeleteRecurringEventAction:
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

                case MarkAsCompletedAction:
                    {
                        status = CalendarController.UpdateEventStatus(ActionParameters.GetInt("idevent"),
                            EventStatus.Completed);
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = status
                                ? "Success completing calendar event"
                                : "Error completing calendar event"
                        };
                    }

                case UpdateEventAction:
                    {
                        var updateEventResult = CalendarController.UpdateEvent(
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
                            ActionParameters.GetString("ideventtype"),
                            ActionParameters.GetString("idlead"));

                        return new ProcessActionResult
                        {
                            Status = updateEventResult,
                            Message = updateEventResult
                                ? "Success updating calendar event"
                                : "Error updating calendar event"
                        };
                    }

                case UpdateRsvpEventAction:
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

                case CreateRsvpEventAction:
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
                            Data = new { idRsvpEvent }
                        };
                    }

                case DeleteRsvpEventAction:
                    {
                        var stat = CalendarController.DeleteRsvpEvent(ActionParameters.GetInt("IdRsvpEvent"));
                        return new ProcessActionResult
                        {
                            Status = stat
                        };
                    }

                case ViewAllEventsAction:
                    var myAODAvailEvents = new List<AODAssistantAvailability>();
                    {
                        var myEvents = CalendarController.GetCalendarEvents();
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

                case ViewAllAction:
                    {
                        var myEvents = CalendarController.GetCalendarEvents();
                        //TODO: check if this is possible

                        if (action == ViewScheduledAction)
                        {
                            myEvents = myEvents.Where(e => e.IdEventStatus == (int)EventStatus.Scheduled).ToList();
                        }

                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new { calendarEvents = myEvents.ToArray() }
                        };
                    }

                case GetRecurringEventByIdAction:
                    {
                        var idRecurringEvent = ActionParameters.GetInt("IdRecurringEvent");
                        if (idRecurringEvent > 0)
                        {

                            var recurringEvent = CalendarController.GetRecurringEventById(idRecurringEvent);
                            return new ProcessActionResult
                            {
                                Status = (recurringEvent != null),
                                Data = new { recurringEvent }
                            };
                        }

                        HandleError((int)HttpStatusCode.InternalServerError,
                            "Invalid parameters for action - IdRecurringEvent is required!");
                        break;
                    }

                default:
                    throw new Exception($"Action implementation is missing for {action}.");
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

        protected void HandleError(int statusCode, string message)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearContent();
            HttpContext.Current.Response.ClearHeaders();

            HttpContext.Current.Response.StatusCode = statusCode;

            var actionResult = new ProcessActionResult
            {
                Status = false,
                Message = message,
            };

            HttpContext.Current.Response.ContentType = "application/json";
            HttpContext.Current.Response.Write(LeadManagementHelper.Serialize(actionResult));
            HttpContext.Current.Response.End();
        }
    }
}
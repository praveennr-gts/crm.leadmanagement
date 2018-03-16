using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;
using System.Linq;
using LeadManagement.Utilities;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
    public class Calendar : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
	        var currentUser = AuthenticationManager.CurrentUser;

			String returnValue = "";
            ProcessActionResult actionResult;
            bool status = false;
            switch (Action)
            {
                #region AcknowledgeRsvpEvent
                case PageAction.AcknowledgeRsvpEvent:
                    bool acknowledged = CalendarController.AcknowledgeRsvpEvent(ActionParameters.GetInt("IdRsvpEvent"));


                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = acknowledged });
                        break; 
                #endregion
                #region ViewRsvpEventDetail
                case PageAction.ViewRsvpEventDetail:
                        RsvpEvent rsvpEvent = CalendarController.GetRsvpEventById(ActionParameters.GetInt("id"));
                        if(rsvpEvent==null)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized to view event");
                           
                        }else
                        {
                            actionResult = new ProcessActionResult { Status = true, Data = new { rsvpEvent = rsvpEvent } };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                    break;
                #endregion
                #region ViewAllRsvpEvents
                case PageAction.ViewAllRsvpEvents:
                    {
                        List<RsvpEvent> rsvpEvents = CalendarController.GetRsvpEvents();
                        actionResult = new ProcessActionResult { Status = true, Data = new { rsvpEvents = rsvpEvents } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetRsvpEventRecipientsById
                case PageAction.GetRsvpEventRecipientsById:
                    {
                        List<string> recipients = CalendarController.GetRsvpEventRecipientsById(ActionParameters.GetInt("IdRsvpEvent"));
                        actionResult = new ProcessActionResult { Status = true, Data = new { participants = recipients } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Case Add RecurringEvent

                case PageAction.AddRecurringEvent:
                    {
                        var idRecurringEvent = CalendarController.CreateCalendarRecurringEvent(
                          
                            ActionParameters.GetString("title"),
                            ActionParameters.GetString("description"),
                            ActionParameters.Exists("isprivate")
                                ? (ActionParameters.GetString("isPrivate") == "Y"
                                    ? 'Y'
                                    : 'N')
                                : 'Y',
                            ActionParameters.Exists("isallday")
                                ? (ActionParameters.GetString("isallday") == "Y"
                                    ? 'Y'
                                    : 'N')
                                : 'N',
                            ActionParameters.Exists("isrepeating")
                                ? (ActionParameters.GetString("isrepeating") == "Y"
                                    ? 'Y'
                                    : 'N')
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
                                : ActionParameters.GetInt("idlead"));

                        if (idRecurringEvent > 0)
                        {
                            status = true;
                        }

                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "New recurring event is added" : "Error recurring calendar event",
                            Data = new { IdRecurringEvent = idRecurringEvent }
                        };

                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion

                #region Case Add Calendar Event

                case PageAction.AddEvent:
                    {
                        var idCalendarEvent = CalendarController.AddEvent(
                            ActionParameters.GetString("eventtitle"),
                            ActionParameters.GetString("description"),
                            ActionParameters.Exists("isprivate")
                                ? (ActionParameters.GetString("isPrivate") == "Y"
                                    ? 'Y'
                                    : 'N')
                                : 'Y',
                            ActionParameters.GetString("startdate"),
                            ActionParameters.GetString("enddate"),
                            ActionParameters.Exists("isallday")
                                ? (ActionParameters.GetString("isallday") == "Y"
                                    ? 'Y'
                                    : 'N')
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

                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "New calendar event is added" : "Error creating calendar event",
                            Data = new { IdCalendarEvent = idCalendarEvent }
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                #region Case Update RecurringEvent

                case PageAction.UpdateRecurringEvent:
                    {
                        status = CalendarController.UpdateRecurringEvent(
                            ActionParameters.GetInt("idrecurringevent"),
                            ActionParameters.GetString("title"),
                            ActionParameters.GetString("description"),
                            ActionParameters.Exists("isprivate")
                                ? (ActionParameters.GetString("isPrivate") == "Y"
                                    ? 'Y'
                                    : 'N')
                                : 'Y',
                            ActionParameters.Exists("isallday")
                                ? (ActionParameters.GetString("isallday") == "Y"
                                    ? 'Y'
                                    : 'N')
                                : 'N',
                            ActionParameters.Exists("isrepeating")
                                ? (ActionParameters.GetString("isrepeating") == "Y"
                                    ? 'Y'
                                    : 'N')
                                : 'N',
                            ActionParameters.GetString("repeattype"),
                            ActionParameters.GetString("repeatdays"),
                            ActionParameters.Exists("forceupdate")
                                ? (ActionParameters.GetString("forceupdate") == "Y"
                                    ? 'Y'
                                    : 'N')
                                : 'N',
                            ActionParameters.GetString("startdate"),
                            ActionParameters.GetString("enddate"),
                            ActionParameters.GetString("starttime"),
                            ActionParameters.GetString("endtime"),
                            !ActionParameters.Exists("ideventtype")
                                ? 10
                                : ActionParameters.GetInt("ideventtype"),
                            ActionParameters.GetString("idlead"));

                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status ? "Success updating calendar event" : "Error updating calendar event"
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion


                #region Case Delete Calendar Event

                case PageAction.DeleteEvent:
                    {
                        status = CalendarController.UpdateEventStatus(ActionParameters.GetInt("idevent"), EventStatus.Deleted);
                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status ? "Success deleting calendar event" : "Error deleting calendar event"
                        };
                       

                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion

                #region Case Delete Recurring Event

                case PageAction.DeleteRecurringEvent:
                    {
                        status = CalendarController.DeleteRecurringEvent(
                            ActionParameters.GetInt("idrecurringevent"),
                            ActionParameters.Exists("forceupdate")
                                ? (ActionParameters.GetString("forceupdate") == "Y"
                                    ? 'Y'
                                    : 'N')
                                : 'N');
                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status ? "Success deleting recurring event" : "Error deleting recurring event"
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion


                #region Case MarkAsCompleted Calendar Event

                case PageAction.MarkAsCompleted:
                    {
                        status = CalendarController.UpdateEventStatus(ActionParameters.GetInt("idevent"),
                            EventStatus.Completed);
                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status
                                    ? "Success completing calendar event"
                                    : "Error completing calendar event"
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                case PageAction.UpdateEvent:
                    {
						var updateEventResult = CalendarController.UpdateEvent(
							ActionParameters.GetInt("idevent"),
							ActionParameters.GetString("title"),
							ActionParameters.GetString("description"),
							ActionParameters.Exists("isprivate")
								? (ActionParameters.GetString("isPrivate") == "Y"
									? "Y"
									: "N")
								: null,
							ActionParameters.GetString("startdate"),
							ActionParameters.GetString("enddate"),
							ActionParameters.Exists("isallday")
								? (ActionParameters.GetString("isallday") == "Y"
									? "Y"
									: "N")
								: null,
							ActionParameters.GetString("ideventtype"),
							ActionParameters.GetString("idlead"));

						actionResult = new ProcessActionResult
						{
							Status = updateEventResult,
							Message = updateEventResult ? "Success updating calendar event" : "Error updating calendar event"
						};

                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.UpdateRsvpEvent:
                    {
                        bool updateStatus = CalendarController.UpdateEvent(
                            ActionParameters.GetInt("idevent"),
                            ActionParameters.GetString("title"),
                            ActionParameters.GetString("description"),
                            ActionParameters.Exists("isprivate")
                                ? (ActionParameters.GetString("isPrivate") == "Y"
                                    ? "Y"
                                    : "N")
                                : null,
                            ActionParameters.GetString("startdate"),
                            ActionParameters.GetString("enddate"),
                            ActionParameters.Exists("isallday")
                                ? (ActionParameters.GetString("isallday") == "Y"
                                    ? "Y"
                                    : "N")
                                : null,
                            ActionParameters.GetString("ideventtype"),
                            ActionParameters.GetString("idlead"));

                        actionResult =  new ProcessActionResult
                        {
                            Status = updateStatus,
                            Message =
                                updateStatus ? "Success updating calendar event" : "Error updating calendar event"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.CreateRsvpEvent:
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


                        actionResult =  new ProcessActionResult
                        {
                            Status = (idRsvpEvent > 0),
                            Message = (idRsvpEvent > 0) ? "New RSVP Event is added" : "Error creating RSVP Event",
                            Data = new { idRsvpEvent = idRsvpEvent }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;                        
                    }
                case PageAction.DeleteRsvpEvent:
					var stat = CalendarController.DeleteRsvpEvent(ActionParameters.GetInt("IdRsvpEvent"));
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = stat});
                    break;
                case PageAction.ViewAllEvents:
                    {
                        List<CalendarEvent> myEvents = CalendarController.GetCalendarEvents();
                        List<Showing> listingShowings = new List<Showing>();
                        List<AODAssistantAvailability> myAODAvailEvents = new List<AODAssistantAvailability>();
                        
                        if (ActionParameters.GetBool("IncludeListingShowing"))
                        {
                            listingShowings = ListingController.GetAllShowings();
                           
                        }
                        if (ActionParameters.GetBool("IncludeAODAssistantEvents") && FeatureConfiguration.IsFeatureEnabled("enableAssistanceOnDemandManager"))
                        {
                            myAODAvailEvents = ProjectTaskController.AODAssistantAvailabilityCalendar();
                        }
                        
                        actionResult = new ProcessActionResult
                        { Status = true, Data = new { calendarEvents = myEvents.ToArray(),
                            showings = listingShowings.ToArray(),
                            aodevents = myAODAvailEvents.ToArray()
                        } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ViewAll:
                case PageAction.ViewScheduled:

                    {
                        List<CalendarEvent> myEvents = CalendarController.GetCalendarEvents();
                        if (Action == PageAction.ViewScheduled)
                        {
                            myEvents = myEvents.Where(E => E.IdEventStatus == (int) EventStatus.Scheduled).ToList();
                        }
                        actionResult = new ProcessActionResult
                                           {Status = true, Data = new {calendarEvents = myEvents.ToArray()}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ViewAllRecurringEvents:
                    {
                        List<RecurringEvent> myRecurringEvents = CalendarController.GetRecurringEvents();
                        actionResult = new ProcessActionResult { Status = true, Data = new { recurringEvents = myRecurringEvents.ToArray() } };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetRecurringEventById:
                    {
                        int idRecurringEvent = ActionParameters.GetInt("IdRecurringEvent");
                        if (idRecurringEvent > 0)
                        {

                            RecurringEvent recurringEvent = CalendarController.GetRecurringEventById(idRecurringEvent);
                            actionResult = new ProcessActionResult { Status = (recurringEvent != null), Data = new { recurringEvent = recurringEvent } };

                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        else
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters for action - IdRecurringEvent is required!");
                        }
                        break;
                    }

            }
            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
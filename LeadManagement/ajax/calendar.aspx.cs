using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;
using System.Linq;


namespace LeadManagement.Includes.ajax
{
    public class Calendar : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String returnValue = "";
            ProcessActionResult actionResult;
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

                case PageAction.AddEvent:
                case PageAction.AddRecurringEvent:
                case PageAction.UpdateEvent:
                case PageAction.UpdateRecurringEvent:
                case PageAction.DeleteEvent:
                case PageAction.DeleteRecurringEvent:
                case PageAction.MarkAsCompleted:
                               
                    {



                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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
                        if (ActionParameters.GetBool("IncludeAODAssistantEvents") && curLoginUser.Configuration.GetBool("enableAssistanceOnDemandManager"))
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
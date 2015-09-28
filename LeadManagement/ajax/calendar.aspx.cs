using System;
using System.Collections.Generic;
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
                case PageAction.ViewAll:
                case PageAction.ViewScheduled:
                    {
                        List<CalendarEvent> myEvents = curLoginUser.GetCalendarEvents();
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
                        List<RecurringEvent> myRecurringEvents = curLoginUser.GetRecurringEvents();
                        actionResult = new ProcessActionResult { Status = true, Data = new { recurringEvents = myRecurringEvents.ToArray() } };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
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
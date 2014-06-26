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
            
            switch (Action)
            {
                case PageAction.AddEvent:
                case PageAction.UpdateEvent:
                case PageAction.DeleteEvent:
                case PageAction.MarkAsCompleted:
                    {
                        ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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
                        returnValue = LeadManagementHelper.Serialize(myEvents.ToArray());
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
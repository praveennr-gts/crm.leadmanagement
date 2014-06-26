using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement;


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
                    {
                        List<CalendarEvent> myEvents = curLoginUser.GetCalendarEvents();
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
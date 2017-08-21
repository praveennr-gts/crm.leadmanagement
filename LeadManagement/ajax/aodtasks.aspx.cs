using System;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
using System.Linq;
namespace LeadManagement.Includes.ajax
{
    public class aodtasks : BaseAjaxPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            String returnValue = "";
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region GetAvailableAssistant
                case PageAction.GetAvailableAssistants:
                    {
                        string start = ActionParameters.GetString("starttime");
                        string end = ActionParameters.GetString("endtime");
                        //we can validate start and end and return error if not parsing into valid datetime

                       List<AODAssistant> assistants = curLoginUser.GetAvalableAssistants(start, end);

                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { availableAssistants = assistants }, Status = true });
                        break;
                    }
                #endregion

                #region GetAppUsers
                case PageAction.GetAODTaskUsers:
                    {
                        List<AppUserBase> users = curLoginUser.GetAODTaskUsers();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { users = users }, Status = true });
                        break;
                    }

                #endregion                

                #region AddAssistantAvailability               
                case PageAction.AddAssistantAvailability:

                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
            
                #region GetAODTaskStatus
                case PageAction.GetAODTaskStatus:
                    {
                        List<KeyValuePair<int, string>> aodTaskStatus = AODTaskController.GetAODTaskStatus();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { aodTaskStatus = aodTaskStatus }, Status = true });
                        break;
                    }
                #endregion            

                #region GetAODCalendar
                case PageAction.GetAODCalendar:
                    {
                        List<AODAssistantAvailabilityEvent> myAODAvailEvents  = curLoginUser.AODAssistantAvailabilityCalendar();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { aodevents = myAODAvailEvents.ToArray() }, Status = true });
                        break;
                    }
                    #endregion
                    
            }
            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
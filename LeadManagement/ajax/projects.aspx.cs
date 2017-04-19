using System;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
namespace LeadManagement.Includes.ajax
{
    public class projects : BaseAjaxPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            String returnValue = "";
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region ViewAll               
                case PageAction.ViewAll:
                    {
                        List<ProjectTask> projects = curLoginUser.GetProjectTasks();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { projects = projects }, Status = true });
                        break;

                    }
                case PageAction.AddProjectTask:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);                  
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
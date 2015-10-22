using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
    public class Widget : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String returnValue = "";
            bool result = false;
            ProcessActionResult actionResult;
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<KeyValuePair<int, string>> widgets = curLoginUser.GetCustomWidgets();
                        actionResult = new ProcessActionResult { Status = true, Data = new { widgets = widgets.ToArray(), ServiceUrl = LeadManagementHelper.FileServiceUrl } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.Detail:
                    {
                        if (ActionParameters.GetInt("IdCustomWidget") == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
                        }
                        CustomWidgetConfig widget = curLoginUser.GetCustomWidgetById(ActionParameters.GetInt("IdCustomWidget"));
                        actionResult = new ProcessActionResult { Status = (widget != null), Data = new { widget = widget} }; 
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                
                case PageAction.UpdateWidget:
                    {
                        if (ActionParameters.GetInt("IdCustomWidget") == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
                        }
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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
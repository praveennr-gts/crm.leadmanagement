using System;
using System.Collections.Generic;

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
                        List<CustomWidgetConfig> widgets = curLoginUser.GetCustomWidgetConfigurations();
                        actionResult = new ProcessActionResult { Status = true, Data = new { widgets = widgets.ToArray(), ServiceUrl = LeadManagementHelper.FileServiceUrl } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                
                case PageAction.UpdateWidget:
                    {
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
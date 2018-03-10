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
            bool status = false;
            ProcessActionResult actionResult;
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<CustomWidgetConfig> widgets = CustomWidgetController.GetCustomWidgetConfigurations();

                        actionResult = new ProcessActionResult { Status = true, Data = new { widgets = widgets==null?null: widgets.ToArray(), ServiceUrl = LeadManagementHelper.FileServiceUrl } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.Detail:
                    {
                        if (ActionParameters.GetInt("IdCustomWidgetTemplate") == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
                        }
                        CustomWidgetConfig widget = CustomWidgetController.GetCustomWidgetByIdWidgetTemplate(ActionParameters.GetInt("IdCustomWidgetTemplate"));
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
                        status = CustomWidgetController.UpdateCustomWidgetbyId(ActionParameters.GetInt("IdCustomWidget"), ActionParameters.GetString("WidgetConfiguration"));
                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "" : "Success updating widget configuration",
                            Data = null
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

            }

            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
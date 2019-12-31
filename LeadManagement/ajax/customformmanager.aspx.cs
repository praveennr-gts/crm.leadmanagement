using Gabriels.CRM.LeadManagement;
using System;

namespace LeadManagement.Includes.ajax
{
    public class CustomFormManager : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var returnValue = string.Empty;

            switch (Action)
            {
                case PageAction.ViewAll:
                {
                    var customForms = FormController.GetFormConfigurations();
                    var result = new ProcessActionResult
                    {
                        Status = true, Data = new {customForms = customForms}
                    };
                    returnValue = LeadManagementHelper.Serialize(result);
                    break;
                }

                case PageAction.PushCustomFormSubmission:
                {
                    var status = FormController.PushCustomFormSubmission(
                        ActionParameters.GetInt("IdCustomForm"),
                        ActionParameters.GetString("SubmissionData"));
                    var actionResult = new ProcessActionResult
                    {
                        Status = status,
                        Message = !status ? "Error Processing Custom Form " : string.Empty,
                        Data = null
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }
            }

            if (!Response.IsClientConnected)
            {
                return;
            }

            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
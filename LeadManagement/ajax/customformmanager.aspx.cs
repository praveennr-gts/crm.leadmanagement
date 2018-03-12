using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using CsvHelper;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class CustomFormManager : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String returnValue = "";
            ProcessActionResult actionResult;
            
            switch (Action)
            {
                #region ViewAll
                case PageAction.ViewAll:
                    {
                        List<FormConfig> customforms = FormController.GetFormConfigurations();
                        ProcessActionResult result = new ProcessActionResult { Status = true, Data = new { customForms = customforms } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion

                #region PushCustomFormSubmission

                case PageAction.PushCustomFormSubmission:
                    {
                        bool status = FormController.PushCustomFormSubmission(ActionParameters.GetInt("IdCustomForm"),
                            ActionParameters.GetString("SubmissionData"));
                       
                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message = !status?"Error Processing Custom Form " : "",
                            Data = null
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion

               
            }

            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();

            Response.Write(returnValue);

            }
        }

        
}

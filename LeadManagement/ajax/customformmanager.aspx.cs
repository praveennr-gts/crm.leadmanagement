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

            ProcessActionResult result;
            switch (Action)
            {
                #region ViewAll
                case PageAction.ViewAll:
                    {
                        List<FormConfig> customforms = curLoginUser.GetFormConfigurations();
                        result = new ProcessActionResult { Status = true, Data = new { customForms = customforms } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region Detail
                case PageAction.Detail:
                    {
                        //FormConfig formData = curLoginUser.GetFormConfiguration(ActionParameters.GetInt("IdRequestType"));
                        //result = new ProcessActionResult { Status = true, Data = new { formConfig = formData } };
                        //returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion

                #region SubmitForm
                case PageAction.SubmitForm:

                    {
                        ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                    #endregion           }

                    if (!Response.IsClientConnected) return;
                    returnValue = returnValue.Trim();

                    Response.Write(returnValue);

            }
        }

        
    }
}
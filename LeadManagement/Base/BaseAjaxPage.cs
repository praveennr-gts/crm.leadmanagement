using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadManagement
{
    public class BaseAjaxPage : BasePage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (curLoginUser == null)
            {
                //set error 503
                ExceptionLogger.LogException(new CRMException("BaseAjaxPage init user is null"));
                HandleError((int) HttpStatusCode.ServiceUnavailable, "Unauthorized");

            }
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ProcessActionResult data = new ProcessActionResult();
            if(Action==PageAction.ValidateSignature)
            {
                string signature = ActionParameters.GetString("signature");
                data.Status = false;
                try
                {
                    bool isValid = LeadManagementHelper.ValidateSignature(signature, curLoginUser.IdAccount, curLoginUser.IdAccountGroup, curLoginUser.UserType==UserType.Agent?curLoginUser.IdUser:null);
                    data.Status = isValid;

                }catch(Exception ex)
                {
                   ExceptionLogger.LogException(new CRMException("ValidateSignature", ex));
                }

                if (!Response.IsClientConnected) return;
                
                String returnValue = LeadManagementHelper.Serialize(data);
                returnValue = returnValue.Trim();
                Response.Write(returnValue);

            }
        }
       
    }
}
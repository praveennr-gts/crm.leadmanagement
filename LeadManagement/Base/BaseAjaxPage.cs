using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Includes.ajax;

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
       
    }
}
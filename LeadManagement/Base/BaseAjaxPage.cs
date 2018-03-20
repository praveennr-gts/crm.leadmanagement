using System;
using System.Net;
using LeadManagement.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public class BaseAjaxPage : BasePage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (AuthenticationManager.CurrentUser == null)
            {
				//set error 503
				HandleError((int) HttpStatusCode.ServiceUnavailable, "Unauthorized");
            }
        }
    }
}
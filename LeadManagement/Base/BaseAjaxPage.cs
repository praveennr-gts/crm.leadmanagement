using System;
using System.Net;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.LeadManagement
{
    public class BaseAjaxPage : BasePage
    {
		public IAuthorizationManager AuthorizationManager { get; set; }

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
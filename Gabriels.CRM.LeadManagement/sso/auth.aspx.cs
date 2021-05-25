using Gabriels.CRM.LeadManagement;
using System;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.SSOUrlProvider;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.BusinessLayer.SSOUrlProvider;

namespace LeadManagement
{
    public class SSOAuth : BasePage
    {
        protected string SSOType;
        protected string SSOTypeDisplay;
        protected string Url;
        protected SSOCredentials LoginSSO = new SSOCredentials();
        protected string Version = string.Empty;
        public IAccountBL AccountBL { get; set; }
        public ISSOUrlProviderBL SSOUrlProviderBL { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
			var currentUser = AuthenticationManager.CurrentUser;

			Url = (Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host +
			      "/ajax/UserHandler.ashx";
			if (currentUser == null)
			{
				Response.Redirect("home");
				Response.End();
				return;
			}

			SSOType = Request.QueryString["type"];

			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
            {
	            try
	            {
		            
		            switch (SSOType)
		            {
			            case "toolkitcma":
			            {
				            LoginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.ToolkitCMA);
				            SSOTypeDisplay = "Toolkit CMA";
				            break;
			            }
			            case "xpressdocs":
			            {
				            LoginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.XpressDocs);
				            SSOTypeDisplay = "Xpressdocs";
				            break;
			            }
			            case "listhub":
			            {
				            SSOTypeDisplay = "ListHub";
				            LoginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.ListHub);
				            var listHubUrl = SSOUrlProviderBL.GetListHubRedirectUrl(LoginSSO);
				            if (!string.IsNullOrEmpty(listHubUrl))
				            {
					            Response.Redirect(listHubUrl);
					            Response.End();
					            return;
				            }

				            LoginSSO.IsValid = false;
				            break;
				            //
			            }
			            case "olr":
			            {
				            SSOTypeDisplay = "OLR";
				            LoginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.OLR);
				            string token = JsonWebToken.GenerateToken(LoginSSO.OLRAgentId);
								var olrUrl = SSOUrlProviderBL.GetOlrRedirectUrl(LoginSSO, token);
				            if (!string.IsNullOrEmpty(olrUrl))
				            {
					            Response.Redirect(olrUrl);
					            Response.End();
					            return;
				            }

				            LoginSSO.IsValid = false;
				            break;
				            //
			            }
			            case "cloudcma":
			            {
				            SSOTypeDisplay = "CloudCMA";
				            LoginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.CloudCMA);
				            var cloudCmaRedirectUrl = SSOUrlProviderBL.GetCloudCmaRedirectUrl(LoginSSO);
				            if (!string.IsNullOrEmpty(cloudCmaRedirectUrl))
				            {
					            Response.Redirect(cloudCmaRedirectUrl);
					            Response.End();
					            return;
				            }

				            LoginSSO.IsValid = false;
				            break;
				            //
			            }
		            }
	            }
	            catch (Exception)
	            {

	            }
            }));
        }
    }
}
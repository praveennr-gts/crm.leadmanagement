using Gabriels.CRM.LeadManagement;
using System;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.BusinessLayer.Users;
using SsoCredentials = Gabriels.CRM.BusinessLayer.Entities.Users.SsoCredentials;

namespace LeadManagement
{
    public class SSOAuth : BasePage
    {
        protected string SSOType;
        protected string SSOTypeDisplay;
        protected string Url;
        protected SsoCredentials LoginSSO = new SsoCredentials();
        protected string Version = string.Empty;
        public IUserBL UserBL { get; set; }


        protected void Page_Load(object sender, EventArgs e)
        {
            

            RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
            {
	            try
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
		            switch (SSOType)
		            {
			            case "toolkitcma":
			            {
				            LoginSSO = await UserBL.GetSsoLoginCredentialsAsync(SsoProvider.ToolkitCMA);
				            SSOTypeDisplay = "Toolkit CMA";
				            break;
			            }
			            case "xpressdocs":
			            {
				            LoginSSO = await UserBL.GetSsoLoginCredentialsAsync(SsoProvider.XpressDocs);
				            SSOTypeDisplay = "Xpressdocs";
				            break;
			            }
			            case "listhub":
			            {
				            SSOTypeDisplay = "ListHub";
				            LoginSSO = await UserBL.GetSsoLoginCredentialsAsync(SsoProvider.ListHub);
				            var listHubUrl = UserBL.GetListHubRedirectUrl(LoginSSO);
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
				            LoginSSO = await UserBL.GetSsoLoginCredentialsAsync(SsoProvider.OLR);
				            string token = JsonWebToken.GenerateToken(LoginSSO.OLRAgentId);
								var olrUrl = UserBL.GetOlrRedirectUrl(LoginSSO, token);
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
				            LoginSSO = await UserBL.GetSsoLoginCredentialsAsync(SsoProvider.CloudCMA);
				            var cloudCmaRedirectUrl = UserBL.GetCloudCmaRedirectUrl(LoginSSO);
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

	            Response.Redirect(AuthenticationManager.DefaultLandingPage);

            }));
        }
    }
}
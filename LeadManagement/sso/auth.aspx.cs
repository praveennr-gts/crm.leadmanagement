using Gabriels.CRM.LeadManagement;
using System;

namespace LeadManagement
{
    public class SSOAuth : BasePage
    {
        protected string ssoType;
        protected string ssoTypeDisplay;
        protected string url;
        protected SsoCredentials LoginSSO = new SsoCredentials();
        protected string version = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            var version = LeadManagementHelper.GetRefreshVersion(Cache);
            var currentUser = AuthenticationManager.CurrentUser;

            url = (Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/ajax/UserHandler.ashx";
            if (currentUser == null)
            {
                Response.Redirect("home");
                Response.End();
                return;
            }

            ssoType = Request.QueryString["type"];
            switch (ssoType)
            {
                case "toolkitcma":
                {
                    LoginSSO = UserController.GetSSOLoginCredentials(SSOProvider.ToolkitCMA);
                    ssoTypeDisplay = "Toolkit CMA";
                    break;
                }
                case "xpressdocs":
                {
                    LoginSSO = UserController.GetSSOLoginCredentials(SSOProvider.XpressDocs);
                    ssoTypeDisplay = "Xpressdocs";
                    break;
                }
                case "listhub":
                {
                    ssoTypeDisplay = "ListHub";
                    LoginSSO = UserController.GetSSOLoginCredentials(SSOProvider.ListHub);
                    var listHubUrl = LoginSSO.GetListHubRedirectURL();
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
                    ssoTypeDisplay = "OLR";
                    LoginSSO = UserController.GetSSOLoginCredentials(SSOProvider.OLR);
                    var olrUrl = LoginSSO.GetOLRRedirectURL();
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
                    ssoTypeDisplay = "CloudCMA";
                    LoginSSO = UserController.GetSSOLoginCredentials(SSOProvider.CloudCMA);
                    var cloudCmaRedirectUrl = LoginSSO.GetCloudCMARedirectURL();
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
    }
}
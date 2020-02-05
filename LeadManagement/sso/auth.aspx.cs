using Gabriels.CRM.LeadManagement;
using System;

namespace LeadManagement
{
    public class SSOAuth : BasePage
    {
        protected string SSOType;
        protected string SSOTypeDisplay;
        protected string Url;
        protected SsoCredentials LoginSSO = new SsoCredentials();
        protected string Version = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            var currentUser = AuthenticationManager.CurrentUser;

            Url = (Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/ajax/UserHandler.ashx";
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
                    LoginSSO = UserController.GetSSOLoginCredentials(SSOProvider.ToolkitCMA);
                    SSOTypeDisplay = "Toolkit CMA";
                    break;
                }
                case "xpressdocs":
                {
                    LoginSSO = UserController.GetSSOLoginCredentials(SSOProvider.XpressDocs);
                    SSOTypeDisplay = "Xpressdocs";
                    break;
                }
                case "listhub":
                {
                    SSOTypeDisplay = "ListHub";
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
                    SSOTypeDisplay = "OLR";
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
                    SSOTypeDisplay = "CloudCMA";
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
using System;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;

namespace LeadManagement
{
    public class SSOAuth : BasePage
    {
        protected string ssoType;
        protected string ssoTypeDisplay;
        protected string url;
        protected SsoCredentials LoginSSO = new SsoCredentials();
        protected string version = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            var version = LeadManagementHelper.GetRefreshVersion(Cache);
            var currentUser = AuthenticationManager.CurrentUser;

			url = (Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/ajax/user.aspx";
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
                        string listHubURL = LoginSSO.GetListHubRedirectURL();
                        if(!string.IsNullOrEmpty(listHubURL))
                        {
                            Response.Redirect(listHubURL);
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
                        string olrURL = LoginSSO.GetOLRRedirectURL();
                        if (!string.IsNullOrEmpty(olrURL))
                        {
                            Response.Redirect(olrURL);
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
                        string cloudCMAURL = LoginSSO.GetCloudCMARedirectURL();
                        if (!string.IsNullOrEmpty(cloudCMAURL))
                        {
                            Response.Redirect(cloudCMAURL);
                            Response.End();
                            return;                           
                        }
                        LoginSSO.IsValid = false;
                        break;
                        //
                    }
            }

            switch  (currentUser.RecordType)
            {
                case RecordType.Agent :
                    LoginSSO.UserType = "Agent";
                    break;
                case RecordType.Virtual:
                    LoginSSO.UserType = "Company";
                    break;
                case RecordType.Broker:
                    LoginSSO.UserType = "Office";
                    break;
            }
        }
    }
}
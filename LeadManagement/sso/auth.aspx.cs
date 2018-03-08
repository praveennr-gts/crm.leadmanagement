using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadManagement;
using System.Security.Cryptography;
namespace LeadManagement
{
    public class SSOAuth : BasePage
    {
        protected string ssoType;
        protected string ssoTypeDisplay;
        protected string url;
        protected SsoCredentials LoginSSO = new SsoCredentials();
       
        protected void Page_Load(object sender, EventArgs e)
        {
            url = (Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/ajax/user.aspx";
            if (curLoginUser==null)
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

            switch  (curLoginUser.RecordType)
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected string DEFAULT_LOGIN_PAGE = "/home.aspx";

        public LoginUser curLoginUser
        {
            get { return (HttpContext.Current.Session["CRM_LoginUser"] != null) ? (LoginUser)(HttpContext.Current.Session["CRM_LoginUser"]) : null; }
        }
        public List<KeyValuePair<string, string>> curLoginUserAgents
        {
            get { return (HttpContext.Current.Session["CRM_LoginUser_Agents"] != null) ? (List<KeyValuePair<string, string>>)(HttpContext.Current.Session["CRM_LoginUser_Agents"]) : null; }
        }
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Request.Url.AbsolutePath.ToLower() != "/home.aspx")
                if (curLoginUser == null)
                {
                    Response.Redirect(DEFAULT_LOGIN_PAGE);
                    return;
                }
                else
                {
                    //should we try to get them since at this point curLoginUser is not null?
                    if (curLoginUserAgents == null)
                        Session["CRM_LoginUser_Agents"] = curLoginUser.GetAgents();
                }
                    
           

        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}

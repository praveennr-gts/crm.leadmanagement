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

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Request.Url.AbsolutePath.ToLower() != "/home.aspx")
                if (curLoginUser == null) 
                    Response.Redirect(DEFAULT_LOGIN_PAGE);
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}

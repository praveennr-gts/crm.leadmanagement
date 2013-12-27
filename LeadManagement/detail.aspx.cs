using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public partial class detail : System.Web.UI.Page
    {
       public Lead userLead = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            Agent agent = null;

            if (HttpContext.Current.Session["CRM_LoginUser"] != null && HttpContext.Current.Session["CRM_LoginUser"] is Agent)
            {
                agent = (HttpContext.Current.Session["CRM_LoginUser"] as Agent);
            }
            else
            {
                Response.Redirect("/home.aspx");
            }
            if (agent == null) return;

            var leadid = HttpContext.Current.Request.QueryString["id"];

            if(!string.IsNullOrEmpty(leadid))
            {
                userLead = LeadController.GetLead(Convert.ToInt32(leadid));
                userLead.SetContactListings();

            }

        }
    }
}
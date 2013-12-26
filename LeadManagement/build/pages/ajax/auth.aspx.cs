using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.build.pages.ajax
{
    public partial class auth : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Agent agent = null;
          
            if (HttpContext.Current.Session["CRM_LoginUser"] != null && HttpContext.Current.Session["CRM_LoginUser"] is Agent)
            {
                agent = (HttpContext.Current.Session["CRM_LoginUser"] as Agent);
            }
            else
            {
                agent = new Agent(Convert.ToString(HttpContext.Current.Request.QueryString["user"]), 10);
            }

            if (agent.Exists())
            {
                Session["CRM_LoginUser"] = agent;
                Response.Write("Success");
            }
            else
            {
                Session["CRM_LoginUser"] = null;
                Response.Write("error");
            }

        }
    }
}
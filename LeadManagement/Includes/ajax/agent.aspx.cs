using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public partial class agent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string returntype = Request["ReturnType"];
            switch (returntype)
            {
                case null:
                    returntype = "json";
                    break;
                case "xml":
                    Response.ContentType = "text/xml";
                    break;
                default:
                    Response.ContentType = "text/plain"; // TODO: verify proper type
                    break;
            }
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
            if (!agent.Exists()) return;

            string returnvalue = new JavaScriptSerializer().Serialize(agent);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Gabriels.CRM.LeadManagement;
using System.Web.SessionState;

namespace LeadManagement
{
    /// <summary>
    /// Summary description for RequestHandlerashx
    /// </summary>
    public class RequestHandlerashx : IHttpHandler, IReadOnlySessionState
    {
        protected string DEFAULT_LOGIN_PAGE = "/Home";
        protected string DEFAULT_LANDING_PAGE = "/Dashboard";

        public bool IsReusable
        {
            get {return false;}
        }

        public void ProcessRequest(HttpContext context)
        {
            var config = new Dictionary<string, string>();

            LoginUser curLoginUser = (context.Session["CRM_LoginUser"] != null) ? (LoginUser)(context.Session["CRM_LoginUser"]) : null;

            config["view"] = context.Request["view"] + "View";

            if (curLoginUser == null)
            {
                if (config["view"] != "HomeView")
                {
                    context.Response.Redirect(DEFAULT_LOGIN_PAGE, true);
                    return;
                }
                config["options"] = "{}";
            }
            else
            {
                if (config["view"] == "HomeView")
                {
                    context.Response.Redirect(DEFAULT_LANDING_PAGE, true);
                    return;
                }
                    
                config["LoginUser"] = curLoginUser.Name;
                config["options"] = LeadManagementHelper.Serialize(new Dictionary<string, string>(){
                    {"idLead", context.Request["id"]},
                    {"curUser", curLoginUser.Name}
                });
            };

            context.Response.Write(
                Nustache.Core.Render.FileToString(
                    System.Web.HttpContext.Current.Server.MapPath("index.html"),
                    config)
            );
            
           
        }
    }
}
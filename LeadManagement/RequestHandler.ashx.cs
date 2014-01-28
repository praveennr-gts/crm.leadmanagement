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

        public bool IsReusable
        {
            get {return false;}
        }

        public void ProcessRequest(HttpContext context)
        {
            var config = new Dictionary<string, string>();

            LoginUser curLoginUser = (context.Session["CRM_LoginUser"] != null) ? (LoginUser)(context.Session["CRM_LoginUser"]) : null;

            if (curLoginUser == null)
            {
                config["LoginUser"] = "";
                config["View"] = "HomeView";
            }
            else
            {
                config["LoginUser"] = curLoginUser.Name;
                config["View"] = context.Request["view"] + "View";
                config["Option"] = string.Format("{{idLead: '{0}'}}", context.Request["id"]);
            };

            context.Response.Write(
                Nustache.Core.Render.FileToString(
                    System.Web.HttpContext.Current.Server.MapPath("~/Includes/templates/master.tpl"),
                    config)
            );
        }
    }
}
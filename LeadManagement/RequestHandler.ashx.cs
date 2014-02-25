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

            // all view names will be lowercase. 02/06/2014 / Brian 
            config["view"] = (context.Request["view"] + "View").ToLower();

            if (curLoginUser == null)
            {
                if (config["view"] != "homeview" && config["view"] != "signupview")
                {
                    context.Response.Redirect(DEFAULT_LOGIN_PAGE, true);
                    return;
                }
                
                
            }
            else
            {
                if (config["view"] == "homeview" || config["view"] == "signupview")
                {
                    context.Response.Redirect(DEFAULT_LANDING_PAGE, true);
                    return;
                }
                    
                config["curUser"] = curLoginUser.Name;
                config["idLead"] = context.Request["id"];
                config["status"] = context.Request["status"];
            };


            context.Response.Write(
                Nustache.Core.Render.FileToString(
                    System.Web.HttpContext.Current.Server.MapPath("~/includes/templates/index.txt"),
                    new Dictionary<string, string>(){
                        {"options", LeadManagementHelper.Serialize(config)}
                    })
               );                     
        }
    }
}
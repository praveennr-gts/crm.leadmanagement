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
            
            ILoginUser curLoginUser = (context.Session["CRM_LoginUser"] != null) ? (ILoginUser)(context.Session["CRM_LoginUser"]) : null;
            string template = "";
            Object configuration = new Object();
            if (!String.IsNullOrEmpty(context.Request["view"]))
            {
                var config = new Dictionary<string, string>();
                config = new Dictionary<string, string>();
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
                    config["id"] = context.Request["id"];

                };
                configuration = config;
                template = "~/includes/templates/index.txt";

            }
            else if (!String.IsNullOrEmpty(context.Request["config"]))
            {
                configuration = new {host = "", isMobiel = false, tplBaseUrl = "/includes/templates/", allowChildContactsPerAccount=true};
                template = "~/includes/templates/js/userconfig.txt";

            }

            context.Response.Write(ProcessTemplate(template, new Dictionary<string, string>()
                                                                         {
                                                                             {
                                                                                 "options",
                                                                                 LeadManagementHelper.Serialize(configuration)
                                                                                 }
                                                                         }, context));
            
        }

        private string ProcessTemplate(string TemplatePath, Object Data, HttpContext Context)
        {
            return Nustache.Core.Render.FileToString(
                Context.Server.MapPath(TemplatePath),
                Data);
        }
    }
}
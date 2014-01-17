using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;

namespace Gabriels.CRM.LeadManagement
{
    public class BaseAjaxPage : System.Web.UI.Page
    {
        protected PageAction Action { get; set; }
        protected ActionParams ActionParameters { get; set; }
        protected LoginUser curLoginUser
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
            if (curLoginUser == null)
            {
                //set error 500
                HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized user");
            }
            else
            {
                //should we try to get them since at this point curLoginUser is not null?
                if (curLoginUserAgents == null)
                    Session["CRM_LoginUser_Agents"] = curLoginUser.GetAgents();

            }
           
            if (HttpContext.Current == null)
            {
                 ExceptionLogger.LogException(new CRMException("OnLoad BaseAjaxPage - No Context"));
                 HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action");
                 return;
            }
            Action = PageAction.Undefined;
            try
            {
                if (HttpContext.Current.Request["action"] != null)
                {
                    Action = (PageAction)Enum.Parse(typeof(PageAction), HttpContext.Current.Request["action"], true);
                }
                else
                {
                    Action = PageAction.ViewAll;
                }
            }
            catch (Exception ex)
            {
                //ExceptionLogger.LogException(new CRMException("Invalid Action agentleads", ex));
            }

            if (Action == PageAction.Undefined)
            {
                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action");
            }
            //Parse the json parameters for defined action
            ActionParameters = new ActionParams();
            try
            {
                ActionParameters =
                            (ActionParams)LeadManagementHelper.Deserialize(Convert.ToString(HttpContext.Current.Request["params"]), typeof(ActionParams));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Casting ActionParams", ex));
            }
        }
        protected void HandleError(int StatusCode, string Message)
        {
            Response.ContentType = "application/json";
            if (HttpContext.Current == null)
            {
                ExceptionLogger.LogException(new CRMException("Handle Error BaseAjaxPage - No Context"));
            }
            Context.Response.Clear();
            Context.Response.ClearContent();
            Context.Response.ClearHeaders();

            Context.Response.StatusCode = StatusCode;

            //Context.Response.Write(Convert.ToString(String.Format("Error{0}:{1}", StatusCode,  Message)));
            ProcessActionResult actionResult = new ProcessActionResult(false, Message);
            Context.Response.Write(LeadManagementHelper.Serialize(actionResult));
            Context.Response.End();
        }
    }
}
using System;
using System.Net;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;


namespace Gabriels.CRM.LeadManagement
{
    public class BasePage : System.Web.UI.Page
    {
        protected PageAction Action { get; set; }
        protected ActionParams ActionParameters { get; set; }
       
        protected ILoginUser curLoginUser
        {
            get
            {
                string token = Request["token"];
                return (!String.IsNullOrEmpty(token)) ?
                    AuthenticationManager.GetLoginUser(token)
                    : ((Session["CRM_LoginUser"] != null) ? (ILoginUser)(Session["CRM_LoginUser"]) : null);
            }
            set
            {
                Session["CRM_LoginUser"] = value;
            }

        }
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            Action = PageAction.Undefined;
            try
            {
                if (Request["action"] != null)
                {
                    Action = (PageAction)Enum.Parse(typeof(PageAction), Request["action"], true);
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
                ActionParameters.Deserialize(Request["params"]);
                //ActionParameters = (ActionParams)
                //LeadManagementHelper.Deserialize(Convert.ToString(Request["params"]), typeof (ActionParams));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Casting ActionParams", ex));
            }
            //editable will not give much flexibility to control the ajax parameters
            //linq to add the rest of the parameters excluding params 
                if (Request["pk"] != null)
                    ActionParameters.Add("pk", Request["pk"]);
                if (Request["value"] != null)
                    ActionParameters.Add("value", Request["value"]);
                if (Request["campaigntype"] != null)
                    ActionParameters.Add("campaigntype", Request["campaigntype"]);
                if(Request["mode"] != null) //used in toCSV on leads and customers
                    ActionParameters.Add("mode", Request["mode"]);
                if (Request["verificationcode"] != null) //used to acknoledge lead
                    ActionParameters.Add("verificationcode", Request["verificationcode"]);
                if (Request["agentfilter"] != null) //used to acknoledge lead
                    ActionParameters.Add("agentfilter", Request["agentfilter"]);

        }

        protected void HandleError(int StatusCode, string Message)
        {
            Response.ContentType = "application/json";
            Context.Response.Clear();
            Context.Response.ClearContent();
            Context.Response.ClearHeaders();

            Context.Response.StatusCode = StatusCode;

            //Context.Response.Write(Convert.ToString(String.Format("Error{0}:{1}", StatusCode,  Message)));
            ProcessActionResult actionResult = new ProcessActionResult(){Status = false, Message = Message};
            Context.Response.Write(LeadManagementHelper.Serialize(actionResult));
            Context.Response.End();
        }

    }
}
using System;
using System.Net;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadManagement
{
    public class BaseAjaxPage : System.Web.UI.Page
    {
        
        public LoginUser curLoginUser
        {
            get { return (HttpContext.Current.Session["CRM_LoginUser"] != null) ? (LoginUser)(HttpContext.Current.Session["CRM_LoginUser"]) : null; }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

             if (curLoginUser == null)
                {
                    //set error 500
                    HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized user");
                }
                    

        }
        public void HandleError(int StatusCode, string Message)
        {
            if (HttpContext.Current == null)
            {
                ExceptionLogger.LogException(new CRMException("BaseAjaxPage - No Context"));
            }
            Context.Response.Clear();
            Context.Response.ClearContent();
            Context.Response.ClearHeaders();

            Context.Response.StatusCode = StatusCode;
            Context.Response.Write(Convert.ToString(String.Format("Error{0}:{1}", StatusCode,  Message)));
            Context.Response.End();
        }
        

    }
}
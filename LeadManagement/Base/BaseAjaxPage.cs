using System;
using System.Net;
using System.Web;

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
                    Context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    Context.Response.ContentType = "text/plain";
                    Context.Response.Write("Unauthorized user");
                    Context.Response.End();
                }
                    

        }
        

    }
}
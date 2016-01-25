using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.LeadCore.Utilities;

namespace LeadManagement
{
    public class Impersonate : System.Web.UI.Page
    {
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
        protected void Page_Load(object sender, EventArgs e)
        {
           
            Session.Clear();
            //HttpContext.Current.Response.AddHeader("Cache-Control", "no-cache, no-store, must-revalidate");
            //HttpContext.Current.Response.AddHeader("Pragma", "no-cache");
            //HttpContext.Current.Response.AddHeader("Expires", "0");
                try
                {
                    ILoginUser user = AuthenticationManager.SetLoginUser(new ActionParams(), Request.QueryString["token"]);
                    if(user!=null && user.Exists())
                    {
                        curLoginUser = user;
                    }
                   
                }
                catch (Exception ex)
                {
                    //handle the error?
                }

            Response.Redirect("/home");
        }
    }
}
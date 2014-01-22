using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;

namespace Gabriels.CRM.LeadManagement
{
    public class BaseAjaxPage : BasePage
    {
        protected LoginUser curLoginUser
        {
            get { return (HttpContext.Current.Session["CRM_LoginUser"] != null) ? (LoginUser)(HttpContext.Current.Session["CRM_LoginUser"]) : null; }
        }

        protected List<KeyValuePair<string, string>> curLoginUserAgents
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
        }
       
    }
}
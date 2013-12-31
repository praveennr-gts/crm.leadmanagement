using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
   
    public partial class agentleads : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //first lets try to read action, then lets read action parameters

            String returnValue = "";
            PageAction action = PageAction.Undefined;
            
            try
            {
                if (HttpContext.Current.Request["action"] != null )
                {
                    action = (PageAction)Enum.Parse(typeof(PageAction), HttpContext.Current.Request["action"], true);
                }
                else
                {
                    action=PageAction.ViewAllLeads;
                }
               
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Invalid Action agentleads", ex));
            }

            if(action == PageAction.Undefined)
            {
                Context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                Context.Response.ContentType = "text/plain";
                Context.Response.Write("Unauthorized action");
                Context.Response.End();
            }
            ActionParams actionParams = new ActionParams();
            try
            {
                actionParams =
                            (ActionParams)LeadManagementHelper.Deserialize(Convert.ToString(HttpContext.Current.Request["params"]), typeof(ActionParams));
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Casting ActionParams", ex));
            }



            switch(action)
                {
                    case PageAction.ViewAllLeads:
                        {
                             List<Lead> myleads = curLoginUser.GetLeads();
                             returnValue = LeadManagementHelper.Serialize(myleads.ToArray());
                             break;
                        }
                        case PageAction.Detail:
                        {
                            if (actionParams.idlead > 0)
                            {
                                Lead lead = curLoginUser.GetLead(actionParams.idlead);
                                if(!lead.Valid)
                                {
                                    //set error 500
                                    Context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                    Context.Response.ContentType = "text/plain";
                                    Context.Response.Write("Unauthorized lead");
                                    Context.Response.End();
                                }
                                lead.SetContactListings();
                                lead.SetSavedEntries(EntryType.Listing, curLoginUser.WebsiteUrl);
                                lead.SetSavedEntries(EntryType.Search, curLoginUser.WebsiteUrl);
                
                                returnValue = LeadManagementHelper.Serialize(lead);
                            }
                            else
                            {
                                Context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                                Context.Response.ContentType = "text/plain";
                                Context.Response.Write("Invalid parameters for action");
                                Context.Response.End();
                            }
                            break;
                        }
                    case PageAction.Reassign:
                        {
                            //Lead lead = curLoginUser.GetLead(actionParams.idlead);
                            //if (!lead.Valid)
                            //{
                            //    //set error 500
                            //    Context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            //    Context.Response.ContentType = "text/plain";
                            //    Context.Response.Write("Unauthorized lead");
                            //    Context.Response.End();
                            //}
                            bool result = curLoginUser.ProcessAction(PageAction.Reassign, actionParams);
                            returnValue = LeadManagementHelper.Serialize(result);
                            break;
                        }


                }
          

            if (Response.IsClientConnected)
            {
                returnValue = returnValue.Trim();
                Response.Write(returnValue);
            }

        }
        
    }
}
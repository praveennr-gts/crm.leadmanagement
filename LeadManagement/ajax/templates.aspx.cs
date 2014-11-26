using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{

    public class Templates : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<Template> templates = new List<Template>();
                        if(ActionParameters.Exists("Type"))
                        {
                             templates = curLoginUser.GetTemplates(ActionParameters.GetInt("Type"));
                        }
                        else
                        {
                            templates = curLoginUser.GetTemplates();
                        }
                        
                        returnValue = LeadManagementHelper.Serialize(templates.ToArray());
                        break;
                    }
                case PageAction.Detail:
                    {
                        Template template = curLoginUser.GetTemplate(ActionParameters.GetInt("IdEmailTemplate"));
                        if(template==null)
                        {
                            //should we add here 
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized Template");
                        }
                        else
                        {
                            returnValue = LeadManagementHelper.Serialize(template);
                        }
                        
                        break;
                    }

               
                case PageAction.AddTemplate:
                case PageAction.UpdateTemplate:
                case PageAction.DeleteTemplate:
               
                {

                        if (Action == PageAction.AddTemplate || ActionParameters.GetInt("IdEmailTemplate") > 0 )
                        {
                           
                            ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            
                        }
                        break;   
                }
                case PageAction.AddEventTemplateAssociation:
                    {
                        ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetEventTemplateAssociations:
                    {
                        List<EventTemplateAssociation> associations = curLoginUser.GetEventTemplateAssociations();
                        returnValue = LeadManagementHelper.Serialize((associations));
                    }
                    break;

            }
            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }

    }
}
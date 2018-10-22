using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement;
using System.Linq;

namespace LeadManagement.Includes.ajax
{

    public class Templates : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region ViewAll
                
                case PageAction.ViewAll:
                    {
                        List<Template> templates = new List<Template>();
                        if(ActionParameters.Exists("Type"))
                        {
                             templates = TemplateController.GetTemplates(ActionParameters.GetInt("Type"));
                        }
                        else
                        {
                            templates = TemplateController.GetTemplates();
                        }
                        
                        actionResult = new ProcessActionResult
                                           {Status = true, Data = new {templates = templates.ToArray()}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Detail
                case PageAction.Detail:
                    {
                        Template template = TemplateController.GetTemplate(ActionParameters.GetInt("IdEmailTemplate"));
                        if(template==null)
                        {
                            //should we add here 
                            //HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized Template");
                            actionResult = new ProcessActionResult { Status = false, Data = null, Message = "Unauthorized" };
                        }
                        else
                        {
                            actionResult = new ProcessActionResult {Status = true, Data = new { template = template }};
                           
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                #region Case AddTemplate

                case PageAction.AddTemplate:
                    {

                        if (Action == PageAction.AddTemplate || ActionParameters.GetInt("IdEmailTemplate") > 0)
                        {
                            var idEmailTemlate = TemplateController.AddTemplate(
                            ActionParameters.GetString("Name"),
                            ActionParameters.Exists("IdEmailTemplateGroup")
                                ? ActionParameters.GetInt("IdEmailTemplateGroup")
                                : 0, //default by default :)
                            ActionParameters.Exists("DefaultCC")
                                ? ActionParameters.GetString("DefaultCC")
                                : null,
                            ActionParameters.Exists("DefaultBCC")
                                ? ActionParameters.GetString("DefaultBCC")
                                : null,
                            ActionParameters.Exists("IsShared")
                                ? ActionParameters.GetString("IsShared")
                                : null,
                            ActionParameters.Exists("UseTemplateStudio")
                                ? ActionParameters.GetString("UseTemplateStudio")
                                : "N",
                            ActionParameters.GetString("Subject"),
                            ActionParameters.GetString("Body"),
                            ActionParameters.Exists("IdEmailTemplateType") &&
                            ActionParameters.GetInt("IdEmailTemplateType") > 0
                                ? ActionParameters.GetInt("IdEmailTemplateType")
                                : 20,
                            ActionParameters.GetIntOrNull("NoOfPages"),
                            ActionParameters.GetString("IdListing"),
							ActionParameters.GetString("AdditionalData"));

	                        result = idEmailTemlate > 0;

                            actionResult = new ProcessActionResult
                            {
								Status = result,
                                Message = result ? "New template has been created" : "Error creating template",
                                Data = new { IdEmailTemplate = idEmailTemlate }
                            };
                            
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        break;
                    }

                #endregion
                #region Case UpdateTemplate

                case PageAction.UpdateTemplate:
                    {
                        string defaultFrom = null;

                        if (ActionParameters.Exists("DefaultFromName"))
                        {
                            if (ActionParameters.GetString("DefaultFromName") != null)
                            {
                                defaultFrom = ActionParameters.GetString("DefaultFromName");
                            }
                        }

                        result = TemplateController.UpdateTemplate( ActionParameters.GetInt("IdEmailTemplate"),
                            ActionParameters.Exists("Name")
                                ? ActionParameters.GetString("Name")
                                : null,
                            ActionParameters.GetIntOrNull("IdEmailTemplateGroup"),
                            ActionParameters.Exists("DefaultCC")
                                ? ActionParameters.GetString("DefaultCC")
                                : null,
                            ActionParameters.Exists("DefaultBCC")
                                ? ActionParameters.GetString("DefaultBCC")
                                : null,
                            defaultFrom,
                            ActionParameters.Exists("IsShared")
                                ? ActionParameters.GetString("IsShared")
                                : null,
                            ActionParameters.Exists("Subject")
                                ? ActionParameters.GetString("Subject")
                                : null,
                            ActionParameters.Exists("Body")
                                ? ActionParameters.GetString("Body")
                                : null);

                        Template template = null;
                        if (result)
                        {
                            template = TemplateController.GetTemplate(ActionParameters.GetInt("IdEmailTemplate"));
                        }

                        actionResult = new ProcessActionResult
                        {
                            Status = result,
                            Message = result ? "Success updating template" : "Error updating template",
                            Data = new { template = template }
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion

                #region Case DeleteTemplate

                case PageAction.DeleteTemplate:
                    {
                        result = TemplateController.DeleteTemplate(ActionParameters.GetInt("IdEmailTemplate"));
                        actionResult = new ProcessActionResult
                        {
                            Status = result,
                            Message = result ? "Template has been deleted" : "Error deleting Template"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                
                #region AddEventTemplateAssociation
                case PageAction.AddEventTemplateAssociation:
                    {
                        var eventTypeAssociations =
                            (List<EventTemplateAssociation>)
                                ActionParameters.GetJSONParsed("associations", typeof(List<EventTemplateAssociation>));
                        var allstatus = true;

                        foreach (var eAss in eventTypeAssociations)
                        {
                            if (!TemplateController.AddEventTemplateAssociation(eAss.IdEventType, eAss.IdEmailTemplate))
                                allstatus = false;
                        }
                        result = allstatus;

                        actionResult = new ProcessActionResult
                        {
                            Status = result,
                            Message = result ? "" : "Error adding event template association",
                            Data = null
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetEventTemplateAssociation
                case PageAction.GetEventTemplateAssociations:
                    {
                        List<EventTemplateAssociation> associations = TemplateController.GetEventTemplateAssociations();
                        actionResult = new ProcessActionResult {Status = true, Data = new {associations = associations}};
                        returnValue = LeadManagementHelper.Serialize((actionResult));
                    }
                    break;
                #endregion
                #region GetEmailTemplateGroups
                case PageAction.GetEmailTemplateGroups:
                    {
                        
                        List<KeyValuePair<string, int>> templateGroups  = TemplateController.GetEmailTemplateGroups();
                        actionResult = new ProcessActionResult { Status = true, Data = new { templateGroups = templateGroups.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion

                #region Case MoveEmailTemplateGroup

                case PageAction.MoveEmailTemplateGroup:
                    {
                        result = TemplateController.MoveEmailTemplateGroup(ActionParameters.GetString("IdEmailTemplates"),
                            ActionParameters.GetInt("IdEmailTemplateGroup"));
                        actionResult = new ProcessActionResult
                        {
                            Status = result,
                            Message =
                                result ? "Success Moving Contact to Group" : "Error Moving Contact to Group"
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }

                #endregion
               
                #region GetAgentsAllFields
                case PageAction.GetAgentsAllFields:
                    {

                        List<Dictionary<string, object>> agents = UserController.GetDBAgentsAllFields();
                                returnValue = LeadManagementHelper.Serialize(agents);

                                break;
                            }
                #endregion
                #region GetEmailTemplateListingSection
                case PageAction.GetEmailTemplateListingSection:
                    {
                        List<TemplateListingSection> sections = TemplateController.GetEmailTemplateListingSection();
                        returnValue = LeadManagementHelper.Serialize(sections);
                        break;
                    }
                #endregion
                #region GetThemes
                case PageAction.GetThemes:
                    {
                        List<Theme> themes = new List<Theme>();
                        themes = TemplateController.GetThemes(ActionParameters.GetString("Section")); 
                        List<ThemeWrapper> jsonthemes = themes.Select(T => T.ToWrapper()).ToList();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { themes = jsonthemes }, Status = true });                                              
                        break;
                    }
                    
                #endregion

            }
            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }

    }
}
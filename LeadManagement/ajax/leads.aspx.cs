using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
   
    public class CurrentUserLeads : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
                {
                    case PageAction.ViewAll:
                        {
                            List<Lead> myleads = curLoginUser.GetLeads(ActionParameters.mode, ActionParameters.idleads);
                            if(ActionParameters.mode>0)
                            {
                               List<KeyValuePair<string, string>> myagents = curLoginUser.Agents;

                                foreach(Lead lead in myleads)
                                {
                                    KeyValuePair<string, string> kvpIdName =
                                        LeadManagementHelper.AgentLookupById(curLoginUser.Agents, lead.ContactIdAgent);
                                
                                    lead.ContactNameAgent = kvpIdName.Value;
                                } 
                            }
                            
                            returnValue = LeadManagementHelper.Serialize(myleads.ToArray());
                            
                            break;

                        }
                    case PageAction.AddLeadActivity:
                    case PageAction.AddLeadNotes:
                        try
                        {
                                                     Lead lead = curLoginUser.GetLead(ActionParameters.idlead);
                            KeyValuePair<string, string> kvpIdName =
                                       curLoginUser.Agents.FindAll(A => A.Key == ActionParameters.idagent).FirstOrDefault();
                            
                            if (String.IsNullOrEmpty(kvpIdName.Key) || !lead.Valid || ActionParameters.activitytype == (int)ActivityType.Undefined)
                            {
                                //set error 500
                                HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
                            }

                            ProcessActionResult actionResult = curLoginUser.ProcessAction(PageAction.AddLeadActivity, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(actionResult);   
                        }
                    catch(Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException("lead add note", ex));
                    }
                        break;
                    case PageAction.AddLeadCampaign:
                        {
                            ProcessActionResult actionResult = curLoginUser.ProcessAction(PageAction.AddLeadCampaign, ActionParameters, Convert.ToString(Request["params"]));

                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }
                    case PageAction.Detail:
                        {
                            if (ActionParameters.idlead > 0)
                            {
                                Lead lead = curLoginUser.GetLead(ActionParameters.idlead);
                                if (!lead.Valid)
                                {
                                    //set error 500
                                    HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                                }
                                lead.ContactListings = LeadController.GetContactListings(lead.IdLead, curLoginUser.Website).ToArray();
                                lead.ContactListingsCount = lead.ContactListings.Length;
                                if(lead.IsRegistered)
                                {
                                    lead.SavedListings =
                                    LeadController.GetSavedEntries(EntryType.Listing, lead.IdUser, curLoginUser.Website)
                                        .ToArray();
                                    lead.SavedListingsCount = lead.SavedListings.Length;

                                    lead.SavedSearches =
                                    LeadController.GetSavedEntries(EntryType.Search, lead.IdUser, curLoginUser.Website)
                                        .ToArray();
                                    lead.SavedSearchesCount = lead.SavedSearches.Length;
                                }
                                else
                                {
                                    lead.SavedListingsCount = 0;
                                    lead.SavedSearchesCount = 0;
                                }

                                lead.Activities = LeadController.GetLeadActivities(lead.IdLead).ToArray();
                               
                                //here we need to look up the IdAgent -> AgentName 
                                //TODO - refactor to create some global lookup
                                foreach(Activity act in lead.Activities)
                                {
                                   if(act.Type == ActivityType.Reassigned)
                                   {
                                       KeyValuePair<string, string> kvpIdName =
                                       LeadManagementHelper.AgentLookupById(curLoginUser.Agents, act.IdAgent);
                                       act.AgentName = kvpIdName.Value;

                                       act.DisplayType = (!String.IsNullOrEmpty(act.AgentName))
                                                              ? "ReAssigned to " + act.AgentName
                                                              : act.DisplayType;

                                   }
                                }
                                returnValue = LeadManagementHelper.Serialize(lead);
                            }
                            else
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters for action");
                            }
                            break;
                        }
                    case PageAction.ReassignLead:
                    case PageAction.Update:
                    
                        {
                            Lead lead = curLoginUser.GetLead(ActionParameters.idlead);
                            if (!lead.Valid)
                            {
                                //set error 500
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                            ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }
                    case PageAction.CreateLead:
                        {
                            ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
        
    }
}
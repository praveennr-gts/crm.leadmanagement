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
   
    public class CurrentUserLeads : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            switch (Action)
                {
                    case PageAction.ViewAll:
                        {
                            List<Lead> myleads = curLoginUser.GetLeads();
                            List<KeyValuePair<string, string>> myagents = curLoginUserAgents;

                            // //SUCH A COMPLEX and NICE  CODE TO COMMENT - RENO style ;) 
                            // List<Lead> namedLeads = new List<Lead>();
                            // //Using LINQ I will first group my leads but ContactIdAgent, then lookup 
                            // //the name in the curLoginUserAgents list and assign the name 
                            // //to lead's  new property ContactNameAgent 

                            // var grouppedLeads = (from l in myleads
                            //                    group l by l.ContactIdAgent
                            //                    into grpLead
                            //                    select grpLead).ToList();
                            
                            ////look up the name for each lead
                            //foreach(IGrouping<string, Lead> group in grouppedLeads )
                            //{
                            //    foreach(Lead lead in group)
                            //    {
                            //        //lookup the name by ContactIdAgent
                            //        KeyValuePair<string, string> kvpIdName =
                            //            curLoginUserAgents.FindAll(A => A.Key==lead.ContactIdAgent).FirstOrDefault();
                            //        lead.ContactNameAgent = kvpIdName.Value;
                            //        //get all leads back to list for serialization
                            //        namedLeads.Add(lead);
                            //    }
                            //}

                            foreach(Lead lead in myleads)
                            {
                                KeyValuePair<string, string> kvpIdName =
                                    LeadManagementHelper.AgentLookupById(curLoginUserAgents, lead.ContactIdAgent);
                                
                                lead.ContactNameAgent = kvpIdName.Value;
                            }
                            returnValue = LeadManagementHelper.Serialize(myleads.ToArray());
                            break;

                        }
                    case PageAction.AddLeadActivity:
                        {
                            Lead lead = curLoginUser.GetLead(ActionParameters.idlead);
                            KeyValuePair<string, string> kvpIdName =
                                       curLoginUserAgents.FindAll(A => A.Key == ActionParameters.idagent).FirstOrDefault();
                            
                            if (String.IsNullOrEmpty(kvpIdName.Key) || !lead.Valid || ActionParameters.activitytype == (int)ActivityType.Undefined)
                            {
                                //set error 500
                                HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
                            }

                            curLoginUser.ProcessAction(PageAction.AddLeadActivity, ActionParameters);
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
                                       LeadManagementHelper.AgentLookupById(curLoginUserAgents, act.IdAgent);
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
                        {
                            Lead lead = curLoginUser.GetLead(ActionParameters.idlead);
                            if (!lead.Valid)
                            {
                                //set error 500
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                            bool result = curLoginUser.ProcessAction(PageAction.ReassignLead, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(result);
                            break;
                        }


            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
        
    }
}
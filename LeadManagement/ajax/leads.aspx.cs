using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Timers;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class CurrentUserLeads : BaseAjaxPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            String returnValue = "";

            ProcessActionResult actionResult;
            switch (Action)
            {
                #region GetLeadEmailContext
                case PageAction.GetLeadEmailContext:
                    {
                        
                        if (ActionParameters.GetInt("idlead") > 0)
                        {
                            Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                            if (lead == null)
                            {
                                //set error 500
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                            else
                            {
                                Dictionary<string, object> leadContext = curLoginUser.GetContactContext(Convert.ToString(lead.IdContact));
                                actionResult = new ProcessActionResult { Status = true, Data = new { leadcontext = leadContext, user = curLoginUser.RenderContext } };
                                returnValue = LeadManagementHelper.Serialize(actionResult);
                            }

                        }
                        else
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters for action");
                        }
                        break;
                    }
                    
                #endregion

                #region ViewAll, ToCSV
                case PageAction.LeadLookup:
                    {
                        var match = ActionParameters.GetString("match");
                        int mode = ActionParameters.GetInt("mode");
                                               
                        List<Lead> leadsresult = curLoginUser.GetLeads(mode);

                        ProcessActionResult lookupresult = new ProcessActionResult
                                                               {
                                                                   Status = true,
                                                                   Data =
                                                                       new
                                                                           {
                                                                               leads = leadsresult.Where(
                                                                           L => L.Name.ToLower().Contains(match.ToLower())).Select(L => L)                                                                           }
                                                                   };
                        returnValue =
                            LeadManagementHelper.Serialize(lookupresult);
                        break;
                    }
                case PageAction.ViewAll:
                    {
                        int mode = ActionParameters.GetInt("mode");
                        List<Lead> leadResult = curLoginUser.GetLeads(mode, ActionParameters.GetString("idleads"));

                        string leadFlag = ActionParameters.GetString("flag");

                        bool filterByFlag = (!String.IsNullOrEmpty(leadFlag) && curLoginUser.IdPermissionGroup == 1050);

                        if (mode > 0)
                        {
                            List<AgentInfo> myagents = curLoginUser.Agents;
                            if (mode == 2 || curLoginUser.Configuration.GetBool("allowAgentAccessBrokerContacts"))
                            {
                                myagents = curLoginUser.BrokerAgents;
                            }

                            foreach (Lead lead in leadResult)
                            {
                                AgentInfo agentInfo =
                                    LeadManagementHelper.AgentLookupById(myagents, lead.IdAgent);

                                lead.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
                                if (lead.AgentName == "[unassigned]")
                                {
                                    //set idagent to empty string
                                    lead.IdAgent = "";
                                }
                            }
                        }
                        List<LeadWrapper> myleads = leadResult.Where(L => (filterByFlag ? L.Flag.ToLower().Contains(leadFlag.ToLower()) : true)).Select(L => L.ToWrapper()).ToList();
                        //object[] arrLeads = LeadManagementHelper.SerializeToArray<LeadWrapper>(myleads);
                        //string[] serializedProperties = LeadManagementHelper.SerializeToType<LeadWrapper>();
                        //leadResult.Data = new { serializedObjectArr = arrLeads };
                        //leadResult.SerializedProperties = serializedProperties;

                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { leads = myleads }, Status = true });

                        break;

                    }
                #endregion                                    
                #region GetChildContacts
                case PageAction.GetChildContacts:
                    {
                        if (ActionParameters.GetInt("idlead") > 0)
                        {
                            Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                            if (lead==null)
                            {
                                //set error 500
                                HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                            else
                            {
                                lead.ChildContacts = ContactController.GetChildContacts(lead.IdContact).ToArray();
                                returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Message = "", Status = true, Data = new { childContacts = lead.ChildContacts } });
                            }


                            
                        }

                        break;
                    }
                #endregion
                #region GetWizardContext
                case PageAction.GetWizardContext:
                    {
                        try
                        {
                            //List<Lead> myleads = curLoginUser.GetLeads(0, ActionParameters.GetString("idleads"));
                            //var leads = myleads.Select(L => new {Name=L.Name,IdLead=L.IdLead}).ToArray();
                            ProcessActionResult contactsResult = new ProcessActionResult();
                            if (!String.IsNullOrEmpty(ActionParameters.GetString("IdLead")))
                            {
                                contactsResult = curLoginUser.GetContacts(IdLead: ActionParameters.GetString("IdLead"));
                            }else
                            {
                                contactsResult = curLoginUser.GetContacts();
                            }                            
                            List<BaseContact> mycontacts = (List<BaseContact>)contactsResult.Data;
                            if(!String.IsNullOrEmpty(ActionParameters.GetString("contactType")) && 
                                ActionParameters.GetString("contactType")=="leads")
                            {
                                mycontacts = mycontacts.Where(C => C.IdLead > 0).ToList();

                            }

                            List<KeyValuePair<string, int>> contactTags = curLoginUser.GetContactTags();
                            string strAllTags = String.Join(",", contactTags.Select(O => O.Key).ToArray());

                            string[] allTags = strAllTags.Split(',').Distinct().OrderBy(X=>X).ToArray();

                            List<string> predefinedTags = curLoginUser.GetPredefinedTagValues();
                            allTags = allTags.Where(T => !String.IsNullOrEmpty(T) && !predefinedTags.Contains(T)).ToArray();

                            var contacts = mycontacts.Select(C => new { Name = String.Format("{0} [{1}]", C.Name, C.Email), IdContact = C.IdContact, IdLead = C.IdLead }).ToArray();
                            List<ContactGroup> groups = curLoginUser.GetContactGroups();
                            var gr = groups.Select(G => new {IdGroup=G.IdContactGroup, Name=G.Name, IsShared = G.IsShared}).ToArray();
                            
                            List<KeyValuePair<string, int>> leadStatus = curLoginUser.GetLeadStatus();
                            var statusgroup = leadStatus.Select(S => new {Name = S.Key, IdStatusGroup = S.Value}).ToArray();                          
                            
                            List<Template> templates = curLoginUser.GetTemplates(ActionParameters.GetInt("type"));
                            var temps = templates.Select(T => new { id = T.IdEmailTemplate, name = T.Name }).ToList();
                            temps.Insert(0, new { id = 0, name = "[Blank]"});                           
                           
                            List<KeyValuePair<string, int>> templategroups = curLoginUser.GetEmailTemplateGroups();
                            var grouppedTemplates = templategroups.Select(
                            G =>
                            new
                            {
                                groupname = G.Key,
                                templates =
                                        templates.Where(T => T.IdEmailTemplateGroup == G.Value).Select(
                                            T => new { id = T.IdEmailTemplate, name = T.Name })
                            });

                            grouppedTemplates = grouppedTemplates.Where(G => G.templates.Any()).Select(G => G).ToArray();

                            //gets the enum values for lead type
                            List<KeyValuePair<string, int>> leadType = curLoginUser.GetLeadType();
                            var lt = leadType.Select(L => new { IdLeadType = L.Value, Name = L.Key });

                            string groupName = "";
                            if (ActionParameters.GetInt("type") > 20)
                            {
                                switch (ActionParameters.GetInt("type")) {
                                    case 25:
                                        groupName = "Listing Marketing";
                                        break;
                                    case 1000:
                                        groupName = "Xcelerate Library";
                                        break;
                                    case 1010:
                                        groupName = "SIR Branding";
                                        break;
                                }
                                var oneGroupTemplate = new
                                {
                                    groupname = groupName,
                                    templates = templates.Select(
                                            T => new { id = T.IdEmailTemplate, name = T.Name })
                                };
                                actionResult = new ProcessActionResult
                                {
                                    Status = true,
                                    Message = "",
                                    Data =
                                    new
                                    {
                                        contacts = contacts,
                                        groups = gr,
                                        statusgroups = statusgroup,
                                        templates = temps.ToArray(),
                                        tempgroups = oneGroupTemplate,                                        
                                        taggroups = allTags.Select(T => new { IdTag = T, Name = T }).ToArray(),
                                        predefinedtaggroups = predefinedTags.Select(T => new { IdTag = T, Name = T }).ToArray().ToArray(),
                                        leadtypegroups = lt,
                                        agents = (curLoginUser.UserType == UserType.Broker)
                                                                   ? curLoginUser.GetRegisteredAgents().Where(A => !String.IsNullOrEmpty(A.Token)).Select(A => new { AgentId = A.AgentId, AgentName = A.AgentName }).ToArray()
                                                                   : null
                                    }
                                };

                            }
                            else
                            {
                                actionResult = new ProcessActionResult
                                {
                                    Status = true,
                                    Message = "",
                                    Data =
                                    new
                                    {
                                        contacts = contacts,
                                        groups = gr,
                                        statusgroups = statusgroup,
                                        templates = temps.ToArray(),
                                        tempgroups = grouppedTemplates,
                                        taggroups = allTags.Select(T => new { IdTag = T, Name = T }).ToArray(),
                                        predefinedtaggroups = predefinedTags.Select(T => new { IdTag = T, Name = T }).ToArray().ToArray(),
                                        leadtypegroups = lt,
                                        agents = (curLoginUser.UserType == UserType.Broker)
                                                                   ? curLoginUser.GetRegisteredAgents().Where(A => !String.IsNullOrEmpty(A.Token)).Select(A => new { AgentId = A.AgentId, AgentName = A.AgentName }).ToArray()
                                                                   : null
                                    }
                                };
                            }
                            

                            

                            
                        }
                        catch(Exception ex)
                        {
                            actionResult = new ProcessActionResult{Status = false, Message="Error retrieving leads, groups and contacts. Please retry."};
                            ExceptionLogger.LogException(new CRMException(String.Format("GetLeadsGroupsContacts {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Add Activity, notes
                case PageAction.AddLeadActivity:
                
                    try
                    {

                        Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead==null || ActionParameters.GetInt("activitytype") == 0)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
                        }
                        else
                        {
                            actionResult = curLoginUser.ProcessAction(PageAction.AddLeadActivity, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                       
                        }
                        
                        
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(String.Format("lead add note {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
                    }
                    break;
                #endregion
                #region Detail
                case PageAction.Detail:
                    {
                        string leadFlag = ActionParameters.GetString("flag");
                        bool filterByFlag = (!String.IsNullOrEmpty(leadFlag) && curLoginUser.IdPermissionGroup == 1050);                                                                                                                     //List<LeadWrapper> myleads = leadResult.Select(L => L.ToWrapper()).ToList() ;

                        if (ActionParameters.GetInt("idlead") > 0)
                        {
                            Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                            
                            if (lead==null || (filterByFlag && !lead.Flag.ToLower().Contains(leadFlag.ToLower())))
                            {
                                //set error 500
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                            else
                            {
                                Contact c = curLoginUser.GetContact(lead.IdContact);
                                if(c!=null )
                                {
                                    lead.ExtraInfo = c.ExtraInfo;
                                }
                                lead.ContactListings = LeadController.GetContactListings(lead.IdLead, curLoginUser.Website).ToArray();
                                lead.ChildContacts = ContactController.GetChildContacts(lead.IdContact).ToArray();
                                //lead.Campaigns = CampaignController.GetCampaignsByIdLead(lead.IdLead, curLoginUser.Token).ToArray();
                                lead.ListingSearchCampaigns =
                                    CampaignController.GetListingSearchCampaignsByIdLead(lead.IdLead, curLoginUser.Token).ToArray();
                                lead.DripMarketingCampaigns = CampaignController.GetDripMarketingCampaignsByIdLead(lead.IdLead, curLoginUser.Token).ToArray();
                                lead.ContactListingsCount = lead.ContactListings.Length;
                                if (lead.IsRegistered)
                                {
                                    lead.SavedListings =
                                    LeadController.GetSavedEntries(EntryType.Listing, lead.IdUser, curLoginUser.Website)
                                        .ToArray();

                                    if (lead.SavedListings.Length > 0)
                                    {
                                        List<SavedEntry> viewedListings =
                                            lead.SavedListings.Where(l => !l.IsSaved).ToList();

                                       List<string> savedIds =
                                            lead.SavedListings.Where(l => l.IsSaved).Select(l => l.IdListing).ToList();


                                        string ids = String.Join(",", (from s in viewedListings where !savedIds.Contains(s.IdListing) select s.IdListing).ToArray());

                                        List<Listing> temp = ListingController.GetListingsByIds(ids,curLoginUser.Website, Pipeline.ExpiredListings);

                                        foreach(Listing l in temp)
                                        {
                                            SavedEntry s =
                                                lead.SavedListings.FirstOrDefault(m => m.IdListing == l.IdListing && String.IsNullOrEmpty(m.Title));
                                            if (s != null)
                                            {
                                                s.Title = s.GetTitle(l);
                                                s.DisplayTitle = s.GetTitle(l);
                                                s.Channel = l.PriceUnformatted >= 50000? "sales" : "rentals";
                                            }
                                        }
                                        lead.SavedListings = lead.SavedListings.Where(x => !String.IsNullOrEmpty(x.Title)).ToArray();
                                        lead.SavedListingsCount = lead.SavedListings.Count();
                                    }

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

                                List<ActivityType> lookup = curLoginUser.GetAllActivityType();
                                    
                                List<Activity> activities = LeadController.GetLeadActivities(lead.IdLead, curLoginUser.Configuration.GetBool("enableGTS"), curLoginUser.Token);
                                foreach (Activity act in activities)
                                {
                                    ActivityType activity =
                                      lookup.FirstOrDefault(A => A.Type == Convert.ToInt32(act.Type));
                                    //assume there will be valid activity 
                                    List<AgentInfo> myagents = curLoginUser.BrokerAgents;
                                    AgentInfo agentInfo =
                                    LeadManagementHelper.AgentLookupById(myagents, act.IdAgent);
                                    if(act.Type == 1 )
                                    {
                                        act.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
                                        act.DisplayType = activity.Description + " to " + act.AgentName;

                                    }
                                    else
                                    {
                                        act.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "Admin" : agentInfo.AgentName;
                                        act.DisplayType = String.Format("[{0}] {1} {2}", act.AgentName, activity.Description,(act.ContactName != "") ? " - " + act.ContactName : "" );
                                        
                                    }
                                    act.Description = activity.Description;
                                }
                                lead.Activities = activities.ToArray();

                                if (curLoginUser.Configuration.GetBool("enableLeadCalendar"))
                                {
                                    var list = curLoginUser.GetCalendarEvents().Where(C => C.IdLead == lead.IdLead).ToList();
                                    list.Sort(
                                        new Comparison<CalendarEvent>(
                                            (X, Y) =>
                                            DateTime.Compare(Convert.ToDateTime(Y.StartDate), Convert.ToDateTime(X.StartDate))));
                                    lead.CalendarEvents = list.ToArray();
                                }
                                else
                                {
                                    lead.CalendarEvents = new CalendarEvent[0];
                                }
                                actionResult = new ProcessActionResult {Status = true, Data = new {lead = lead}};
                                returnValue = LeadManagementHelper.Serialize(actionResult);
                            }
                            
                        }
                        else
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters for action");
                        }
                        break;
                    }
                #endregion
                #region GetMPSEmailById
                case PageAction.GetMPSEmailById:
                    {
                        LogMPSEmail email = curLoginUser.GetMPSEmailById(ActionParameters.GetInt("idEmail"));
                       
                        actionResult = new ProcessActionResult { Status = (email != null), Data = new { logMPSEmail = email } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Reassign, Update, Delete, ConvertToCustomer,UpdateLeadStatus
                case PageAction.ReassignLead:
                case PageAction.Update:
                case PageAction.DeleteLead:               
                case PageAction.UpdateLeadStatus:
                    {
                        Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead == null)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                        }
                        else
                        {
                            actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        break;

                    }
                case PageAction.DeleteLeads:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.XcelerateConnect:
                {
                        Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead == null)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                        }
                        else
                        {
                            string recommendedLeadToken = lead.RecommendedLeadToken;
                            actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                            if (string.IsNullOrEmpty(recommendedLeadToken))
                            {
                                lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                                recommendedLeadToken = lead.RecommendedLeadToken;

                            }
                            actionResult.Data = new {RecommendedLeadToken = recommendedLeadToken};
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        
                        }
                        break;
                    }

                case PageAction.AddLeadListingAssociation:
                case PageAction.CreateLead:
                case PageAction.ImportLead:  //TODO - to be removed the functionality is being moved to utility
                {
                    actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }


                #endregion
                #region GetSmsTemplates
                case PageAction.GetSmsTemplates:
                    {
                        //
                        List<SmsTemplate> smsTemplates = curLoginUser.GetSmsTemplates();
                        break;
                    }
                #endregion
                #region ViewAllPortfolioUsers
                case PageAction.ViewAllPortfolioUsers:
                    {
                        if(curLoginUser.UserType == UserType.Agent)
                        {
                            //not permitted
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - view all portfolio users not allowed to agent account");

                        }
                      
                        //Stopwatch sw = Stopwatch.StartNew();
                        List<MyPortfolioUser> users = new List<MyPortfolioUser>();
                       
                        if(Session["PortfolioUsers"] != null)
                        {
                            users = (List<MyPortfolioUser>)(Session["PortfolioUsers"]);
                        }
                        else
                        {
                            users = curLoginUser.GetPortfolioUsers();
                            foreach (MyPortfolioUser u in users)
                            {
                                List<AgentInfo> myagents = curLoginUser.BrokerAgents;
                                
                                    AgentInfo agentInfo =
                                    LeadManagementHelper.AgentLookupById(myagents, u.IdAgent);
                                    u.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "" : agentInfo.AgentName;
                                
                            }
                            Session["PortfolioUsers"] = users;
                        }

                        //sw.Stop();
                        //ExceptionLogger.LogException(new CRMException(String.Format("Total time (ms): {0}", sw.ElapsedMilliseconds)));

                        int recordOffset = ActionParameters.GetInt("recordoffset");
                        bool lastPage = (users.Count - recordOffset <= 10);
                        int count = users.Count;
                        int next = (!lastPage) ? 10 : users.Count - recordOffset;
                        //Stopwatch sl = Stopwatch.StartNew();
                        users = users.Skip(recordOffset).Take(next).ToList();
                        //sl.Stop();
                        //ExceptionLogger.LogException(new CRMException(String.Format("Total time linq (ms): {0}", sl.ElapsedMilliseconds)));

                        ProcessActionResult result = new ProcessActionResult
                                                         {
                                                             Status = true,
                                                             Message = "",
                                                             Data = new
                                                                        {
                                                                            Users = users.ToArray(), 
                                                                            FirstPage = (recordOffset == 0), 
                                                                            LastPage = lastPage, 
                                                                            TotalCount = count
                                                                        }
                                                         };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region ConvertPortfolioUserToLead
                case PageAction.ConvertPortfolioUserToLead:
                    {
                        int idLead = -1;
                        if(ActionParameters.Exists("IdUser"))
                        {
                            idLead = curLoginUser.ConvertPortfolioUserToLead(ActionParameters.GetInt("IdUser"));
                        }

                        if (idLead > 0)
                            Session["PortfolioUsers"] = null; //force refresh cache to reflect new converted users.

                        returnValue = LeadManagementHelper.Serialize((idLead > 0) ? new ProcessActionResult { Status = true, Message = "", Data = new {IdLead=idLead} } : new ProcessActionResult { Status = false, Message = "Error", Data = null });
                        break;
                    }
                    #endregion
                #region LeadRouting
                case PageAction.GetLeadRoutingList:
                    if (curLoginUser.UserType == UserType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    curLoginUser.GetLeadRoutingList();
                    //no return ?
                    break;
                case PageAction.StartLeadRouting:
                    if (curLoginUser.UserType == UserType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    bool stat = LeadController.StartLeadRouting(ActionParameters.GetInt("idlead"));

                    actionResult = new ProcessActionResult { Status = stat, Message = stat ? "" : "Error starting lead routing" };                    
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                case PageAction.GetLeadRouting:
                
                    if ( curLoginUser.UserType == UserType.Agent)
                    {
                       HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    LeadRouting lRouter = curLoginUser.GetLeadRouting();
                    List<KeyValuePair<int, string>> routingTypes = curLoginUser.GetLeadRoutingType();
                    actionResult = new ProcessActionResult { Status = true, Data = new { routing = lRouter, routingType = routingTypes.ToArray() } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                case PageAction.GetAgentsOnDuty:
                    LeadRouting routingconfig = curLoginUser.GetLeadRouting();
                    //List<string> agentlist = routingconfig.RoutingAgentList;

                    actionResult = new ProcessActionResult { Status = true, Data = new { routingConfig = routingconfig } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                case PageAction.UpdateLeadRouting:
                    if (curLoginUser.UserType == UserType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot update lead routing");
                    }
                    
                    returnValue = LeadManagementHelper.Serialize(curLoginUser.ProcessAction(Action, ActionParameters));
                    break;
                case PageAction.RequestFloorDuty:
                    if (curLoginUser.UserType == UserType.Broker)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot request floor duty");
                    }

                    returnValue = LeadManagementHelper.Serialize(curLoginUser.ProcessAction(Action, ActionParameters));
                    break;
                case PageAction.GetFloorDutySchedule:
                    List<FloorDuty> floordutySchedule = curLoginUser.GetFloorDutySchedule();
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Message = "", Status = true, Data = new { floorDutySchedule = floordutySchedule.ToArray() } });
                   
                   break;

                #endregion
                #region GetLeadStatusTypeAndFlag:
                case PageAction.GetLeadStatusTypeAndFlag:
                    returnValue = string.Format("{{ \"Status\" : \"{0}\", \"leadConfig\" : {1} }}", (!String.IsNullOrEmpty(curLoginUser.Configuration.JSONConfiguration)) ? "true" : "false", curLoginUser.Configuration.JSONConfiguration);
                    break;
                #endregion
                #region RequestLeadUpdate
                case PageAction.RequestLeadUpdate:
                    if (curLoginUser.UserType == UserType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    bool status = LeadController.RequestLeadUpdate(ActionParameters.GetInt("idlead"), ActionParameters.GetString("comments"));
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult {Status = status});
                    break;
                #endregion
                #region ForwardLead
                case PageAction.ForwardLead:
                    if (curLoginUser.UserType == UserType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot forward lead");
                    }
                    bool forwardLeadStatus = curLoginUser.ForwardLead(ActionParameters.GetInt("idlead"), ActionParameters.GetString("email"));
                    //TODO: should I email the lead info - any particular format, or we will do it on scheduled mailer process?
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = forwardLeadStatus });
                    
                    break;
                #endregion
                #region GetCustomerInfo
                case PageAction.GetCustomerInfo:
                    CustomerInfo info = curLoginUser.GetCustomerInfo(ActionParameters.GetInt("idlead"));
                    actionResult = new ProcessActionResult {Status = true, Data = new {customerInfo = info}};
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                #endregion
                #region GetLeadReferralInfo
                case PageAction.GetLeadReferralInfo:
                    LeadReferralInfo lrinfo = curLoginUser.GetLeadReferralInfo(ActionParameters.GetInt("idlead"));
                    actionResult = new ProcessActionResult { Status = true, Data = new { learReferralInfo = lrinfo } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                #endregion
                #region UpdateCustomerInfo
                case PageAction.UpdateCustomerInfo:
                case PageAction.UpdateLeadReferralInfo:
                    returnValue = LeadManagementHelper.Serialize(curLoginUser.ProcessAction(Action, ActionParameters));
                    break;
                #endregion


        
            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }

     }

}
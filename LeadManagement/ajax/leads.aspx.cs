using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.InternalClasses;
using LeadManagement.Utilities;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
    public class CurrentUserLeads : BaseAjaxPage
    {
		public IConfigurationBL ConfigurationBL { get; set; }

        protected override void OnLoad(EventArgs E)
        {
	        var currentUser = AuthenticationManager.CurrentUser;

			base.OnLoad(E);
            string returnValue = "";
            bool Status = false;

            ProcessActionResult actionResult;
	        switch (Action)
	        {
			    #region GetLeadEmailContext

		        case PageAction.GetLeadEmailContext:
		        {

			        if (ActionParameters.GetInt("idlead") > 0)
			        {
				        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
				        if (lead == null)
				        {
					        //set error 500
					        HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
				        }
				        else
				        {
					        Dictionary<string, object> leadContext = ContactController.GetContactContext(Convert.ToString(lead.IdContact));
					        actionResult = new ProcessActionResult
					        {
						        Status = true,
						        Data = new {leadcontext = leadContext, user = UserController.GetRenderContext()}
					        };
					        returnValue = LeadManagementHelper.Serialize(actionResult);
				        }

			        }
			        else
			        {
				        HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters for action");
			        }
			        break;
		        }

                #endregion

                #region ViewAll, LeadLookup

                case PageAction.LeadLookup:
		        {
			        var match = ActionParameters.GetString("match");
			        
			        List<Lead> leadsresult = LeadController.GetLeads(Mode:0);

			        ProcessActionResult lookupresult = new ProcessActionResult
			        {
				        Status = true,
				        Data =
					        new
					        {
						        leads = leadsresult.Where(
							        L => L.Name.ToLower().Contains(match.ToLower())).Select(L => L)
					        }
			        };
			        returnValue =
				        LeadManagementHelper.Serialize(lookupresult);
			        break;
		        }

		        case PageAction.ViewAll:
		        {
			        int mode = ActionParameters.GetInt("mode");
                        //List<Lead> leadResult = LeadController.GetLeads(mode, ActionParameters.GetString("idleads"));
                        //List<Lead> leadResult = LeadController.GetLeads(mode, ActionParameters.GetString("idleads"));
                        /*var leadsResult = ContactController.GetContacts(IdAgent: ActionParameters.GetString("agentId")
                                                                        , IdContactGroup: ActionParameters.GetIntOrNull("contactGroupId")
                                                                        , Tag: ActionParameters.GetString("tag")
                                                                        , RecordsFrom: ActionParameters.GetInt("from")
                                                                        , RecordsTo: ActionParameters.GetIntOrNull("to")
                                                                        , OrderBy: ActionParameters.GetString("orderBy")
                                                                        , OrderAscending: ActionParameters.GetBoolorNull("orderAscending") ?? false
                                                                        , SearchTerm: ActionParameters.GetString("searchTerm")
                                                                        , IncludeCompanyDetails: ActionParameters.GetBoolorNull("includeCompanyDetails")
                                                                        , IncludeLeadDetails: ActionParameters.GetBoolorNull("IncludeLeadDetails")
                                                                    );

                            // remove extra info from results page
                            actionResult = new ProcessActionResult
                            {
                                Message = "",
                                Status = true,
                                Data = new
                                {
                                    leads = (List<Lead>)leadsResult.Data,
                                    totalResults = leadsResult.TotalResults,
                                    draw = ActionParameters.GetInt("draw")
                                }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            */
                    var leads = ContactController.GetContacts(RecordsTo: 100000, IncludeLeadDetails: true );
                    List<Lead> leadResult = (List<Lead>)leads.Data;

                    string leadFlag = ActionParameters.GetString("flag");
                    bool filterByFlag = (!String.IsNullOrEmpty(leadFlag) && currentUser.RecordType != RecordType.Agent && currentUser.IdPermissionGroup == 1050);                                                                                                                     //List<LeadWrapper> myleads = leadResult.Select(L => L.ToWrapper()).ToList() ;
                    List<string> flags = new List<string>();
                   

                    if (filterByFlag)
                    {
                        flags = leadFlag.Contains(",") ? leadFlag.ToLower().Split(',').ToList<string>() : new List<string> { leadFlag.ToLower() };                            
                    }

                    if (mode > 0)
			        {
				        List<AgentInfo> myagents = UserController.GetAgents();
				           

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

                       
                    List<LeadWrapper> myleads =
				    leadResult.Where(L => (filterByFlag ? flags.Any(s => L.Flag.ToLower().Contains(s)) : true))
					    .Select(L => L.ToWrapper())
					    .ToList();
			  
			        returnValue =
				        LeadManagementHelper.Serialize(new ProcessActionResult {Data = new {leads = myleads}, Status = true});

			        break;

		        }

			    #endregion

			    #region GetChildContacts

		        case PageAction.GetChildContacts:
		        {
			        if (ActionParameters.GetInt("idlead") > 0)
			        {
				        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
				        if (lead == null)
				        {
					        //set error 500
					        HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized lead");
				        }
				        else
				        {
					        lead.ChildContacts = ContactController.GetChildContacts(lead.IdContact).ToArray();
					        returnValue =
						        LeadManagementHelper.Serialize(new ProcessActionResult
						        {
							        Message = "",
							        Status = true,
							        Data = new {childContacts = lead.ChildContacts}
						        });
				        }
			        }

			        break;
		        }

				#endregion

				#region GetContacts

				case PageAction.GetContacts:
		        {
			        try
			        {
                            // get contacts
                            bool onlyleads = false;
                            string orderBy = ActionParameters.GetString("searchTerm");
                            if (!String.IsNullOrEmpty(ActionParameters.GetString("contactType")) &&
                           ActionParameters.GetString("contactType") == "leads")
                            {
                                onlyleads = true;
                                orderBy = "IdLead";
                            }
                            string searchterm = String.IsNullOrEmpty(ActionParameters.GetString("searchTerm")) ? null : ActionParameters.GetString("searchTerm");
                            string idagent = String.IsNullOrEmpty(ActionParameters.GetString("IdAgent")) ? null : ActionParameters.GetString("IdAgent");
                        var contactsResult = ContactController.GetContacts(SearchTerm: searchterm, OrderBy:orderBy, IdAgent: idagent, IncludeCompanyDetails: ActionParameters.GetBoolorNull("includeCompanyDetails"), IncludeLeadDetails: ActionParameters.GetBoolorNull("IncludeLeadDetails"));
				        var allContacts = ((List<Contact>) contactsResult.Data).AsEnumerable();

				        // if only contacts that are leads, filter non-lead contacts
				        if (onlyleads)
					        allContacts = allContacts.Where(Contact => Contact.IdLead > 0);

				        // build the response object for contacts
				        var contacts = allContacts.Select(Contact => new
				        {
					        Name = String.Format("{0} [{1}]", Contact.Name, (Contact.Emails.Count>0 ? Contact.Emails.Where(e => e.Primary).FirstOrDefault().Email:"")),
					        Contact.IdContact,
					        Contact.IdLead
				        }).ToArray();


				        // build response
				        actionResult = new ProcessActionResult
				        {
					        Status = true,
					        Message = "",
					        Data =
						        new
						        {
							        contacts,
							        totalContactsCount = contactsResult.TotalResults,
						        }
				        };
			        }
			        catch (Exception ex)
			        {
				        actionResult = new ProcessActionResult
				        {
					        Status = false,
					        Message = "Error retrieving contacts. Please retry."
				        };
				        ExceptionLogger.LogException(
					        new CRMException(String.Format("GetContacts {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
			        }

			        returnValue = LeadManagementHelper.Serialize(actionResult);
			        break;
		        }

				#endregion

			    #region GetWizardContext

		        case PageAction.GetWizardContext:
		        {
			        try
			        {
				        // get contact tags
 						string IdAgent = ActionParameters.GetString("IdAgent"); 
				        var contactTags = ContactController.GetContactTags(IdAgent).Select(ContactTag => new { IdTag = ContactTag.Key, Name = ContactTag.Key });

				        // get predefined tags
				        var predefinedTags = ContactController.GetPredefinedTagValues().Select(PredefinedTag => new { IdTag = PredefinedTag, Name = PredefinedTag } ).ToList();

				        // remove empty tags and predefined tags from the list of user's contact tags
				        contactTags =
					        contactTags.Where(
						        ContactTag => !string.IsNullOrEmpty(ContactTag.Name) && !predefinedTags.Any(PredefinedContactTag => PredefinedContactTag.Name.Equals(ContactTag.Name)));

				        // order the list of contact tags by name
				        contactTags = contactTags.OrderBy(ContactTag => ContactTag.Name);



				        // get contact groups
				        var contactGroups = ContactController.GetContactGroups(IdAgent).Select(ContactGroup => new
				        {
					        IdGroup = ContactGroup.IdContactGroup,
					        ContactGroup.Name,
					        ContactGroup.IsShared
				        });


                            // get lead status
                           

                            var leadStatuses = UserController.GetLeadStatus().Select(LeadStatus => new
				        {
					        Name = LeadStatus.Key,
					        IdStatusGroup = LeadStatus.Value
				        });


				        // get templates
				        var templates = TemplateController.GetTemplates(ActionParameters.GetInt("type")).Select(Template => new
				        {
					        id = Template.IdEmailTemplate,
					        name = Template.Name,
					        groupId = Template.IdEmailTemplateGroup
				        }).ToArray();
				        // templates.Insert(0, new { id = 0, name = "[Blank]"});


				        // get the template groups, and build them to reference the templates
				        var templateGroups = TemplateController.GetEmailTemplateGroups().Select(
					        TemplateGroup => new
					        {
						        groupname = TemplateGroup.Key,
						        templates = templates.Where(Template => Template.groupId == TemplateGroup.Value)
					        })
					        .Where(TemplateGroup => TemplateGroup.templates.Any());

				        // gets the values for lead type
				        var leadTypes = UserController.GetLeadType().Select(LeadType => new
				        {
					        IdLeadType = LeadType.Value,
					        Name = LeadType.Key
				        });


				        // if type greater than 20
				        if (ActionParameters.GetInt("type") > 20)
				        {
					        // build a custom group name based on type
					        string groupName;
					        switch (ActionParameters.GetInt("type"))
					        {
						        case 25:
							        groupName = "Listing Marketing";
							        break;
						        case 1000:
							        groupName = "Xcelerate Library";
							        break;
						        case 1010:
							        groupName = "SIR Branding";
							        break;
						        default:
							        groupName = "";
							        break;
					        }

					        // build a new collection of template groups
					        templateGroups = new[]
					        {
						        new
						        {
							        groupname = groupName,
							        templates = templates.AsEnumerable()
						        }
					        };
				        }

				        actionResult = new ProcessActionResult
				        {
					        Status = true,
					        Message = "",
					        Data =
						        new
						        {
							        groups = contactGroups,
							        statusgroups = leadStatuses,
							        templates,
							        templateGroups,
							        tagGroups = contactTags,
							        predefinedTagGroups = predefinedTags,
							        leadtypegroups = leadTypes,
							        agents = currentUser.RecordType != RecordType.Agent
                                        ? UserController.GetRegisteredAgents()
                                            .Where(AgentInfo => !string.IsNullOrEmpty(AgentInfo.Token))
									        .Select(AgentInfo => new {AgentInfo.AgentId, AgentInfo.AgentName})
								        : null
						        }
				        };
			        }
			        catch (Exception ex)
			        {
				        actionResult = new ProcessActionResult
				        {
					        Status = false,
					        Message = "Error retrieving leads, groups and contacts. Please retry."
				        };
				        ExceptionLogger.LogException(
					        new CRMException(String.Format("GetWizardContext {0}", LeadManagementHelper.Serialize(ActionParameters)),
						        ex));
			        }

			        returnValue = LeadManagementHelper.Serialize(actionResult);
			        break;
		        }

                #endregion

                #region Add Activity, notes

                case PageAction.AddLeadActivity:
                
                    try
                    {

                        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead==null || ActionParameters.GetInt("activitytype") == 0)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
                        }
                        else
                        {
                            bool addLeadActStatus = LeadController.AddLeadActivity(
                                ActionParameters.GetInt("idlead"),
                                ActionParameters.GetInt("activitytype"),
                                string.IsNullOrEmpty(ActionParameters.GetString("comments"))
                                ? ""
                                : ActionParameters.GetString("comments"),
                                ActionParameters.Exists("idcontact")
                                ? ActionParameters.GetInt("IdContact")
                                : -1,
                                ActionParameters.GetString("idrecord"));
                            
                            actionResult = new ProcessActionResult()
                            {
                                Status = addLeadActStatus,
                                Message = !addLeadActStatus ? "Error Adding Lead Activity" : "",
                                Data = new { lead = LeadController.GetLead(ActionParameters.GetInt("idlead")) }
                            };
                            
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
                        
                        bool filterByFlag = (!String.IsNullOrEmpty(leadFlag) && currentUser.RecordType != RecordType.Agent && currentUser.IdPermissionGroup == 1050);                                                                                                                     //List<LeadWrapper> myleads = leadResult.Select(L => L.ToWrapper()).ToList() ;
                        List<string> flags;
                        bool leadflagmatch = false;
						if (ActionParameters.GetInt("idlead") <= 0)
						{
							// set error 500
							HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters for action");
							return;
						}
                           
                        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
                        if (filterByFlag)
                        {
                            flags = leadFlag.Contains(",") ? leadFlag.ToLower().Split(',').ToList<string>() : new List<string> { leadFlag.ToLower() };
                            leadflagmatch = flags.Any(s => lead.Flag.ToLower().Contains(s));
                        }
                            
                        if (lead == null || (filterByFlag && !leadflagmatch))
                        {
                            // set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
							return;
                        }

                        Contact contact = ContactController.GetContact(lead.IdContact);
                        if(contact != null)
                        {
                            lead.ExtraInfo = contact.ExtraInfo;
                        }
                                
						lead.ContactListings = LeadController.GetContactListings(lead.IdLead, currentUser.Website).ToArray();
                        lead.ChildContacts = ContactController.GetChildContacts(lead.IdContact).ToArray();
                        lead.ListingSearchCampaigns = CampaignController.GetListingSearchCampaignsByIdLead(lead.IdLead, currentUser.Token).ToArray();
                        lead.DripMarketingCampaigns = CampaignController.GetDripMarketingCampaignsByIdLead(lead.IdLead).ToArray();
                        lead.ContactListingsCount = lead.ContactListings.Length;
                                
						if (lead.IsRegistered)
                        {
                            lead.SavedListings =
                            LeadController.GetSavedEntries(EntryType.Listing, lead.IdUser, currentUser.Website)
                                .ToArray();

                            if (lead.SavedListings.Length > 0)
                            {
                                List<SavedEntry> viewedListings =
                                    lead.SavedListings.Where(L => !L.IsSaved).ToList();

                                List<string> savedIds =
                                    lead.SavedListings.Where(L => L.IsSaved).Select(L => L.IdListing).ToList();


                                string ids = String.Join(",", (from s in viewedListings where !savedIds.Contains(s.IdListing) select s.IdListing).ToArray());

                                List<Listing> temp = ListingController.GetListingsByIds(ids,currentUser.Website, Pipeline.ExpiredListings);

                                foreach(Listing l in temp)
                                {
                                    SavedEntry s =
                                        lead.SavedListings.FirstOrDefault(M => M.IdListing == l.IdListing && String.IsNullOrEmpty(M.Title));
                                    if (s != null)
                                    {
                                        s.Title = s.GetTitle(l);
                                        s.DisplayTitle = s.GetTitle(l);
                                        s.Channel = l.PriceUnformatted >= 50000? "sales" : "rentals";
                                    }
                                }
                                lead.SavedListings = lead.SavedListings.Where(X => !String.IsNullOrEmpty(X.Title)).ToArray();
                                lead.SavedListingsCount = lead.SavedListings.Count();
                            }

                            lead.SavedSearches =
                            LeadController.GetSavedEntries(EntryType.Search, lead.IdUser, currentUser.Website).ToArray();
                            lead.SavedSearchesCount = lead.SavedSearches.Length;
                        }
                        else
                        {
                            lead.SavedListingsCount = 0;
                            lead.SavedSearchesCount = 0;
                        }

                        List<ActivityType> lookup = LeadController.GetAllActivityType();
						List<AgentInfo> myagents = UserController.GetBrokerAgents();
						List<Activity> activities = LeadController.GetLeadActivities(lead.IdLead, FeatureConfiguration.IsFeatureEnabled("enableGTS"));

                        foreach (Activity act in activities)
                        {
                            ActivityType activity = lookup.FirstOrDefault(A => A.Type == Convert.ToInt32(act.Type));
                            AgentInfo agentInfo = LeadManagementHelper.AgentLookupById(myagents, act.IdAgent);
                                    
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

                        if (FeatureConfiguration.IsFeatureEnabled("enableLeadCalendar"))
                        {
                            var list = CalendarController.GetCalendarEvents().Where(C => C.IdLead == lead.IdLead).ToList();
                            list.Sort(new Comparison<CalendarEvent>( (X, Y) => DateTime.Compare(Convert.ToDateTime(Y.StartDate), Convert.ToDateTime(X.StartDate))));
                            lead.CalendarEvents = list.ToArray();
                        }
                        else
                        {
                            lead.CalendarEvents = new CalendarEvent[0];
                        }

                        actionResult = new ProcessActionResult {Status = true, Data = new {lead = lead}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                #endregion

                #region GetMPSEmailById
                case PageAction.GetMPSEmailById:
                    {
                        LogMPSEmail email = LeadController.GetMPSEmailById(ActionParameters.GetInt("idEmail"));
                       
                        actionResult = new ProcessActionResult { Status = (email != null), Data = new { logMPSEmail = email } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion

                #region Reassign, Update, Delete, ConvertToCustomer,UpdateLeadStatus
                
                case PageAction.Update:
                    {
                        bool success = LeadController.UpdateLead(ActionParameters.GetInt("idlead"),
                            ActionParameters.GetString("name"),
                            ActionParameters.GetString("email"),
                            ActionParameters.GetString("phone"),
                            ActionParameters.GetString("comments"),
                            ActionParameters.GetInt("leadstatus"),
                            ActionParameters.GetInt("leadtype"),
                            ActionParameters.GetString("LeadFlag"));


                        actionResult  =  new ProcessActionResult
                        {
                            Status = success,
                            Message = success ? "" : "Error Editing Lead",
                            Data = new { lead = LeadController.GetLead(ActionParameters.GetInt("idlead")) }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ReassignLead:
                    {
                        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead == null)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                        }
                        else
                        {
                            if (!LeadController.IsAuthorizedReassignAgentLead())
                            {
                                actionResult = new ProcessActionResult
                                {
                                    Status = false,
                                    Message = "ErrorAuthorizingAction"
                                };

                                returnValue = LeadManagementHelper.Serialize(actionResult);
                                
                            }else
                            {
                                bool reassignStatus = LeadController.ReassignAgentLead(
                                    ActionParameters.GetInt("idlead"),
                                    ActionParameters.GetString("idagent"),
                                    ActionParameters.GetString("comments"),
                                    string.IsNullOrEmpty(ActionParameters.GetString("ShouldNotifyAgentByEmail")) ? "Y" : ActionParameters.GetString("ShouldNotifyAgentByEmail"));

                                actionResult = new ProcessActionResult
                                {
                                    Status = reassignStatus,
                                    Message = "",
                                    Data = new { lead = LeadController.GetLead(ActionParameters.GetInt("idlead")) }
                                };
                                returnValue = LeadManagementHelper.Serialize(actionResult);
                            }
                            
                           
                        }
                        break;
                    }
                case PageAction.DeleteLead:
                    {
                        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead == null)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                        }
                        else
                        {
                           
                            var markAsSpam = !string.IsNullOrEmpty(ActionParameters.GetString("markAsSpam")) && ActionParameters.GetString("markAsSpam") == "Yes";
                            bool statusDeleted = LeadController.DeleteLead(ActionParameters.GetInt("idlead"), ActionParameters.GetInt("idcontact"), markAsSpam);
                            actionResult =  new ProcessActionResult
                            {
                                Status = statusDeleted,
                                Message = statusDeleted ? "Lead has been deleted " + (markAsSpam ? " and marked as spam" : "") : "Error deleting lead"
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        break;

                    }



                case PageAction.UpdateLeadStatus:
                    {
                        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead == null)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                        }
                        else
                        {
                            bool updateStatus = LeadController.UpdateLeadStatus(ActionParameters.GetInt("IdLead"),
                            ActionParameters.GetInt("leadstatus"),
                            ActionParameters.GetString("Reason"),
                            ActionParameters.GetString("Competitor"),
                            ActionParameters.GetString("Comments"));
                            actionResult = new ProcessActionResult
                            {
                                Status = updateStatus,
                                Message = updateStatus ? "" : "Success converting the lead",
                                Data = null
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        break;
                    }
                #region DeleteLeads
                case PageAction.DeleteLeads:
                    {
                        var leadstodelete = ActionParameters.GetString("idleads").Contains(",")
                            ? ActionParameters.GetString("idleads").Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                            : new[] { ActionParameters.GetString("idleads") };
                        var statusDeleteLeads = true;

                        foreach (var l in leadstodelete)
                        {
                            statusDeleteLeads = LeadController.DeleteLead(Convert.ToInt32(l), 0);
                        }

                        actionResult = new ProcessActionResult
                        {
                            Status = statusDeleteLeads,
                            Message = statusDeleteLeads ? "Leads have been deleted" : "Error deleting some leads"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                
                case PageAction.AddLeadReferralSources:
                    {
                        bool statusAction = LeadController.AddLeadReferralSources(ActionParameters.GetString("Sources"));

                       
                        actionResult =  new ProcessActionResult() {
                            Status = statusAction,
                            Message = statusAction ? "" : "Error Adding Lead Referral Sources"
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
               
                case PageAction.AddLeadReferralInfo:
                    {
                        Status = LeadController.AddLeadReferralInfo(
                            ActionParameters.GetInt("IdLead"),
                            ActionParameters.GetString("Date"),
                            ActionParameters.GetString("ReferralSource"),
                            ActionParameters.GetString("ReferralAgent"),
                            ActionParameters.GetString("ReceivingBroker"),
                            ActionParameters.GetString("BrokerContact"),
                            ActionParameters.GetString("PhoneNo"),
                            ActionParameters.GetString("ClientName"),
                            ActionParameters.GetString("ClientPhoneNo"),
                            ActionParameters.GetString("Service"),
                            ActionParameters.GetString("Address"),
                            ActionParameters.GetString("Category"),
                            ActionParameters.GetDecimalOrNull("AgentFee"),
                            ActionParameters.GetString("FollowUp"),
                            ActionParameters.GetDecimalOrNull("ReferralDueOut"),
                            ActionParameters.GetString("Notes"),
                            ActionParameters.GetString("Status"),
                            ActionParameters.GetDecimalOrNull("ContractPrice"),
                            ActionParameters.GetString("ClosingDate"),
                            ActionParameters.GetDecimalOrNull("SalePrice"),
                            ActionParameters.GetDecimalOrNull("ActionCommission"),
                            ActionParameters.GetDecimalOrNull("ReferralReceived"),
                            ActionParameters.GetDecimalOrNull("ReferralPaidOut"),
                            ActionParameters.GetString("Property"),
                            ActionParameters.GetDecimalOrNull("PaidToCartus"),
                            ActionParameters.GetDecimalOrNull("PaidToAgent"),
                            ActionParameters.GetString("CheckMailed"),
                            ActionParameters.GetIntOrNull("ReferralType"),
                            ActionParameters.GetString("IdAgent"),
                            ActionParameters.GetIntOrNull("Registered"));


                        actionResult = new ProcessActionResult() { Status = Status, Message = Status ? "" : "Error Adding Lead Referral Info" };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.XcelerateConnect:
                {
                        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead == null)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                        }
                        else
                        {
                            string recommendedLeadToken = lead.RecommendedLeadToken;
                            Status = LeadController.XcelerateConnect(ActionParameters.GetInt("IdLead"),
                            ActionParameters.GetString("IdListings"));
                            actionResult =  new ProcessActionResult { Status = Status, Message = Status ? "" : "Error connecting listings", Data = null };

                          
                            if (string.IsNullOrEmpty(recommendedLeadToken))
                            {
                                lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
                                recommendedLeadToken = lead.RecommendedLeadToken;

                            }
                            actionResult.Data = new {RecommendedLeadToken = recommendedLeadToken};
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        
                        }
                        break;
                    }

                #region CreateLead
                case PageAction.CreateLead:
                    {
                        Status = false;
                        var idLead = LeadController.CreateLead(
                            ActionParameters.GetString("name"),
                            ActionParameters.GetString("email"),
                            ActionParameters.GetString("phone"),
                            ActionParameters.GetString("idagent"),
                            ActionParameters.GetString("comments"),
                            ActionParameters.GetInt("leadstatus"),
                            ActionParameters.GetInt("leadtype"),
                            ActionParameters.GetString("leadflag"),
                            Type: ActionParameters.GetString("Type"),
                            Consultant: ActionParameters.GetString("Consultant"),
                            Budget: ActionParameters.GetDecimalOrNull("Budget"));

                        if (idLead > 0)
                        {
                            Status = true;
                        }

                        string message = Status ? "" : "Error Creating Lead";
                        actionResult = new ProcessActionResult() { Status = Status, Message = message, Data = LeadController.GetLead(idLead) };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                case PageAction.AddLeadListingAssociation:                
                {
                        Status = LeadController.AddLeadListingAssociation(ActionParameters.GetInt("IdLead"),
                            ActionParameters.GetString("message"),
                            ActionParameters.GetString("IdListing"),
                            ActionParameters.GetString("title"),
                            ActionParameters.GetString("PropertyThumbnail"),
                            ActionParameters.GetString("Channel")

                            );
                        actionResult =  new ProcessActionResult
                        {
                            Status = Status,
                            Message = Status ? "Success adding lead listing association" : "",
                            Data = null
                        };
                        
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }


                #endregion

                #region GetSmsTemplates
                case PageAction.GetSmsTemplates:
                    {
                        // TODO: remove API calls to this
                        break;
                    }
                #endregion

                #region ViewAllPortfolioUsers
                case PageAction.ViewAllPortfolioUsers:
                    {
                        if(currentUser.RecordType == RecordType.Agent)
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
                            users = LeadController.GetPortfolioUsers();
                            List<AgentInfo> myagents = UserController.GetBrokerAgents();
                            foreach (MyPortfolioUser u in users)
                            {                                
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
                            idLead = LeadController.ConvertPortfolioUserToLead(ActionParameters.GetInt("IdUser"));
                        }

                        if (idLead > 0)
                            Session["PortfolioUsers"] = null; //force refresh cache to reflect new converted users.

                        returnValue = LeadManagementHelper.Serialize((idLead > 0) ? new ProcessActionResult { Status = true, Message = "", Data = new {IdLead=idLead} } : new ProcessActionResult { Status = false, Message = "Error", Data = null });
                        break;
                    }
                    #endregion

                #region LeadRouting
                case PageAction.GetLeadRoutingList:
                    if (currentUser.RecordType == RecordType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    NotificationController.GetLeadRoutingList();
                    //no return ?
                    break;
                case PageAction.StartLeadRouting:
                    if (currentUser.RecordType == RecordType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    bool stat = LeadController.StartLeadRouting(ActionParameters.GetInt("idlead"));

                    actionResult = new ProcessActionResult { Status = stat, Message = stat ? "" : "Error starting lead routing" };                    
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                case PageAction.GetLeadRouting:
                
                    if (currentUser.RecordType == RecordType.Agent)
                    {
                       HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    LeadRouting lRouter = LeadController.GetLeadRouting();
                    List<KeyValuePair<int, string>> routingTypes = LeadController.GetLeadRoutingType();
                    actionResult = new ProcessActionResult { Status = true, Data = new { routing = lRouter, routingType = routingTypes.ToArray() } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                case PageAction.GetAgentsOnDuty:
                    LeadRouting routingconfig = LeadController.GetLeadRouting();
                    //List<string> agentlist = routingconfig.RoutingAgentList;

                    actionResult = new ProcessActionResult { Status = true, Data = new { routingConfig = routingconfig } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                #region UpdateLeadRouting

                case PageAction.UpdateLeadRouting:
                    {
                        if (currentUser.RecordType == RecordType.Agent)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot update lead routing");
                        }
                       
                            var listIds = new List<string>(ActionParameters.GetString("RoutingAgentList").Split(','));
                            if (listIds.Count > 0)
                            {
                                Status = LeadController.UpdateLeadRouting(
                                    ActionParameters.Exists("Active") &&
                                    ActionParameters.GetBool("Active"),
                                    ActionParameters.GetInt("RoutingMode"),
                                    string.Join(",", listIds), DateTime.Now);
                            }
                        

                        actionResult = new ProcessActionResult
                        {
                            Status = Status,
                            Message = Status ? "Success updating lead routing" : "Error updating lead routing"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                case PageAction.RequestFloorDuty:
                    if (currentUser.RecordType == RecordType.Broker)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot request floor duty");
                    }
                    Status = LeadController.RequestFloorDuty();
                    actionResult = new ProcessActionResult
                    {
                        Status = Status,
                        Message = Status ? "Success requesting floor duty" : "Error requesting floor duty"
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                case PageAction.GetFloorDutySchedule:
                    List<FloorDuty> floordutySchedule = LeadController.GetFloorDutySchedule();
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Message = "", Status = true, Data = new { floorDutySchedule = floordutySchedule.ToArray() } });
                   
                   break;

                #endregion

                #region GetLeadStatusTypeAndFlag
                case PageAction.GetLeadStatusTypeAndFlag:
				   var configuration = ConfigurationBL.GetJsonConfiguration(AuthenticationManager.CurrentUser.Configuration);
				   returnValue = string.Format("{{ \"Status\" : \"{0}\", \"leadConfig\" : {1} }}", (!String.IsNullOrEmpty(configuration)) ? "true" : "false", configuration);
                    break;
                #endregion

                #region RequestLeadUpdate
                case PageAction.RequestLeadUpdate:
                    if (currentUser.RecordType == RecordType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    bool status = LeadController.RequestLeadUpdate(ActionParameters.GetInt("idlead"), ActionParameters.GetString("comments"));
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult {Status = status});
                    break;
                #endregion

                #region ForwardLead
                case PageAction.ForwardLead:
                    if (currentUser.RecordType == RecordType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot forward lead");
                    }
                    bool forwardLeadStatus = LeadController.ForwardLead(ActionParameters.GetInt("idlead"), ActionParameters.GetString("email"));
                    //TODO: should I email the lead info - any particular format, or we will do it on scheduled mailer process?
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = forwardLeadStatus });
                    
                    break;
                #endregion

                #region GetCustomerInfo
                case PageAction.GetCustomerInfo:
                    CustomerInfo info = LeadController.GetCustomerInfo(ActionParameters.GetInt("idlead"));
                    actionResult = new ProcessActionResult {Status = true, Data = new {customerInfo = info}};
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                #endregion

                #region GetLeadReferral_Sources_Agents_Statuses_Categories

                case PageAction.GetLeadReferral_Sources_Agents_Statuses_Categories:
                    {
                        //TODO: must figure out what data is returned by 
                        //CLM-4253
                        //The Spreadsheet -Backend - API calls
                        List<KeyValuePair<string, string>> leadReferralAgents = LeadController.GetLeadReferralAgents();
                        List<KeyValuePair<int, string>> leadReferralStatuses = LeadController.GetLeadReferralStatus();                        
                        List<KeyValuePair<int, string>> leadReferralCategories = LeadController.GetLeadReferralCategory();
                        List<KeyValuePair<int, string>> leadReferralSources = LeadController.GetLeadReferralSources();
                        actionResult = new ProcessActionResult { Status = true, Data = new { leadReferralAgents, leadReferralStatuses, leadReferralCategories, leadReferralSources } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                   
                #endregion
                #region DeleteLeadReferral
                case PageAction.DeleteLeadReferral:
                     bool deleteSuccess = LeadController.DeleteLeadReferral(ActionParameters.GetInt("idreferral"));
                    actionResult = new ProcessActionResult { Status = deleteSuccess };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                #endregion
               
                #region GetLeadReferralInfo
                case PageAction.GetLeadReferralInfo:
                    LeadReferralInfo lrinfo = LeadController.GetLeadReferralInfo(ActionParameters.GetInt("idreferral"));
                    actionResult = new ProcessActionResult { Status = true, Data = new { learReferralInfo = lrinfo } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                #endregion
                #region GetLeadReferrals
                case PageAction.GetLeadReferrals:

                    FilteredTableSearchResult leadReferralResult = LeadController.GetLeadReferrals(
                                                ActionParameters.GetInt("referraltype")
                                           , ActionParameters.GetDateTimeOrNull("start")
                                           , ActionParameters.GetDateTimeOrNull("end")
                                           , ActionParameters.GetString("service")
                                           , RecordsFrom: ActionParameters.GetInt("from")
                                           , RecordsTo: ActionParameters.GetIntOrNull("to")
                                           , OrderBy: ActionParameters.GetString("orderBy")
                                           , OrderAscending: ActionParameters.GetBoolorNull("orderAscending") ?? false
                                           , SearchTerm: ActionParameters.GetString("searchTerm"));

                    actionResult = new ProcessActionResult
                    {
                        Message = "",
                        Status = true,
                        Data = new
                        {
                            leadReferrals = (List<LeadReferralInfo>)leadReferralResult.Data,
                            totalResults = leadReferralResult.TotalResults,
                            draw = ActionParameters.GetInt("draw")
                        }
                    };

                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                #endregion

                #region SaveCustomerInfo

                case PageAction.UpdateCustomerInfo:
                    {
                        status = LeadController.UpdateCustomerInfo(ActionParameters.GetInt("IdLead"),
                            ActionParameters.GetString("IdAgentSales"),
                            ActionParameters.GetString("IdAgentCsm"),
                            ActionParameters.GetInt("IdContractTerm"),
                            ActionParameters.GetInt("IdWebsite"),
                            ActionParameters.GetInt("ImplementationCycle"),
                            ActionParameters.GetInt("ImplementationType"),
                            ActionParameters.GetIntOrNull("Monthly_AdvanceAgentWebsite"),
                            ActionParameters.GetIntOrNull("Powering_Affinity"),
                            ActionParameters.GetIntOrNull("Powering_Xcelerate"),
                            ActionParameters.GetIntOrNull("Implementation_Affinity"),
                            ActionParameters.GetIntOrNull("Implementation_Xcelerate"),
                            ActionParameters.GetIntOrNull("CustomerTier"),
                            ActionParameters.GetString("BetaSiteUrl"),
                            ActionParameters.GetString("ProductionLaunchUrl"),
                            ActionParameters.GetString("EstimatedLaunchDate"));

                        ProcessActionResult result =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "" : "Error saving customer info",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }

                #endregion

                

                #region  DeleteLeadRecordAssociation
                case PageAction.DeleteLeadRecordAssociation:
                    {
                        int IdLeadRecordAssociation = ActionParameters.GetInt("IdLeadRecordAssociation");
                        bool success = LeadController.DeleteLeadRecordAssociation(IdLeadRecordAssociation);
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = success });

                        break;
                    }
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
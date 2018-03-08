using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;
using LeadManagement.InternalClasses;
using Gabriels.CRM.LeadCore;

namespace LeadManagement.Includes.ajax{
   
    public class Contacts : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region ViewAll, ToCSV
                case PageAction.ViewAll:
	            {
		            var contactsResult = ContactController.GetContacts(
											  IdAgent: ActionParameters.GetString("agentId")
											, IdContactGroup: ActionParameters.GetIntOrNull("contactGroupId")
											, Tag: ActionParameters.GetString("tag")
											, RecordsFrom: ActionParameters.GetInt("from")
											, RecordsTo: ActionParameters.GetIntOrNull("to")
											, OrderBy: ActionParameters.GetString("orderBy")
											, OrderAscending: ActionParameters.GetBoolorNull("orderAscending") ?? false
											, SearchTerm: ActionParameters.GetString("searchTerm")
										);

		            // remove extra info from results page
		            actionResult = new ProcessActionResult
		            {
			            Message = "",
			            Status = true,
			            Data = new
			            {
				            contacts = (List<BaseContact>)contactsResult.Data,
							totalResults = contactsResult.TotalResults,
							draw = ActionParameters.GetInt("draw")
						}
		            };

		            returnValue = LeadManagementHelper.Serialize(actionResult);

		            break;
	            }
		        #endregion

                #region GetQuickSearchResults
                case PageAction.GetQuickSearchResults:
                    {
                        string term = ActionParameters.GetString("keyword");
                        
                        List<QuickSearchResult> qsSearchResults = ContactController.GetQuickSearchResult(term);
                        actionResult = new ProcessActionResult
                        {
                            Message = "",
                            Status = true,
                            Data = new
                            {
                                quicksearch = qsSearchResults.ToArray()
                            }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                    #endregion
                    
                #region GetTags
                case PageAction.GetTags:
                        {

                          List<KeyValuePair<string, int>> allTags = ContactController.GetContactTags();
                            actionResult = new ProcessActionResult
                            {
                                Message = "",
                                Status = true,
                                Data =
                                    new
                                    {
                                        tags = allTags.ToArray()
                                    }
                            };
                           
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                #endregion

                #region TagContacts
                case PageAction.TagContacts:
                    {
                        string idcontacts = ActionParameters.GetString("idcontacts");
                        string tag = ActionParameters.GetString("tag");
                       
                        if (String.IsNullOrEmpty(idcontacts) || String.IsNullOrEmpty(tag))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Parameters");
                        }

                        bool status = ContactController.TagContacts(idcontacts, tag);
                        actionResult = new ProcessActionResult { Status = status, Data = new { Tag = tag } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion

                #region RemoveContactsTag
                case PageAction.RemoveContactsTag:
                    {
                        string tag = ActionParameters.GetString("tag");

                        if (String.IsNullOrEmpty(tag))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Parameters");
                        }
                      
                        bool tagremoved = ContactController.RemoveContactsTag(tag);
                        actionResult = new ProcessActionResult { Status = tagremoved };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                 #endregion                    

                #region Detail
                case PageAction.Detail:
                        {
                            Contact contact = ContactController.GetContact(ActionParameters.GetInt("idcontact"));
                            if (contact==null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                        
                            List<AgentInfo> myagents = UserController.GetAgents();
                            myagents = UserController.GetBrokerAgents();
                           
                            AgentInfo agentInfo =
                                    LeadManagementHelper.AgentLookupById(myagents, contact.IdAgent);

                            contact.AgentName = agentInfo.AgentName;
                            actionResult = new ProcessActionResult {Status = true, Data = new {contact = contact}};
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }
                #endregion

                #region ViewAllGroups
                case PageAction.ViewAllGroups:
                        List<ContactGroup> groups = ContactController.GetContactGroups();
                        actionResult = new ProcessActionResult {Status = true, Data = new {groups = groups.ToArray()}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                #endregion

                #region AddContact,MoveContactGroup,UpdateContact,DeleteContact,DeleteContactGroup,AddContactGroup,ConvertContactToLead
                case PageAction.AddContact:
                    case PageAction.MoveContactGroup:
                    case PageAction.UpdateContact:
                    case PageAction.DeleteContact:
                    case PageAction.DeleteContacts:
                    case PageAction.DeleteContactGroup:
                    case PageAction.AddContactGroup:
                    case PageAction.ConvertContactToLead:
                        {
                            
                            if((Action == PageAction.AddContactGroup || 
                                Action == PageAction.DeleteContactGroup) &&
                                curLoginUser.RecordType == RecordType.Agent)
                            {
                                //agents are not allowed to modify groups
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot delete or edit group");
                            }

                            if(ActionParameters.GetInt("idcontact") > 0)
                            {
                                Contact contact = ContactController.GetContact(ActionParameters.GetInt("idcontact"));
                                if (contact==null)
                                {
                                    HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                                }
                            }
                            actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                           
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
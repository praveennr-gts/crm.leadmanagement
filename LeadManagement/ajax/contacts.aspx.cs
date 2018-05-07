using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.LeadManagement;
using LeadManagement.InternalClasses;
using Gabriels.CRM.LeadCore;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax{
   
    public class Contacts : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
			var currentUser = AuthenticationManager.CurrentUser;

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

                #region Case AddContactGroup

                case PageAction.AddContactGroup:
                    {
                        if (currentUser.RecordType == RecordType.Agent)
                        {
                            //agents are not allowed to modify groups
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot delete or edit group");
                        }
                        var idContactGroup = ContactController.AddContactGroup(
                            ActionParameters.GetString("Name"),
                            ActionParameters.GetString("Description"),
                            ActionParameters.GetString("IsShared"));

                        actionResult =  new ProcessActionResult
                        {
                            Status = idContactGroup > -1,
                            Data = new { IdContactGroup = idContactGroup },
                            Message = idContactGroup > -1 ? "New contact group has been created" : "Error creating group"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }

                #endregion
                #region DeleteContactGroup
                case PageAction.DeleteContactGroup:
                    {
                        if (ActionParameters.GetInt("IdContactGroup") == 0)
                        {
                            actionResult = new ProcessActionResult{ Status = false, Message = "The Default Group cannot be removed" };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;                        
                        }

                        result = ContactController.DeleteContactGroup(ActionParameters.GetInt("IdContactGroup"));

                        actionResult = new ProcessActionResult
                        {
                            Status = result,
                            Message =
                                result ? "Success Deleting Contact Group" : "Error Deleting Contact Group"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;

                    }
                #endregion

                #region AddContact
                case PageAction.AddContact:
                    {
                        string errMessage;
                        var autoConvertToLead = ActionParameters.Exists("LeadMode") && ActionParameters.GetBool("LeadMode");
                        var kvpResult = ContactController.AddContact(ActionParameters.GetInt("IdContactGroup"),
                            ActionParameters.GetString("Name"),
                            ActionParameters.GetString("Email"),
                            ActionParameters.GetString("Phone"),
                            ActionParameters.GetString("ExtraInfo"),
                            ActionParameters.GetString("Tag"),
                            ActionParameters.Exists("IdParentContact")
                                ? ActionParameters.GetInt("IdParentContact")
                                : 0,
                            ActionParameters.GetString("idagent"),
                            ActionParameters.GetIntOrNull("LeadType"),
                            ActionParameters.GetIntOrNull("LeadStatus"),
                            ActionParameters.GetString("LeadFlag"),
                            autoConvertToLead,
                            ActionParameters.GetString("ContactFlag"),
                            Type:ActionParameters.GetString("Type"),
                            Consultant: ActionParameters.GetString("Consultant"),
                            Budget:ActionParameters.GetDecimalOrNull("Budget") );

                        if (kvpResult.Key < 0)
                        {
                            result = false;
                            errMessage = kvpResult.Value;
                        }
                        else
                        {
                            result = true;
                            errMessage = "";
                        }

                        ProcessActionResult actResult;
                        if (autoConvertToLead)
                        {
                            actResult = new ProcessActionResult
                            {
                                Status = result,
                                Message = errMessage,
                                Data = new { lead = LeadController.GetLead(kvpResult.Key) }
                            };
                        }
                        else
                        {
                            actResult = new ProcessActionResult
                            {
                                Status = result,
                                Message = errMessage,
                                Data = new { contact = ContactController.GetContact(kvpResult.Key) }
                            };
                        }
                        returnValue = LeadManagementHelper.Serialize(actResult);
                        break;
                    }
                #endregion
                

                #region Case MoveContactGroup

                case PageAction.MoveContactGroup:
                    {
                        result = ContactController.MoveContactGroup(ActionParameters.GetString("IdContacts"),
                            ActionParameters.GetString("IdContactGroup"));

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

                #region Case UpdatedContact

                case PageAction.UpdateContact:
                    {
                        if (ActionParameters.GetInt("idcontact") > 0)
                        {
                            Contact contact = ContactController.GetContact(ActionParameters.GetInt("idcontact"));
                            if (contact == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                            }
                        }
                        result = ContactController.UpdateContact(
                            ActionParameters.GetInt("IdContact"),
                            ActionParameters.GetInt("IdContactGroup"),
                            ActionParameters.GetString("Name"),
                            ActionParameters.GetString("Email"),
                            ActionParameters.GetString("Phone"),
                            ActionParameters.GetString("ExtraInfo"),
                            ActionParameters.GetString("IdAgent"),
                            ActionParameters.GetIntOrNull("IdEmailPreference"),
                            ActionParameters.GetString("Tag"),
                            ActionParameters.GetString("Active"),
                            ActionParameters.GetString("ContactFlag"),
                            Type: ActionParameters.GetString("Type"),
                            Consultant: ActionParameters.GetString("Consultant"),
                            Budget: ActionParameters.GetDecimalOrNull("Budget"));

                        var leadMode = ActionParameters.Exists("LeadMode") && ActionParameters.GetBool("LeadMode");
                        var includeLeadData = ActionParameters.GetInt("IdLead") > 0 && leadMode;

                        if (includeLeadData & result)
                        {
                            result = LeadController.UpdateLead(
                                ActionParameters.GetInt("IdLead"),
                                ActionParameters.GetString("Name"),
                                ActionParameters.GetString("Email"),
                                ActionParameters.GetString("Phone"),
                                "",
                                ActionParameters.GetInt("LeadStatus"),
                                ActionParameters.GetInt("LeadType"),
                                ActionParameters.GetString("LeadFlag"));
                        }

                        actionResult = new ProcessActionResult
                        {
                            Status = result,
                            Message = result ? "Success Updating Contact" : "Error Updating Contact",
                            Data = new
                            {
                                contact = result ? ContactController.GetContact(ActionParameters.GetInt("IdContact")) : null,
                                lead = includeLeadData && result ? LeadController.GetLead(ActionParameters.GetInt("IdLead")) : null
                            }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }

                #endregion
                #region Case Delete Contact

                case PageAction.DeleteContact:
                    {
                        if (ActionParameters.GetInt("idcontact") > 0)
                        {
                            Contact contact = ContactController.GetContact(ActionParameters.GetInt("idcontact"));
                            if (contact == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                            }
                        }
                        result = ContactController.DeleteContact(ActionParameters.GetInt("idcontact"));
                        actionResult = new ProcessActionResult
                        {
                            Status = result,
                            Message = result ? "Contact has been deleted" : "Error deleting contact"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;

                    }

                #endregion

                #region Case Delete Contacts
                case PageAction.DeleteContacts:
                    {
                        if (ActionParameters.GetInt("idcontact") > 0)
                        {
                            Contact contact = ContactController.GetContact(ActionParameters.GetInt("idcontact"));
                            if (contact == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                            }
                        }
                        var contacts = ActionParameters.GetString("idcontacts").Contains(",")
                            ? ActionParameters.GetString("idcontacts").Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                            : new[] { ActionParameters.GetString("idcontacts") };
                        var statusDeleteContacts = true;

                        foreach (var c in contacts)
                        {
                            statusDeleteContacts = ContactController.DeleteContact(Convert.ToInt32(c));
                        }

                        actionResult = new ProcessActionResult
                        {
                            Status = statusDeleteContacts,
                            Message = statusDeleteContacts ? "Contacts have been deleted" : "Error deleting some contacts"
                        };                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion

               
                #region ConvertContactToLead

                case PageAction.ConvertContactToLead:
                    {
                        if (ActionParameters.GetInt("idcontact") > 0)
                        {
                            Contact contact = ContactController.GetContact(ActionParameters.GetInt("idcontact"));
                            if (contact == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                            }
                        }
                        var convertResult = ContactController.ConvertContactToLead(ActionParameters.GetInt("IdContact"));
                        result = convertResult.Key > -1;
                        actionResult =  new ProcessActionResult
                        {
                            Status = result,
                            Message = result ? "" : convertResult.Value,
                            Data = new { idLead = convertResult.Key }
                        };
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
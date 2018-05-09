using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.LeadManagement;
using LeadManagement.InternalClasses;
using Gabriels.CRM.LeadCore;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using System.Runtime.Serialization;
using Gabriels.CRM.Common.Logging;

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
				            contacts = (List<Contact>)contactsResult.Data,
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
                            int IdContact = ActionParameters.GetInt("idcontact");
                            
                            Contact contact = ContactController.GetContact(IdContact);
                            if (contact==null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                                break;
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

                /*#region AddContact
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
    */
                #region AddContact

                case PageAction.AddContact:
                    {
                        actionResult = new ProcessActionResult { Status = false, Message = "Error Creating Contact", Data = null };
                        
                        try
                        {
                            ExceptionLogger.LogException(
                               new CRMException(String.Format("AddContact JSON [{0}]", ActionParameters.GetString("contact"))));

                            var contact = (Contact)LeadManagementHelper.Deserialize(ActionParameters.GetString("contact"), typeof(Contact));
                            //we can switch here to call processAddLead if one of the contact types selected is lead? if so, can we pass lead in the parameters? 
                            if (contact == null || contact.Emails == null || contact.Emails.Count == 0 || String.IsNullOrEmpty(contact.Name) && !contact.Emails.Exists(m => !String.IsNullOrEmpty(m.Email) && m.Primary))
                            {
                                actionResult.Message = "Invalid Contact Data";
                                returnValue = LeadManagementHelper.Serialize(actionResult);
                                break;
                            }
                            int IdContact = ContactController.ProcessAddContact(contact);
                            actionResult.Status = IdContact > 0;
                            actionResult.Message = IdContact > 0 ? "" : "Error Creating Contact";
                            actionResult.Data = new { contact = ContactController.GetContact(IdContact: IdContact) };
                        }
                        catch (Exception ex)
                        {
                            //errror parsing contact
                            ExceptionLogger.LogException(
                                new CRMException(String.Format("AddContact parsing error. JSON [{0}]", ActionParameters.GetString("contact")), ex));
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;

                      
                    }
                case PageAction.TestContact:
                    {
                        var a = new Contact();
                        a.Name = "Test Contact";
                        a.Active = true;
                        //a.IdContact = 1;
                        a.AgentName = "Gabi";
                        a.Anniversary = DateTime.Now.ToShortDateString();
                        a.Birthday  = DateTime.Now.ToShortDateString();

                        ContactCompany cc = new ContactCompany("Gabriels");
                       
                        a.ContactGroupName = "Default";
                        a.DateCreated = DateTime.Now.ToShortDateString();


                        a.Budget = 1900;
                        a.Consultant = "Irina Khubelashvili";

                        ContactType ct = new ContactType();
                        ct.IdContactType = 5;
                        ct.IsLeadType = true;
                        ct.Name = "Buyer/Lead";
                        a.ContactTypes.Add(ct);
                        ct = new ContactType();

                        ct.IdContactType = 7;
                        ct.IsLeadType = false;
                        ct.Name = "Landlord";
                        a.ContactTypes.Add(ct);

                        a.ChildContacts = new List<Contact>().ToArray();
                        a.ExtraInfo = null;

                        ContactFamilyMember fm = new Gabriels.CRM.LeadManagement.ContactFamilyMember();
                        //fm.IdContact = 1;
                        //fm.IdContactFamilyMember = 1;
                        fm.IdContactRelationshipType = 1;
                        fm.Name = "Sabrina";
                        fm.Notes = "Wife";
                        fm.Birthday = DateTime.Now.ToShortDateString();
                        a.FamilyMembers.Add(fm);


                        fm = new Gabriels.CRM.LeadManagement.ContactFamilyMember();
                        //fm.IdContact = 1;
                        //fm.IdContactFamilyMember = 2;
                        fm.IdContactRelationshipType = 2;
                        fm.Name = "John";
                        fm.Notes = "son";
                        fm.Birthday = DateTime.Now.ToShortDateString();
                        a.FamilyMembers.Add(fm);

                        a.IdAccount = 948;
                        a.IdAccountGroup = 10;
                        a.IdContactGroup = 0;
                        //a.IdLead = 125;
                        a.IdParentContact = null;

                        ContactListingInfo cl = new ContactListingInfo();
                        cl.IdListing = "258-l-948-sdfabc";
                        cl.ListingAddress = "9 e42 street, new york, ny, 10001, usa";
                        a.Listings.Add(cl);

                        cl = new ContactListingInfo();
                        cl.IdListing = "258-l-948-sdfabc123";
                        cl.ListingAddress = "9 e42 street,2nd floor, new york, ny, 10001, usa";
                        a.Listings.Add(cl);

                        a.SubscribedToEmails = true;
                        a.Tag = "TEST,SHMEST";
                        a.Title = "Mrs.";
                        
                        ContactAddress c_adr = new ContactAddress();
                        //c_adr.IdContact = 1;
                        //c_adr.IdContactAddress = 1;
                        c_adr.Address1 = "9 e 40 street";
                        c_adr.Address2 = "2nd floor";
                        c_adr.City = "New York";
                        c_adr.Zip = "10001";
                        c_adr.State = "NY";
                        c_adr.Country = "USA";
                        a.Addresses.Add(c_adr);

                        c_adr = new ContactAddress();
                        //c_adr.IdContact = 1;
                        //c_adr.IdContactAddress = 2;
                        c_adr.Address1 = "9 e 40 street";
                        c_adr.Address2 = "2nd floor, different cubicle";
                        c_adr.City = "New York";
                        c_adr.Zip = "10001";
                        c_adr.State = "NY";
                        c_adr.Country = "USA";
                        a.Addresses.Add(c_adr);

                        ContactEmail c_email = new ContactEmail();
                        c_email.Email = "test5@test.com";
                        //c_email.IdContact = 1;
                        c_email.Primary = true;
                        c_email.Verified = true;
                        //c_email.IdContactEmail = 1;
                        a.Emails.Add(c_email);


                        ContactPhone cp = new Gabriels.CRM.LeadManagement.ContactPhone();
                        //cp.IdContact = 1;
                        //cp.IdContactPhone = 1;
                        cp.IdPhoneType = 0;
                        cp.Phone = "(917)423-33-44";
                        cp.Primary = true;                        
                        a.Phones.Add(cp);

                        cp = new Gabriels.CRM.LeadManagement.ContactPhone();
                        //cp.IdContact = 1;
                        //cp.IdContactPhone = 2;
                        cp.IdPhoneType = 1;
                        cp.Phone = "(917)678-93-23";
                        cp.Primary = false;
                        a.Phones.Add(cp);
                        //var contact = (Contact)LeadManagementHelper.Deserialize(ActionParameters.GetString("contact"), typeof(Contact));
                        //bool success = ContactController.AddContact(contact);



                        returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult
                            {
                                Status = true,
                                Message = "test",
                                Data = new { contact = a }
                            });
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
                #region Case UpdateContact
                case PageAction.UpdateContact:
                    {
                        actionResult = new ProcessActionResult { Status = false, Message = "Error Updating Contact", Data = null };

                        try
                        {
                            ExceptionLogger.LogException(
                               new CRMException(String.Format("UpdateContact JSON [{0}]", ActionParameters.GetString("contact"))));

                            var contact = (Contact)LeadManagementHelper.Deserialize(ActionParameters.GetString("contact"), typeof(Contact));
                            //we can switch here to call processAddLead if one of the contact types selected is lead? if so, can we pass lead in the parameters? 
                            if (contact == null || contact.IdContact <= 0 )
                            {
                                actionResult.Message = "Invalid Contact Data";
                                returnValue = LeadManagementHelper.Serialize(actionResult);
                                break;
                            }
                            bool statusProcess = ContactController.ProcessUpdateContact(contact);
                            actionResult.Status = statusProcess;
                            actionResult.Message = statusProcess ? "" : "Error Updating Contact";
                            actionResult.Data = new { contact = ContactController.GetContact(IdContact: contact.IdContact) };
                        }
                        catch (Exception ex)
                        {
                            //errror parsing contact
                            ExceptionLogger.LogException(
                                new CRMException(String.Format("UpdateContact parsing error. JSON [{0}]", ActionParameters.GetString("contact")), ex));
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;


                    }
                #endregion

                #region Case UpdatedContact - to be removed

                /*case PageAction.UpdateContact:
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
                            ActionParameters.GetIntOrNull("IdContactGroup"),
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
                    */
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

                #region ContactListing
                case PageAction.AddContactListing:
                    {
                        if (ActionParameters.GetInt("idcontact") == 0 || 
                            String.IsNullOrEmpty(ActionParameters.GetString("idlisting")) || 
                            String.IsNullOrEmpty(ActionParameters.GetString("listingaddress")))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }

                        if (ActionParameters.GetInt("idcontact") > 0)
                        {
                            Contact contact = ContactController.GetContact(ActionParameters.GetInt("idcontact"));
                            if (contact == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                            }
                        }
                        var successAddListing = ContactController.AddContactListing(ActionParameters.GetInt("idcontact"), ActionParameters.GetString("idlisting"), ActionParameters.GetString("listingaddress") );

                        actionResult = new ProcessActionResult
                        {
                            Status = successAddListing,
                            Message = "",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
              
                case PageAction.RemoveContactListing:
                    {
                        if (ActionParameters.GetInt("idcontact") == 0 || String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }
                        var successRemoveListing = ContactController.RemoveContactListing(ActionParameters.GetInt("idcontact"), ActionParameters.GetString("idlisting"));

                        actionResult = new ProcessActionResult
                        {
                            Status = successRemoveListing,
                            Message = "",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
             
                case PageAction.GetContactListingsByIdContact:
                    {
                        int idcontact = ActionParameters.GetInt("idcontact");
                        if (idcontact == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }

                        if (idcontact > 0)
                        {
                            Contact contact = ContactController.GetContact(idcontact);
                            if (contact == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                            }
                        }
                        var contactListings = ContactController.GetContactListingsByIdContact(idcontact);

                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = new { contactListings }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                #endregion
                #region ContactRelationshipTypes
                case PageAction.GetContactRelationshipTypes:
                    {
                        var contactRelationshipTypes = ContactController.GetContactRelationshipTypes();

                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = new { contactRelationshipTypes }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                #endregion
                #region ContactCompany
                case PageAction.AddContactCompany:
                    {
                        if (ActionParameters.GetInt("idcontact") == 0 || 
                            ActionParameters.GetInt("idwebsite") == 0 ||
                            String.IsNullOrEmpty("name")) 
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }                        
                        bool resultAddCompany = ContactController.AddContactCompany(ActionParameters.GetInt("idcontact"), 
                            ActionParameters.GetInt("idwebsite"),ActionParameters.GetString("name"), 
                            ActionParameters.GetIntOrNull("EmployeeCount"));

                        actionResult = new ProcessActionResult
                        {
                            Status = resultAddCompany,
                            Message = resultAddCompany ? "Success Adding Contact Company":"Error Adding Contact Company",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                case PageAction.UpdateContactCompany:
                    {
                        if (ActionParameters.GetInt("idcontact") == 0 ||
                            ActionParameters.GetInt("idcompany") == 0 ||
                            String.IsNullOrEmpty("name"))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }

                        if (ActionParameters.GetInt("idcontact") > 0)
                        {
                            Contact contact = ContactController.GetContact(ActionParameters.GetInt("idcontact"));
                            if (contact == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                            }
                        }
                        var successAdd = ContactController.UpdateContactCompany(ActionParameters.GetInt("idcompany"), ActionParameters.GetString("name"), ActionParameters.GetIntOrNull("EmployeeCount"));


                        actionResult = new ProcessActionResult
                        {
                            Status = successAdd,
                            Message = "",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                
                case PageAction.GetContactCompaniesByIdWebsite:
                    {
                        if (ActionParameters.GetInt("idwebsite") == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }
                        var contactCompanies = ContactController.GetContactCompaniesByIdWebsite(ActionParameters.GetInt("idwebsite"));

                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = new { contactCompanies}
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                #endregion
                #region ContactType
                case PageAction.RemoveContactContactType:
                    {
                        if (ActionParameters.GetInt("idcontact") == 0 || ActionParameters.GetInt("idcontacttype") == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }
                        var successRemove = ContactController.RemoveContactContactType(ActionParameters.GetInt("idcontact"), ActionParameters.GetInt("idcontacttype"));

                        actionResult = new ProcessActionResult
                        {
                            Status = successRemove,
                            Message = "",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                case PageAction.GetContactTypesByIdWebsite:
                    {
                        if (ActionParameters.GetInt("idwebsite") == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }
                        var contactTypes = ContactController.GetContactTypesByIdWebsite(ActionParameters.GetInt("idwebsite"));

                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = new { contactTypes }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                case PageAction.GetContactTypesByIdContact:
                    {
                        if (ActionParameters.GetInt("idcontact") == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }
                        
                        var contactTypes = ContactController.GetContactTypesByIdContact(ActionParameters.GetInt("IdContact"));
                        
                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = new { contactTypes }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }

                #endregion
                #region ContactPhone
                case PageAction.SetContactPhonePrimary: {
                        //not implemented yet
                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                case PageAction.RemoveContactPhoneByIdContactPhone:
                    {
                        //not implemented yet
                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                case PageAction.UpdateContactPhone:
                    {
                        //not implemented yet
                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                case PageAction.AddContactPhone:
                    {
                        if (ActionParameters.GetInt("IdContact") == 0 ||
                            ActionParameters.GetInt("IdPhoneType") ==0 ||
                            String.IsNullOrEmpty(ActionParameters.GetString("Phone")) ||
                            !ActionParameters.Exists("Verified")
                            )
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }

                        var idcontactphone = ContactController.AddContactPhone(ActionParameters.GetInt("idcontact"),
                            ActionParameters.GetInt("IdPhoneType"), 
                            ActionParameters.GetString("Phone"),
                            ActionParameters.GetBool("Verified"));

                        actionResult = new ProcessActionResult
                        {
                            Status = idcontactphone > 0,
                            Message = "",
                            Data = null
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }

                case PageAction.GetContactPhoneTypes:
                    {

                        var contactPhoneTypes = ContactController.GetContactPhoneTypes();

                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = new { contactPhoneTypes }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                case PageAction.GetContactPhonesByIdContact:
                    {
                        if (ActionParameters.GetInt("idcontact") == 0)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                        }

                        var contactPhones = ContactController.GetContactPhonesByIdContact(ActionParameters.GetInt("idcontact"));

                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = new { contactPhones }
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
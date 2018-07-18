using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.UI;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using LeadManagement.InternalClasses;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Logging;

namespace LeadManagement.Includes.ajax
{

    public class Contacts : BaseAjaxPage
    {
        public IContactsBL ContactsBL { get; set; }
        public IListingsBL ListingsBL { get; set; }
        protected void Page_Load(object Sender, EventArgs E)
        {
            RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
            {
                String returnValue = "";
                bool result = false;
                ProcessActionResult actionResult;

                switch (Action)
                {
                    #region ViewAll, ToCSV

                    case PageAction.ViewAll:
                        {
                            var contacts = await ContactsBL.GetContactsWithFilterAsync(
                                idAgent: ActionParameters.GetString("agentId")
                                , idContactGroup: ActionParameters.GetIntOrNull("contactGroupId")
                                , tag: ActionParameters.GetString("tag")
                                , recordsFrom: ActionParameters.GetInt("from")
                                , recordsTo: ActionParameters.GetIntOrNull("to")
                                , orderBy: ActionParameters.GetString("orderBy")
                                , orderAscending: ActionParameters.GetBoolorNull("orderAscending") ?? false
                                , searchTerm: ActionParameters.GetString("searchTerm")
                                , includeCompanyDetails: ActionParameters.GetBoolorNull("includeCompanyDetails")
                                , contactTypes: (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"), typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>))
                                , excludedContactTypes: (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)LeadManagementHelper.Deserialize(ActionParameters.GetString("excludedcontactTypes", "[]"), typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>))
                                , leadStatuses: (List<IntValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("leadStatuses", "[]"), typeof(List<IntValue>))
                                , leadTypes: (List<IntValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("leadTypes", "[]"), typeof(List<IntValue>))
                                , leadFlag: ActionParameters.GetString("leadFlag")
                                );
                            ;
                            // remove extra info from results page
                            actionResult = new ProcessActionResult
                            {
                                Message = "",
                                Status = true,
                                Data = new
                                {
                                    contacts = contacts,
                                    totalResults = contacts.Any() ? contacts.First().TotalResults : 0,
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

                    #region UpdateContactTag
                    case PageAction.UpdateContactTag:
                        {
                            var contactTagData = ActionParameters.GetString("contactTag");

                            var contactTag = (ContactTag)LeadManagementHelper.Deserialize(contactTagData, typeof(ContactTag));

                            await ContactsBL.UpdateContactTagAsync(contactTag);

                            actionResult = new ProcessActionResult { Status = true };

                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }
                    #endregion

                    #region AddContactTag
                    case PageAction.AddContactTag:
                        {

                            actionResult = new ProcessActionResult();

                            var contactTagData = ActionParameters.GetString("contactTag");
                            var contactTag = (ContactTag)LeadManagementHelper.Deserialize(contactTagData, typeof(ContactTag));
                            contactTag.IsPredefined = AuthorizationManager.IsUserAuthorized(PermissionKey.ManagePredefinedTag) && contactTag.IsPredefined;
                            if (String.IsNullOrEmpty(contactTag.Name))
                            {
                                actionResult.Message = "Invalid Tag Data";
                                actionResult.Status = false;
                                returnValue = LeadManagementHelper.Serialize(actionResult);
                                break;
                            }
                            try
                            {
                                await ContactsBL.CreateContactTagAsync(contactTag);

                                actionResult = new ProcessActionResult { Status = true };

                                returnValue = LeadManagementHelper.Serialize(actionResult);

                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(string.Format("AddContactTag parsing error. JSON [{0}]", ActionParameters.GetString("contactTag")), ex));
                                actionResult.Message = "Invalid Tag Data";
                                actionResult.Status = false;
                                returnValue = LeadManagementHelper.Serialize(actionResult);
                            }

                            break;
                        }
                    #endregion

                    #region GetTags

                    case PageAction.GetTags:
                        {

                            var tags = await ContactsBL.GetContactTagsAsync();

                            actionResult = new ProcessActionResult
                            {
                                Message = "",
                                Status = true,
                                Data =
                                        new
                                        {
                                            tags = tags.ToArray()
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
                            var idTags =
                                (List<int>)
                                    LeadManagementHelper.Deserialize(ActionParameters.GetString("idTag", "[]"),
                                        typeof(List<int>));
                            if (idTags.Count == 0)
                            {

                                returnValue =
                                    LeadManagementHelper.Serialize(new ProcessActionResult
                                    {
                                        Status = false,
                                        Message = "Invalid Tag Data"
                                    });
                                break;
                            }
                            await ContactsBL.RemoveContactTagAsync(string.Join(",", idTags));
                            actionResult = new ProcessActionResult { Status = true };
                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }

                    #endregion
                    #region Detail

                    case PageAction.Detail:
                        {
                            int IdContact = ActionParameters.GetInt("idcontact");

                            var contact = await ContactsBL.GetContactByIdContactAsync(IdContact);
                            if (contact == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                                break;
                            }

                            actionResult = new ProcessActionResult { Status = true, Data = new { contact = contact } };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                    #endregion

                    #region ViewAllGroups

                    case PageAction.ViewAllGroups:
                        List<ContactGroup> groups = ContactController.GetContactGroups();
                        actionResult = new ProcessActionResult { Status = true, Data = new { groups = groups.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;

                    #endregion

                    #region Case AddContactGroup

                    case PageAction.AddContactGroup:
                        {
                            if (!AuthorizationManager.IsUserAuthorized(PermissionKey.AddEditContactGroup))
                            {
                                //agents are not allowed to modify groups
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot add or edit group");
                            }
                            var idContactGroup = ContactController.AddContactGroup(
                                ActionParameters.GetString("Name"),
                                ActionParameters.GetString("Description"),
                                ActionParameters.GetString("IsShared"));

                            actionResult = new ProcessActionResult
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
                                actionResult = new ProcessActionResult { Status = false, Message = "The Default Group cannot be removed" };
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

                    #region AddContact, AddLead

                    case PageAction.AddContact:
                        {
                            string contactData = ActionParameters.GetString("contact");

                            actionResult = new ProcessActionResult { Status = false, Message = "Error Creating Contact", Data = null };

                            try
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("AddContact JSON [{0}]", contactData)));

                                var contact = (Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact)LeadManagementHelper.Deserialize(contactData, typeof(Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact));

                                //we can switch here to call processAddLead if one of the contact types selected is lead? if so, can we pass lead in the parameters? 
                                if (contact == null || contact.IdAgent == null || contact.Emails == null || contact.Emails.Count == 0 || String.IsNullOrEmpty(contact.Name) || !contact.Emails.Exists(m => !String.IsNullOrEmpty(m.Email) && m.Primary))
                                {
                                    actionResult.Message = "Invalid Contact";
                                    returnValue = LeadManagementHelper.Serialize(actionResult);
                                    break;
                                }

                                var contactResult = await ContactsBL.CreateContactAsync(contact);

                                actionResult.Status = contactResult.IdContact > 0;
                                actionResult.Message = contactResult.IdContact > 0 ? contactResult.Message : "Error Creating Contact";

                                actionResult.Data = new { contact = await ContactsBL.GetContactByIdContactAsync(contactResult.IdContact) };
                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("AddContact parsing error. JSON [{0}]", ActionParameters.GetString("contact")), ex));
                            }
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                    #endregion

                    #region Case UpdateContact, UpdateLead

                    case PageAction.UpdateContact:
                        {
                            string contactData = ActionParameters.GetString("contact");

                            actionResult = new ProcessActionResult { Status = false, Message = "Error Updating Contact", Data = null };

                            try
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("UpdateContact JSON [{0}]", contactData)));

                                var contact = (Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact)LeadManagementHelper.Deserialize(contactData, typeof(Gabriels.CRM.BusinessLayer.Entities.Contacts.Contact));
                                //we can switch here to call processAddLead if one of the contact types selected is lead? if so, can we pass lead in the parameters? 

                                if (contact == null || contact.IdContact <= 0)
                                {
                                    actionResult.Message = "Invalid Contact Data";
                                    returnValue = LeadManagementHelper.Serialize(actionResult);
                                    break;
                                }
                                await ContactsBL.UpdateContactAsync(contact);

                                actionResult.Status = true;
                                actionResult.Message = String.Empty;
                                actionResult.Data = new { contact = await ContactsBL.GetContactByIdContactAsync(contact.IdContact) };
                            }
                            catch (Exception ex)
                            {
                                //errror parsing contact
                                ExceptionLogger.LogException(new CRMException(String.Format("UpdateContact parsing error. JSON [{0}]", ActionParameters.GetString("contact")), ex));
                            }
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                    #endregion

                    #region Case Delete Contact

                    case PageAction.DeleteContact:
                        {
                            if (ActionParameters.GetInt("idcontact") > 0)
                            {
                                var contact = await ContactsBL.GetContactByIdContactAsync(ActionParameters.GetInt("idcontact"));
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
                            await ContactsBL.ConvertContactToLeadAsync(ActionParameters.GetInt("IdContact"),
                                                                                    (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes", "[]"), typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType>)));

                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = true });

                            break;
                        }

                    #endregion

                    #region ContactRelationshipTypes

                    case PageAction.GetContactRelationshipTypes:
                        {
                            var contactRelationshipTypes = await ContactsBL.GetContactRelationshipTypesAsync();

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


                    case PageAction.GetContactCompaniesByIdWebsite:
                        {
                            var contactCompanies = await ContactsBL.GetContactCompaniesAsync();

                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Message = "",
                                Data = new { contactCompanies }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }

                    #endregion

                    #region ContactType

                    case PageAction.GetContactTypesByIdWebsite:
                        {

                            var contactTypes = await ContactsBL.GetContactTypesAsync();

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

                            var contactTypes = await ContactsBL.GetContactTypesByIdContactAsync(ActionParameters.GetInt("IdContact"));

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

                    case PageAction.SetContactPhonePrimary:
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
                    case PageAction.GetContactPhoneTypes:
                        {

                            var contactPhoneTypes = await ContactsBL.GetContactPhoneTypesAsync();

                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Message = "",
                                Data = new { contactPhoneTypes }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }

                    #endregion

                    #region GetContactListingsSummary
                    case PageAction.GetContactListingsSummary:
                        {
                            var listingSummaryResult = await ListingsBL.GetAccountSummaryAsync(ActionParameters.GetString("email"));
                            //question to Robert how do we know listingSummaryResult is not failed                  

                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
                            {
                                Status = true,
                                Data = new { listingSummaryResult },
                                Message = ""
                            });
                            break;
                        }
                    #endregion

                    case PageAction.GetContactFamilyMembersByIdContact:
                        {
                            if (ActionParameters.GetInt("idcontact") == 0)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Bad Action Parameters");
                            }

                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Message = "",
                                Data = new { familyMembers = await ContactsBL.GetContactFamilyMembersByIdContactAsync(ActionParameters.GetInt("idcontact")) }
                            };

                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }
                    case PageAction.AddContactNote:
                        {
                            var contactNoteData = ActionParameters.GetString("contactNote");
                            var contactNote = (ContactNote)LeadManagementHelper.Deserialize(contactNoteData, typeof(ContactNote));

                            await ContactsBL.AddContactNoteAsync(contactNote);

                            actionResult = new ProcessActionResult { Status = true };

                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }
                    case PageAction.UpdateContactNote:
                        {
                            var contactNoteData = ActionParameters.GetString("contactNote");
                            var contactNote = (ContactNote)LeadManagementHelper.Deserialize(contactNoteData, typeof(ContactNote));

                            await ContactsBL.UpdateContactNoteAsync(contactNote);

                            actionResult = new ProcessActionResult { Status = true };

                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }
                    case PageAction.DeleteContactNote:
                        {
                            await ContactsBL.DeleteContactNoteAsync(ActionParameters.GetInt("idContactNote"));

                            actionResult = new ProcessActionResult { Status = true };

                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }
                    case PageAction.GetContactsNotes:
                        {
                            var notes = await ContactsBL.GetContactNotesAsync(ActionParameters.GetInt("idContact"), ActionParameters.GetInt("from"), ActionParameters.GetIntOrNull("to"));

                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new
                                {
                                    contactNotes = notes.Item1,
                                    totalResults = notes.Item2,
                                }
                            };

                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }
                    case PageAction.ConvertContactFamilyMemberToContact:
                        {
                            var familyMember = await ContactsBL.ConvertContactFamilyMemberToContactAsync(
                                                            ActionParameters.GetInt("idContactFamilyMember"),
                                                            ActionParameters.GetString("name"),
                                                            ActionParameters.GetString("email"),
                                                            (Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType[])
                                                                LeadManagementHelper.Deserialize(ActionParameters.GetString("contactTypes"), typeof(Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType[]))
                                                            );

                            actionResult = new ProcessActionResult { Status = true, Data = new { familyMember } };

                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }
                }


                if (!Response.IsClientConnected) return;
                // TODO: enable for loader testing and then remove it!
                // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
                returnValue = returnValue.Trim();
                Response.Write(returnValue);
            }));
        }

    }
}
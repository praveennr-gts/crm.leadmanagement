using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax{
   
    public class Contacts : BaseAjaxPage{
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
                {
                    case PageAction.ViewAll:
                        {
                            List<Contact> contacts = curLoginUser.GetContacts();
                            returnValue = LeadManagementHelper.Serialize(contacts.ToArray());
                            break;
                        }
                    case PageAction.Detail:
                        {
                            Contact contact = curLoginUser.GetContact(ActionParameters.GetInt("idcontact"));
                            if (!contact.Valid)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }

                            List<KeyValuePair<string, string>> myagents = curLoginUser.Agents;

                            
                                KeyValuePair<string, string> kvpIdName =
                                    LeadManagementHelper.AgentLookupById(curLoginUser.Agents, contact.IdAgent);

                                contact.AgentName = kvpIdName.Value;
                            returnValue = LeadManagementHelper.Serialize(contact);
                            break;
                        }

                    case PageAction.ViewAllGroups:
                        List<KeyValuePair<int, string>> groups = curLoginUser.GetContactGroups();
                        returnValue = LeadManagementHelper.Serialize(groups.ToArray());
                        break;
                    case PageAction.AddContact:
                    case PageAction.MoveContactGroup:
                    case PageAction.UpdateContact:
                    case PageAction.DeleteContact:
                    case PageAction.DeleteContactGroup:
                    case PageAction.AddContactGroup:
                        {
                            if(ActionParameters.GetInt("idcontact") > 0)
                            {
                                Contact contact = curLoginUser.GetContact(ActionParameters.GetInt("idcontact"));
                                if (!contact.Valid)
                                {
                                    HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                                }
                            }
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
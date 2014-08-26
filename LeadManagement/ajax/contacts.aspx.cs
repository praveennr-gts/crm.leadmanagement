using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax{
   
    public class Contacts : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
                {
                    case PageAction.ViewAll:
                        {
                            List<Contact> contacts = curLoginUser.GetContacts();
                            string strAllTags =  String.Join(",", contacts.Select(O => O.Tag).ToArray());

                            string[] allTags = strAllTags.Split(',').Distinct().ToArray();
                            ProcessActionResult actionResult = new ProcessActionResult
                                                                   {
                                                                       Message = "",
                                                                       Status = true,
                                                                       Data =
                                                                           new
                                                                               {
                                                                                   contacts = contacts.ToArray(),
                                                                                   tags = allTags
                                                                               }
                                                                   };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }
                    #region GetTags
                    case PageAction.GetTags:
                        {
                            List<Contact> contacts = curLoginUser.GetContacts();
                            string strAllTags = String.Join(",", contacts.Select(O => O.Tag).ToArray());

                            string[] allTags = strAllTags.Split(',').Distinct().ToArray();
                            
                            ProcessActionResult actionResult = new ProcessActionResult
                            {
                                Message = "",
                                Status = true,
                                Data =
                                    new
                                    {
                                        tags = allTags
                                    }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                    #endregion
                    case PageAction.Detail:
                        {
                            Contact contact = curLoginUser.GetContact(ActionParameters.GetInt("idcontact"));
                            if (!contact.Valid)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }

                        AgentInfo agentInfo =
                                    LeadManagementHelper.AgentLookupById(curLoginUser.Agents, contact.IdAgent);

                        contact.AgentName = agentInfo.AgentName;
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
                            
                            if((Action == PageAction.AddContactGroup || 
                                Action == PageAction.DeleteContactGroup) &&
                                curLoginUser.UserType == UserType.Agent)
                            {
                                //agents are not allowed to modify groups
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot delete or edit group");
                            }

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
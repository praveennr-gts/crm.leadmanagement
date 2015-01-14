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
                #region ViewAll
                case PageAction.ViewAll:
                        {
                            ProcessActionResult contactsResult = curLoginUser.GetContacts();
                            string signature = contactsResult.Signature;
                            List<Contact> contacts = (List<Contact>)contactsResult.Data;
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
                                                                               },
                                                                       Signature = signature 
                                                                   };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }
                #endregion
                #region GetTags
                case PageAction.GetTags:
                        {
                            ProcessActionResult contactsResult = curLoginUser.GetContacts();
                            List<Contact> contacts = (List<Contact>)contactsResult.Data;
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
                #region Detail
                case PageAction.Detail:
                        {
                            Contact contact = curLoginUser.GetContact(ActionParameters.GetInt("idcontact"));
                            if (contact==null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                        
                            List<AgentInfo> myagents = curLoginUser.Agents;
                            myagents = curLoginUser.BrokerAgents;
                           
                            AgentInfo agentInfo =
                                    LeadManagementHelper.AgentLookupById(myagents, contact.IdAgent);

                            contact.AgentName = agentInfo.AgentName;
                            returnValue = LeadManagementHelper.Serialize(contact);
                            break;
                        }
                #endregion
                #region ViewAllGroups
                case PageAction.ViewAllGroups:
                        List<KeyValuePair<int, string>> groups = curLoginUser.GetContactGroups();
                        returnValue = LeadManagementHelper.Serialize(groups.ToArray());
                        break;
                #endregion
                #region AddContact,MoveContactGroup,UpdateContact,DeleteContact,DeleteContactGroup,AddContactGroup,ConvertContactToLead
                case PageAction.AddContact:
                    case PageAction.MoveContactGroup:
                    case PageAction.UpdateContact:
                    case PageAction.DeleteContact:
                    case PageAction.DeleteContactGroup:
                    case PageAction.AddContactGroup:
                    case PageAction.ConvertContactToLead:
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
                                if (contact==null)
                                {
                                    HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
                                }
                            }
                            ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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
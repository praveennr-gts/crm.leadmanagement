using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using Gabriels.CRM.LeadManagement;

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
                case PageAction.ToCSV:
                        {
                            ProcessActionResult contactsResult = curLoginUser.GetContacts();
                            if(Action==PageAction.ToCSV){
                                List<AgentInfo> myagents = curLoginUser.Agents;
                                IEnumerable<BaseContact> contacts = (IEnumerable<BaseContact>)contactsResult.Data;
                                foreach (BaseContact contact in contacts)
                                {
                                    AgentInfo agentInfo =
                                        LeadManagementHelper.AgentLookupById(myagents, contact.IdAgent);

                                    contact.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
                                    if(!string.IsNullOrEmpty( contact.Tag))
                                    {
                                        contact.Tag = String.Join(",",contact.Tag.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries));
                                        contact.Tag = String.Format("\"{0}\"", contact.Tag);
                                    }
                                    contact.Name = String.IsNullOrEmpty(contact.Name) ? "" : String.Format("\"{0}\"", contact.Name);
                                }

                                returnValue = LeadManagementHelper.ToCsv<BaseContact>(",", (IEnumerable<BaseContact>)contactsResult.Data, new List<string> { "Name", "Email", "Phone", "AgentName", "ContactGroupName", "Tag" });
                            }
                            else{
                                string signature = contactsResult.Signature;
                                List<BaseContact> contacts = (List<BaseContact>)contactsResult.Data;
                                //remove extrainfo from results page
                                
                                string strAllTags = String.Join(",", contacts.Select(O => O.Tag).ToArray());
                                string[] allTags = strAllTags.Split(',').Distinct().ToArray();

                               
                                object[] arrList = LeadManagementHelper.SerializeToArray<BaseContact>(contacts);
                                string[] serializedType = LeadManagementHelper.SerializeToType<BaseContact>();
                                actionResult = new ProcessActionResult
                                {
                                    Message = "",
                                    Status = true,
                                    Data = new
                                        {
                                            serializedObjectArr = arrList,
                                            tags = allTags
                                        },
                                    SerializedProperties = serializedType,
                                    Signature = signature
                                };
                                
                                
                                returnValue = LeadManagementHelper.Serialize(actionResult);
                                
                            }
                            
                           
                            break;
                        }
                #endregion
                #region GetTags
                case PageAction.GetTags:
                        {
                            ProcessActionResult contactsResult = curLoginUser.GetContacts();
                            List<BaseContact> contacts = (List<BaseContact>)contactsResult.Data;
                            string strAllTags = String.Join(",", contacts.Select(O => O.Tag).ToArray());

                            string[] allTags = strAllTags.Split(',').Distinct().ToArray();
                            
                            actionResult = new ProcessActionResult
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
                            contact.PredefinedTagValues = curLoginUser.GetPredefinedTagValues().ToArray();
                            actionResult = new ProcessActionResult {Status = true, Data = new {contact = contact}};
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }
                #endregion
                #region ViewAllGroups
                case PageAction.ViewAllGroups:
                        List<KeyValuePair<int, string>> groups = curLoginUser.GetContactGroups();
                        actionResult = new ProcessActionResult {Status = true, Data = new {groups = groups.ToArray()}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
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

            if (Action == PageAction.ToCSV)
            {
                string attachment = String.Format("attachment; filename=mycontacts-{0}.csv", DateTime.Now.ToShortDateString());
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "text/csv";
                Response.AddHeader("Pragma", "public");
            }
            Response.Write(returnValue);
        }
        
    }
}
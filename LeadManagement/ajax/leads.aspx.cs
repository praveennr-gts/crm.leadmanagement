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
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool sendNotification = false;
         
            switch (Action)
            {
                
                #region ViewAll, ToCSV
                case PageAction.ViewAll:
                case PageAction.ToCSV:
                    {
                        int mode = ActionParameters.GetInt("mode");
                        bool? showAgentList = ActionParameters.GetBoolorNull("showAgentList");
                        
                        List<Lead> myleads = curLoginUser.GetLeads(mode, ActionParameters.GetString("idleads"));
                        //myleads = myleads.Take(0).ToList();
                        if (mode > 0)
                        {
                            List<AgentInfo> myagents = curLoginUser.Agents;
                            if (showAgentList.GetValueOrDefault(false))
                            {
                                myagents = curLoginUser.BrokerAgents;
                            } 

                            foreach (Lead lead in myleads)
                            {
                                AgentInfo agentInfo =
                                    LeadManagementHelper.AgentLookupById(myagents, lead.IdAgent);

                                lead.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
                            }
                        }
                        if (Action == PageAction.ToCSV)
                        {
                            List<KeyValuePair<string, int>> leadType = curLoginUser.GetLeadType();
                            foreach(Lead lead in myleads)
                            {
                                KeyValuePair<string, int> type = leadType.FindAll(T => T.Value == lead.LeadType).FirstOrDefault();
                                lead.LeadTypeName = type.Equals(default(KeyValuePair<string, int>)) ? "" : type.Key;
                            }

                            returnValue = LeadManagementHelper.ToCsv<Lead>(",", myleads, new List<string> { "Name", "Email", "Phone", "LeadStatusName", "LeadTypeName", "LastActive", "AgentName" });
                            
                        }
                        else
                        {
                            returnValue = LeadManagementHelper.Serialize<Lead>(myleads, new List<string>
                                                                            {
                                                                                "Name", 
                                                                                "Email", 
                                                                                "Phone",
                                                                                "Tag",
                                                                                "LeadStatusName",
                                                                                "LeadStatus", 
                                                                                "LeadType", 
                                                                                "LastActive", 
                                                                                "AgentName", 
                                                                                "IdAgent", 
                                                                                "IdLead", 
                                                                                "ContactListingsCount", 
                                                                                "SavedListingsCount", 
                                                                                "SavedSearchesCount" ,
                                                                                "IsRegistered", 
                                                                                "IdUser"
                                                                            });
                        }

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
                                lead.ChildContacts = ContactController.GetChildContacs(lead.IdContact).ToArray();
                                returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Message = "", Status = true, Data = lead.ChildContacts });
                            }
                            
                            
                        }

                        break;
                    }
                #endregion
                #region GetLeadsGroupsContacts
                case PageAction.GetWizardContext:
                    {
                        ProcessActionResult actionResult;
                        try
                        {
                            //List<Lead> myleads = curLoginUser.GetLeads(0, ActionParameters.GetString("idleads"));
                            //var leads = myleads.Select(L => new {Name=L.Name,IdLead=L.IdLead}).ToArray();
                            List<Contact> mycontacts = curLoginUser.GetContacts();

                            string strAllTags = String.Join(",", mycontacts.Select(O => O.Tag).ToArray());
                            string[] allTags = strAllTags.Split(',').Distinct().ToArray();
                            allTags = allTags.Where(T => !String.IsNullOrEmpty(T)).ToArray();

                            var contacts = mycontacts.Select(C => new {Name=C.Name, IdContact=C.IdContact}).ToArray();
                            List<KeyValuePair<int, string>> groups = curLoginUser.GetContactGroups();
                            var gr = groups.Select(G => new {IdGroup=G.Key, Name=G.Value}).ToArray();
                            List<KeyValuePair<string, int>> leadStatus = curLoginUser.GetLeadStatus();
                        var statusgroup = leadStatus.Select(S => new {Name = S.Key, IdStatusGroup = S.Value}).ToArray();
                            List<Template> templates = curLoginUser.GetTemplates(ActionParameters.GetInt("type"));
                            
                            var temps = templates.Select(T => new {id = T.IdEmailTemplate, name = T.Name}).ToList();
                            temps.Insert(0, new {id = 0, name = "[Blank]"});

                            //gets the enum values for lead type
                            List<KeyValuePair<string, int>> leadType = curLoginUser.GetLeadType();
                            var lt = leadType.Select(L => new {IdLeadType = L.Value, Name = L.Key});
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
                                        taggroups = allTags.Select(T=> new {IdTag=T, Name=T}).ToArray(),
                                        leadtypegroups = lt
                                    }
                            };
                        }
                        catch(Exception ex)
                        {
                            actionResult = new ProcessActionResult{Status = false, Message="Error retrieving leads, groups and contacts"};
                            ExceptionLogger.LogException(new CRMException(String.Format("GetLeadsGroupsContacts {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Add Activity, notes
                case PageAction.AddLeadActivity:
                case PageAction.AddLeadNotes:
                    try
                    {

                        Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead==null || ActionParameters.GetInt("activitytype") == (int)ActivityType.Undefined)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
                        }
                        else
                        {
                            ProcessActionResult actionResult = curLoginUser.ProcessAction(PageAction.AddLeadActivity, ActionParameters);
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
                        if (ActionParameters.GetInt("idlead") > 0)
                        {
                            Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                            
                            if (lead==null)
                            {
                                //set error 500
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                            else
                            {
                                Contact c = curLoginUser.GetContact(lead.IdContact);
                                if(c!=null)
                                {
                                    lead.ExtraInfo = c.ExtraInfo;
                                }
                                lead.ContactListings = LeadController.GetContactListings(lead.IdLead, curLoginUser.Website).ToArray();
                                lead.ChildContacts = ContactController.GetChildContacs(lead.IdContact).ToArray();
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
                                    lead.SavedListingsCount = lead.SavedListings.Length;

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


                                List<KeyValuePair<string, int>> lookup =
                                    LeadController.GetActivityType(curLoginUser.IdAccountGroup, curLoginUser.IdAccount);

                                List<Activity> activities = LeadController.GetLeadActivities(lead.IdLead, curLoginUser.Configuration.GetBool("enableGTS"), curLoginUser.Token);

                                foreach (Activity act in activities)
                                {
                                    KeyValuePair<string, int> activity =
                                      lookup.FirstOrDefault(A => A.Value == Convert.ToInt32(act.Type));
                                    //assume there will be valid activity 
                                    act.DisplayType = activity.Key + ((act.ContactName != "") ? " - " + act.ContactName : "");
                                }
                                lead.Activities = activities.ToArray();

                                if (curLoginUser.Configuration.GetBool("enableGTS"))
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

                                returnValue = LeadManagementHelper.Serialize(lead);
                            }
                            
                        }
                        else
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters for action");
                        }
                        break;
                    }
                #endregion
                #region Reassign, Update, Delete, Create, Import Lead
                case PageAction.ReassignLead:
                case PageAction.Update:
                case PageAction.DeleteLead:
                case PageAction.ConvertToCustomer:
                    {
                        Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                        if (lead == null)
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                        }
                        else
                        {
                            ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                            if (Action == PageAction.ReassignLead)
                            {
                                sendNotification =
                                    (curLoginUser.Configuration.Exists("ShouldSendNotificationUponReassign") && curLoginUser.Configuration.GetBool("ShouldSendNotificationUponReassign"));
                            }
                            if (sendNotification && actionResult.Status)
                            {
                                string comments = ActionParameters.GetString("comments");
                                AgentInfo agentInfo =
                                          LeadManagementHelper.AgentLookupById(curLoginUser.Agents, ActionParameters.GetString("idagent"));
                                lead.ContactListings = LeadController.GetContactListings(lead.IdLead, curLoginUser.Website).ToArray();
                                if(lead.IsRegistered)
                                {
                                    lead.SavedListings =
                                     LeadController.GetSavedEntries(EntryType.Listing, lead.IdUser, curLoginUser.Website)
                                         .ToArray(); 
                                }
                                SendNotificationEmail(lead, agentInfo, comments, curLoginUser.Name);

                            }
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        
                        }
                        break;
                    }
                case PageAction.CreateLead:
                case PageAction.ImportLead:  //TODO - to be removed the functionality is being moved to utility
                case PageAction.CreateOpenHouseLead:
                {

                    if(Action==PageAction.CreateOpenHouseLead)
                    {
                        string iSsEmail = ActionParameters.Exists("isEmail") ? ActionParameters.GetString("isEmail") : "N";
                        if (iSsEmail.ToLower() == "y")
                        {
                            try
                            {
                                //0 For New Listings, 1 For Open House
                                Template dbtemplate = TemplateController.GetListingSearchTemplate(1);
                                List<Listing> listings = curLoginUser.GetListingsByIds(ActionParameters.GetString("IdRecord"));
                                Dictionary<string, object> renderData = new Dictionary<string, object>
                                                                            {
                                                                                {"Listings", listings},
                                                                                {
                                                                                    "IdRecords",
                                                                                    (listings != null)
                                                                                        ? String.Join(",",
                                                                                                      listings.Select(
                                                                                                          L => L.IdListing)
                                                                                                          .ToArray())
                                                                                        : ""
                                                                                    },
                                                                                {"Name", curLoginUser.Name},
                                                                                {"Phone", curLoginUser.Phone},
                                                                                {"Fax", curLoginUser.Fax},
                                                                                {"OfficePhone", curLoginUser.OfficePhone},
                                                                                {"PhotoUrl", curLoginUser.PhotoUrl},
                                                                                {
                                                                                    "AgentUrl",
                                                                                    (curLoginUser.UserType ==
                                                                                     UserType.Agent)
                                                                                        ? "/associate/" +
                                                                                          curLoginUser.IdUser
                                                                                        : ""
                                                                                    }
                                                                            };


                                string message =
                                Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);
                                //SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                                //MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", ActionParameters.GetString("email"), "irinak@gabriels.net", "Open House Registration Listing", message);
                                //smtpClient.Send(mailMessage);
                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException("Send open house listing error", ex));
                            }

                        }
                    }
                    ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                    returnValue = LeadManagementHelper.Serialize(actionResult);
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
                case PageAction.GetLeadRouting:
                    if (curLoginUser.UserType == UserType.Agent)
                    {
                       HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot set lead routing");
                    }
                    LeadRouting lRouter = curLoginUser.GetLeadRouting();
                    returnValue = LeadManagementHelper.Serialize(lRouter);
                    break;
                case PageAction.UpdateLeadRouting:
                    if (curLoginUser.UserType == UserType.Agent)
                    {
                        HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot update lead routing");
                    }
                    
                    returnValue = LeadManagementHelper.Serialize(curLoginUser.ProcessAction(Action, ActionParameters));
                    break;

                    #endregion
                #region GetCustomerInfo
                case PageAction.GetCustomerInfo:
                    CustomerInfo info = curLoginUser.GetCustomerInfo(ActionParameters.GetInt("idlead"));
                    returnValue = LeadManagementHelper.Serialize(info);
                    break;
                #endregion
                #region UpdateCustomerInfo
                case PageAction.UpdateCustomerInfo:
                    returnValue = LeadManagementHelper.Serialize(curLoginUser.ProcessAction(Action, ActionParameters));
                    break;
                #endregion

            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();

            if (Action == PageAction.ToCSV)
            {
                string attachment = String.Format("attachment; filename=myleads-{0}.csv", DateTime.Now.ToShortDateString());
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "text/csv";
                Response.AddHeader("Pragma", "public");
            }

            
            Response.Write(returnValue);
        }

        private void SendNotificationEmail(Lead Lead, AgentInfo Agent, string Comments, string NameFrom)
        {
            Dictionary<string, object> renderData = new Dictionary<string, object>
                                                        {
                                                            {"IdAgent", Agent.AgentId},
                                                            {"AgentName", Agent.AgentName},
                                                            {"Reassign", true},
                                                            {"LeadName", Lead.Name},
                                                            {"LeadPhone", Lead.Phone},
                                                            {"LeadEmail", Lead.Email},
                                                            {"Comments", Comments },
                                                            {"ContactListings", Lead.ContactListings},
                                                            {"SavedListings", Lead.SavedListings}
                                                        };

            if(Lead.IdUser > 0)
            {

            }
            //0 For Reassign, 1/2 for Sign Up/Register, 3 for Support
            Template dbtemplate = curLoginUser.GetNotificationTemplate(0);
            string message =
                Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);
            try
            {
                    SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);

            MailMessage mailMessage = MailUtility.GetMailMessage("crm@gabriels.net", 
                        Agent.Email, 
                        BaseConfiguration.SmtpSenderEmail, 
                        dbtemplate.Subject, 
                        message,
                        Agent.AgentName,
                        DisplayNameFrom: NameFrom,
                        LocalTestEmail: BaseConfiguration.LocalTestEmail, 
                        BCC: dbtemplate.DefaultBCC, 
                        CC: dbtemplate.DefaultCC);
                    smtpClient.Send(mailMessage);
               
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(string.Format("CMA Send Email Lead {0} Reassign Notification for {1}", Lead.IdLead, Agent.AgentId), ex));
            }
        }
    }

}
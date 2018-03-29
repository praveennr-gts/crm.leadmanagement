using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.InternalClasses;
using LeadManagement.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class LeadController
    {

        #region RequestLeadUpdate
        public static bool RequestLeadUpdate(int IdLead, string Comments)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@Comments", Comments),
                                            new SqlParameter("@IdLead", IdLead)
                                          
                                        };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_RequestLeadUpdate", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Request Lead Update {0}", IdLead), ex));
            }
            return false;
        }

        #endregion
        #region GetCustomerDocumentTypes
        public static List<KeyValuePair<string, int>> GetCustomerDocumentTypes()
        {
            var types = new List<KeyValuePair<string, int>>();

            try
            {
                var typeList = DbHelperSQL.RunProcedure("usp_GTS_GetCustomerDocumentType", new IDataParameter[] { }, "types");
                if (typeList != null)
                {
                    types.AddRange(from DataRow record in typeList.Tables[0].Rows select new KeyValuePair<string, int>(Convert.ToString(record["Name"]), Convert.ToInt16(record["IdDocumentType"])));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(string.Format("GTS Get Customer Document Type {0} Error"), ex));

            }
            return types;
        }
        #endregion
        /*
        public static ProcessActionResult  GetLeads_Cache(string IdAgent, int IdAccount, int IdAccountGroup, int Mode, string IdLeads)
       {

           List<Lead> leads = new List<Lead>();
           string signature = null;
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@Mode", Mode), 
                                               new SqlParameter("@IdLeads", IdLeads )
                                           };
           try
           {
               DataSet agentLeads = DbHelperSQL.RunProcedure("usp_CRM_GetSavedLeads", parameters, "Leads");
               if (agentLeads != null)
               {
                   leads.AddRange(from DataRow record in agentLeads.Tables[0].Rows select new Lead(record));
                   signature = Convert.ToString(agentLeads.Tables[1].Rows[0]["Signature"]);
                   //return new ProcessActionResult { Status = true, Message = "", Data = leads, Signature = signature };
                   return new ProcessActionResult { Status = true, Message = "", Data = leads };
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent Retrieving Leads for {0} Error ", IdAgent), ex));

           }

           return  new ProcessActionResult{Status = true, Message = "", Data=leads, Signature = signature};
       }*/
        #region GetLeadsById
        [RequiresAuthentication]
        public static List<Lead> GetLeads(int Mode = 1, string IdLeads = null, string IdAgent = null)
        {
            
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            
            if (currentUser.RecordType == RecordType.Agent)
            {
				IdAgent = FeatureConfiguration.IsFeatureEnabled("allowAgentAccessBrokerContacts") ? null : currentUser.IdUser;
            }

            List<Lead> leads = new List<Lead>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@Mode", Mode), 
                                               new SqlParameter("@IdLeads", IdLeads )
                                           };
            try
            {
                DataSet agentLeads = DbHelperSQL.RunProcedure("usp_CRM_GetSavedLeads", parameters, "Leads");
                if (agentLeads != null)
                {
                    leads.AddRange(from DataRow record in agentLeads.Tables[0].Rows select new Lead(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent Retrieving Leads for {0} Error ", IdAgent), ex));

            }

            return leads;
        }
        #endregion
        #region LatestLeadMessages
        [RequiresAuthentication]
        public static ProcessActionResult GetLatestLeadMessage(int RecordCount = 10)
       {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string AuthenticationToken = currentUser.Token;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
	        Website Website = currentUser.Website;
            ProcessActionResult result = new ProcessActionResult();
           List<LatestLeadMessage> leads = new List<LatestLeadMessage>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                              new SqlParameter("@IdAgent", IdAgent),
                                              new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                              new SqlParameter("@IdAccount", IdAccount),
                                              new SqlParameter("@RecordCount", RecordCount + 1) //we are checking if there are more records for the next page set - see logic for eof
                                           };
           
           
           try
           {
               DataSet latestLeadMessages = DbHelperSQL.RunProcedure("usp_CRM_GetLatestLeadMessage", parameters,
                                                                     "LatestLeadMessages");
               if (latestLeadMessages != null && latestLeadMessages.Tables.Count > 0)
               {
                   int pageNumber = RecordCount/10;
                   bool eof = false;
                   leads.AddRange(
                       (from DataRow record in latestLeadMessages.Tables[0].Rows
                        select new LatestLeadMessage(record, Website)).Skip((pageNumber - 1)*10));

                   if (leads.Count > 10)
                   {
                       leads = leads.Take(10).ToList();
                       eof = false;
                   }
                   else 
                   {
                       leads = leads.Take(leads.Count).ToList();
                       eof = true;
                   }

                   result.Status = true;
                   result.Data = new {leadMessage = leads.ToArray(), eof = eof};
                   result.Message = "";

               } else {

                    result.Status = false;
                    result.Data = null;
                    result.Message = "";
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetAgentLatestLeadMessage  Error {0} {1}", IdAgent, IdAccountGroup), ex));
               result.Status = false;
               result.Data = null;
               result.Message = "Error";
           }

           return result;

       }
        #endregion
        #region Stats
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetLatestLeadCount (int Mode, string IdAgentPassed = null)
       {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = IdAgentPassed ?? (currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null);
            List<KeyValuePair<string, int>> leadcounts = new  List<KeyValuePair<string, int>> ();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@TimeUnit ", Mode)
                                           };
           
         
           try
           {
               DataSet latestLeadCounts = DbHelperSQL.RunProcedure("usp_Report_GetLastestLeadCount", parameters, "LatestLeadCounts");
               if (latestLeadCounts != null)
               {
                   leadcounts.AddRange(from DataRow record in latestLeadCounts.Tables[0].Rows select new KeyValuePair<string, int>(DateTime.Parse(record["ReportDate"].ToString()).ToString("yyyy-MM-dd"), Convert.ToInt32(record["ReportCount"])));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GeLatestLeadCount  Error {0} {1} {2}",  IdAgent ?? "", IdAccount, IdAccountGroup), ex));

           }

           return leadcounts;

       }
        [RequiresAuthentication]
        public static List<ActivitySummary> GetAgentActivitySummary(int TimeUnit, string IdTeam, int IdLeadStatus)
       {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            List<ActivitySummary> summary = new List<ActivitySummary>();
           List<KeyValuePair<string, int>> activityLeadCount = new List<KeyValuePair<string, int>>();
           SqlParameter[]  parameters = new SqlParameter[]
                                           {
                                              new SqlParameter("@IdAccountGroup", IdAccountGroup ) ,
                                              new SqlParameter("@IdAccount", IdAccount ) ,
                                              new SqlParameter("@IdAgent", IdAgent) ,
                                              new SqlParameter("@IdTeam", IdTeam) ,
                                              new SqlParameter("@TimeUnit", TimeUnit),
                                              new SqlParameter("@IdLeadStatus", IdLeadStatus)
                                           };

           try
           {
               DataSet activitySummary = DbHelperSQL.RunProcedure("usp_Report_GetAgentActivitySummary", parameters, "ActivitySummary");
               if (activitySummary != null)
               {
                   summary.AddRange(from DataRow record in activitySummary.Tables[0].Rows select new ActivitySummary( record));
                   //TODO: will we return same data for all?
                   activityLeadCount.AddRange(from DataRow record in activitySummary.Tables[1].Rows
                                              select
                                                  new KeyValuePair<string, int>(Convert.ToString(record["AgentNameFirst"]),
                                                                   Convert.ToInt16(record["LeadCount"])));

                   foreach(ActivitySummary A in summary)
                   {
                       KeyValuePair<string, int> kvp = activityLeadCount.FindAll(L => L.Key == A.Name).FirstOrDefault();
                       if (!kvp.Equals(default(KeyValuePair<string, string>)))
                       {
                           A.LeadCount = kvp.Value;
                       }
                       
                   }
               }

               
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetAgentActivitySummary Error"), ex));

           }

           return summary;

       }
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetLatestActivityCount(int Mode, int IdActivityType, string IdAgentPassed = null)
       {
            var currentUser = AuthenticationManager.CurrentUser;
          
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;            
            string IdAgent = IdAgentPassed ?? (currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null);
            List<KeyValuePair<string, int>> leadcounts = new List<KeyValuePair<string, int>>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@ActivityType",  IdActivityType ), 
                                               new SqlParameter("@TimeUnit ", Mode)
                                           };

           try
           {
               DataSet latestActivityCounts = DbHelperSQL.RunProcedure("usp_Report_GetLeadActivityCount", parameters, "LatestActivitiesCounts");
               if (latestActivityCounts != null)
               {
                   leadcounts.AddRange(from DataRow record in latestActivityCounts.Tables[0].Rows select new KeyValuePair<string, int>(DateTime.Parse(record["ReportDate"].ToString()).ToString("yyyy-MM-dd"), Convert.ToInt32(record["ReportCount"])));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GeLatestActivityCount  Error {0} {1} {2}", IdAgent ?? "", IdAccount, IdAccountGroup), ex));

           }

           return leadcounts;

       }
        
        public static List<KeyValuePair<string, int>> GetLeadStatus(int IdAccount, int IdAccountGroup)
       {
            
            var watch = Stopwatch.StartNew();
           List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter( "@IdAccount", IdAccount)
                                           };
           try
           {
               DataSet leadStatus = DbHelperSQL.RunProcedure("usp_Configuration_LeadStatus", parameters, "LeadStatus");
               if (leadStatus != null)
               {
                   result.AddRange(from DataRow record in leadStatus.Tables[0].Rows select (new KeyValuePair<string, int>(Convert.ToString(record["Name"]), Convert.ToInt32(record["IdLeadStatus"]))));

               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetLeadStatus Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
           }
           watch.Stop();
           var elapsedMs = watch.ElapsedMilliseconds;
           ExceptionLogger.LogException(new CRMException(String.Format("GetLeadStatus {0}", elapsedMs)));
           return result;
       }
        public static List<KeyValuePair<string, int>> GetCustomerAllStatus()
        {
           List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
           SqlParameter[] parameters = new SqlParameter[]{};
           try
           {
               DataSet allStatus = DbHelperSQL.RunProcedure("usp_Configuration_GTS_CustomerLaunchStatus", parameters, "allstatus");
               if (allStatus != null)
               {
                   result.AddRange(from DataRow record in allStatus.Tables[0].Rows select (new KeyValuePair<string, int>(Convert.ToString(record["Name"]), Convert.ToInt32(record["IdLaunchStatus"]))));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException("LeadController GetLaunchAllStatus ", ex));
           }

           return result;
        }
        
       public static List<GTSCustomerLaunchStatus> GetCustomerStatusById(int IdLead)
       {

           List<GTSCustomerLaunchStatus> result = new List<GTSCustomerLaunchStatus>();
           List<KeyValuePair<string, DateTime>> temp = new List<KeyValuePair<string, DateTime>>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                                new SqlParameter("@IdLead", IdLead)
                                           };
           try
           {
               DataSet customerStatus = DbHelperSQL.RunProcedure("usp_GTS_GetCustomerLaunchStatus", parameters, "status");
               if (customerStatus != null)
               {
                   temp.AddRange(from DataRow record in customerStatus.Tables[0].Rows select (new KeyValuePair<string, DateTime>(Convert.ToString(record["Name"]), Convert.ToDateTime(record["DateCreated"]))));
                   //if not found then add as a last option 
                   bool launched = false;
                   temp.Add(new KeyValuePair<string, DateTime>("PresentTime", DateTime.Now));
                   if(temp.Count > 1)
                   {
                       for(int j=0; j < temp.Count+1 ;j++)
                       {
                           int duration = (temp[j + 1].Value.Subtract(temp[j].Value)).Days;
                           if (temp[j].Key == "LAUNCH")
                           {
                               duration = 0;
                           }
                           result.Add(new GTSCustomerLaunchStatus {Status=temp[j].Key,
                                                                   Duration = duration,
                                                                   Date = temp[j].Value.ToShortDateString()
                           });
                       }
                   }
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetLaunchStatusById IdLead:{0}", IdLead), ex));
           }

           return result;
       }
        [RequiresAuthentication]
        public static List<ActivityType> GetAllActivityType(int? IdTeam = null)
       {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            List<ActivityType> result = new List<ActivityType>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter( "@IdAccount", IdAccount),
                                                new SqlParameter( "@IdAgent", IdAgent),
                                                new SqlParameter( "@IdTeam", IdTeam)
                                           };
           try
           {
               DataSet activity = DbHelperSQL.RunProcedure("usp_Configuration_LeadActivity", parameters, "type");
               if (activity != null)
               {
                   result.AddRange(from DataRow row in activity.Tables[0].Rows
                                   //where Convert.ToString(row["AllowLogActivity"]) == "Y"
                                   select new ActivityType(row));

               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetActivityType Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
           }

           return result;
       }
        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>> GetActivityType()
       {
            var currentUser = AuthenticationManager.CurrentUser;
            
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

           List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter( "@IdAccount", IdAccount),
                                                new SqlParameter( "@IdAgent", IdAgent)
                                           };
           try
           {
               DataSet activity = DbHelperSQL.RunProcedure("usp_Configuration_LeadActivity", parameters, "type");
               if (activity != null)
               {
                   result.AddRange(from DataRow row in activity.Tables[0].Rows
                                   where Convert.ToString(row["AllowLogActivity"]) == "Y"
                                   select new KeyValuePair<string, int>(Convert.ToString(row["Description"]), Convert.ToInt32(row["ActivityType"])));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetActivityType Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
           }

           return result;
       }
       
        public static List<KeyValuePair<string, int>> GetLeadType(int IdAccount, int IdAccountGroup, string WebsiteName = null)
       {
           List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter( "@IdAccount", IdAccount)
                                           };
           try
           {

               DataSet leadtype = DbHelperSQL.RunProcedure("usp_Configuration_LeadType", parameters, "type");
               if (leadtype != null)
               {
                    bool useWebsiteNameForWebLeadType = false;
                  if(!String.IsNullOrEmpty(WebsiteName) && IdAccountGroup != 10 && IdAccountGroup != 170)
                  {
                        useWebsiteNameForWebLeadType = true;
                  }
                  foreach(DataRow record in leadtype.Tables[0].Rows)
                  {
                        string leadtypename = useWebsiteNameForWebLeadType && Convert.ToInt32(record["IdLeadType"]) == 10 ? WebsiteName : Convert.ToString(record["Name"]);
                        result.Add(new KeyValuePair<string, int>(leadtypename, Convert.ToInt32(record["IdLeadType"])));
                  }
                  
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetLeadType Error IdAccount:{0} IdAccountGroup:{1} ", IdAccount, IdAccountGroup), ex));
           }

           return result;
       }

        [RequiresAuthentication]
        public static List<KeyValuePair<string, int>>  GetLeadStatusCount(string IdAgentPassed = null )
       {
            var currentUser = AuthenticationManager.CurrentUser;            
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = IdAgentPassed ?? (currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null);
            List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdAccount", IdAccount)
                                           };
          
           
           try
           {
               DataSet leadStatusCount = DbHelperSQL.RunProcedure("usp_Report_GetLeadStatusCount", parameters, "LeadStatusCount");
               if (leadStatusCount != null)
               {
                   result.AddRange(from DataRow record in leadStatusCount.Tables[0].Rows select (new KeyValuePair<string, int>(Convert.ToString(record["Name"]), Convert.ToInt32(record["CNT"]))));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("LeadController GetLeadStatusCount  Error Agent:{0} IdAccount:{1} IdAccountGroup:{2} ", IdAgent ?? "", IdAccount, IdAccountGroup), ex));
           }

           return result;
       }

        #endregion
        #region GetUserLead
        [RequiresAuthentication]
        public static Lead GetLead(int LeadId)
       {
            //get the lead by idlead
            //set it and call get savedentries for searches and listings
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            string Name = currentUser.AppUserName;            
            bool AllowAccessBrokerContacts = FeatureConfiguration.IsFeatureEnabled("allowAgentAccessBrokerContacts");
            if (currentUser.RecordType == RecordType.Agent)
            {
                var Teams = TeamController.GetAgentTeams();
                AllowAccessBrokerContacts = Teams.Count > 0 || AllowAccessBrokerContacts;
            }

            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", LeadId),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                            new SqlParameter("@AllowAgentAccessBrokerContacts", AllowAccessBrokerContacts?"Y":"N")
                                        };
           try
           {
               DataSet leadset = DbHelperSQL.RunProcedure("usp_CRM_GetSavedLeadById", parameters, "Lead");
               if (leadset.Tables.Count > 0)
               {
                   DataRowCollection rows = leadset.Tables[0].Rows;
                   //the id is unique identifier we should have one lead
                   if (rows.Count > 0)
                   {
                       DataRow record = rows[0];
                       Lead lead = new Lead(record);

					   if (FeatureConfiguration.IsFeatureEnabled("enableGTS") || AllowAccessBrokerContacts || currentUser.RecordType != RecordType.Agent)
                        {
                            AgentInfo agentInfo = LeadManagementHelper.AgentLookupById(UserController.GetAgents(), lead.IdAgent);
                            lead.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
                            if (lead.AgentName == "[unassigned]") lead.IdAgent = "";
                        }else
                        {
                            //agent no teams, allowaccess is false, no gts
                            lead.AgentName = Name;
                        }
                        return lead;
                      

                    }
               }
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("CRM Lead {0}", LeadId), ex));
           }
           return null;
       }
        #endregion
        #region LeadRouting
        [RequiresAuthentication]
        public static List<FloorDuty>  GetFloorDutySchedule (string StartDate = null, string EndDate = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            List<FloorDuty> result = new List<FloorDuty>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@StartDate", StartDate),
                                               new SqlParameter("@EndDate", EndDate)
                                           };
            try
            {
                DataSet floorduty = DbHelperSQL.RunProcedure("usp_CRM_GetLeadRoutingFloorDutySchedule", parameters, "floorduty");
                if (floorduty != null && floorduty.Tables.Count>0 && floorduty.Tables[0].Rows.Count > 0)
                {
                    result.AddRange(from DataRow record in floorduty.Tables[0].Rows select new FloorDuty(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM user Retrieving floorduty schedule for {0}-{1} Error ", IdAccountGroup, IdAccount), ex));

            }
            return result; 

        }
        [RequiresAuthentication]
        public static List<KeyValuePair<int, string>> GetLeadRoutingType()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            List<KeyValuePair<int, string>> lrTypes = new List<KeyValuePair<int, string>>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdAccount", IdAccount)
                                           };
           try
           {
               DataSet leadRouting = DbHelperSQL.RunProcedure("usp_CRM_GetLeadRoutingType", parameters, "LeadRoutingType");
               if (leadRouting != null && leadRouting.Tables[0].Rows.Count > 0)
               {
                   lrTypes.AddRange(from DataRow record in leadRouting.Tables[0].Rows select new KeyValuePair<int,string>(Convert.ToInt32(record["RoutingMode"]), Convert.ToString(record["Name"])));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("CRM Broker Retrieving LeadRoutingTypes for {0}-{1} Error ", IdAccountGroup, IdAccount), ex));

           }

           return lrTypes;
        }
        [RequiresAuthentication]
        public static LeadRouting GetLeadRouting()
       {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;

            LeadRouting lrouting = new LeadRouting(); 
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdAccount", IdAccount)
                                           };
           try
           {
               DataSet leadRouting = DbHelperSQL.RunProcedure("usp_CRM_GetLeadRoutingConfiguration", parameters, "LeadRouting");
               if (leadRouting != null && leadRouting.Tables[0].Rows.Count > 0)
               {
                  lrouting =  new LeadRouting(leadRouting.Tables[0].Rows[0]);
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("CRM Broker Retrieving LeadRoutingSettings for {0}-{1} Error ", IdAccountGroup, IdAccount), ex));

           }

           return lrouting;
       }
        
        
        [RequiresAuthentication]
        public static bool RequestFloorDuty() {
            var currentUser = AuthenticationManager.CurrentUser;
            string UserId = currentUser.IdUser;
            string AuthenticationToken = currentUser.Token;
            return UpdateLeadRouting(true, 2, UserId, DateTime.Now, AuthenticationToken); 
        }
        [RequiresAuthentication]
        public static bool UpdateLeadRouting(bool Active, 
                                            int RoutingMode, 
                                            string RoutingAgentList, 
                                            DateTime DateTimeModified,
                                            string AuthenticationToken = null)
       {

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            if (currentUser.RecordType == RecordType.Agent) return false;
            

            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter("@Active", Active ? 'Y':'N'),
                                            new SqlParameter("@RoutingMode", RoutingMode),
                                            new SqlParameter("@RoutingAgentList", RoutingAgentList),
                                            new SqlParameter("@DateModified", DateTimeModified),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                        };
           try
           {
               int rowsAffected = 0;
               DbHelperSQL.RunProcedure("usp_CRM_UpdateLeadRoutingConfiguration", parameters, out rowsAffected);
               return (rowsAffected > 0);
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("Update Lead Routing for {0}-{1}", IdAccountGroup, IdAccount), ex));
           }
           return false;
       }
        #endregion
        [RequiresAuthentication]

        public static bool UpdateLead(int IdLead, 
           string Name, 
           string Email, 
           string Phone, 
           string Comments, 
           int LStatus, 
           int LType,
           string LFlag)
       {

            var currentUser = AuthenticationManager.CurrentUser;
            LFlag = currentUser.RecordType == RecordType.Agent ? null : LFlag;

            string AuthenticationToken = currentUser.Token;
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@Name", Name),
                                            new SqlParameter("@Email", Email),
                                            new SqlParameter("@Phone", Phone),
                                            new SqlParameter("@Comments", Comments),
                                            new SqlParameter("@IdLeadStatus", LStatus),
                                            new SqlParameter("@IdLeadType", LType),
                                            new SqlParameter("@LeadFlag", LFlag), 
                                        };
           try
           {
               int RowsAffected = 0;
               DbHelperSQL.RunProcedure("usp_CRM_UpdateLead", parameters, out RowsAffected);
               return (RowsAffected > 0);
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("Update Lead {0}{1}{2}{3} by {4}", IdLead, Name, Email, Phone, AuthenticationToken), ex));
           }
           return false;
       }
        [RequiresAuthentication]
        public static bool UpdateLeadStatus(int IdLead, int LStatus, string Reason, string Competitor, string Comments)
       {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@IdLeadStatus", LStatus),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                            new SqlParameter("@Reason", Reason),
                                            new SqlParameter("@Competitor", Competitor),
                                            new SqlParameter("@Comments", Comments)
                                        };
           try
           {
               int rowsAffected = 0;
               DbHelperSQL.RunProcedure("usp_GTS_UpdateLeadStatus", parameters, out rowsAffected);
               return (rowsAffected > 0);
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("Update GTSLead Status {0}", IdLead), ex));
           }
           return false;
       }

       public static bool StartLeadRouting(int IdLead) { 
        
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", IdLead)
                                        };
           try
           {
               int rowsAffected = 0;
               DbHelperSQL.RunProcedure("usp_Utility_StartLeadRouting", parameters, out rowsAffected);
               return (rowsAffected > 0);
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("Start Lead Routing {0}", IdLead), ex));
           }
           return false;
       }
       public static bool DeleteLead(int IdLead,  int IdContact, bool MarkAsSpam = false)
       {
           SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@RemoveContact", (IdContact==0)? 'Y':'N'),
                                            new SqlParameter("@MarkSpam", MarkAsSpam? 'Y':'N')
                                        };
           try
           {
               int rowsAffected = 0;
               DbHelperSQL.RunProcedure("usp_CRM_DeleteLead", parameters, out rowsAffected);
               return (rowsAffected > 0);
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("Delete Lead {0} {1}", IdLead, (IdContact==0)? " - with contact":""), ex));
           }
           return false;
       }
       
        [RequiresAuthentication]
        public static int CreateLead(
           string Name, 
           string Email, 
           string Phone, 
           string IdAgentPassed, 
           string Comments, 
           int LStatus, 
           int LType, 
           string LFlag, 
           string Type = null,
           string Consultant = null,
           decimal? Budget = null)
       {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : IdAgentPassed;
            string AuthenticationToken = currentUser.Token;
            LFlag = currentUser.RecordType == RecordType.Agent ? null : LFlag;
            
           int idLead = -1;
           SqlParameter[] parameters = new SqlParameter[]
                                        {

                                            new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                            new SqlParameter("@Name", Name),
                                            new SqlParameter("@Email", Email),
                                            new SqlParameter("@Phone", Phone),
                                            new SqlParameter("@IdAgent", IdAgent),
                                            new SqlParameter("@Comments", Comments),
                                            new SqlParameter("@IdLeadStatus", LStatus),
                                            new SqlParameter("@IdLeadType", LType),
                                            new SqlParameter("@LeadFlag", LFlag),
                                            new SqlParameter("@ContactType", Type),
                                            new SqlParameter("@Consultant",Consultant),
                                            new SqlParameter("@Budget", Budget)
                                        };
           try
           {
               DataSet result = DbHelperSQL.RunProcedure("usp_CRM_CreateLead", parameters, "lead");
               if (result.Tables[0].Rows.Count > 0)
               {
                   idLead = Convert.ToInt32(result.Tables[0].Rows[0]["IdLead"]);
               }
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("Update Lead {0}{1}{2}{3} by {4}", IdAccount, Name, Email, Phone, AuthenticationToken), ex));
           }
           return idLead; 
       }
        [RequiresAuthentication]
        public static bool IsAuthorizedReassignAgentLead() {
            var currentUser = AuthenticationManager.CurrentUser;
            var Teams = TeamController.GetAgentTeams();
            return !(currentUser.RecordType == RecordType.Agent && Teams.Count == 0 &&
								!FeatureConfiguration.IsFeatureEnabled("enableGTS"));
        }
        [RequiresAuthentication]
        public static bool ReassignAgentLead(int IdLead, string IdAgent, string Comments, string ShouldNotifyAgentByEmail = "Y")
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAppUser", IdAppUser),
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@IdAgent", IdAgent),
                                            new SqlParameter( "@Comments", Comments),
                                            new SqlParameter( "@ShouldNotifyAgentByEmail", ShouldNotifyAgentByEmail)
                                        };
            try
            {
                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_ReassignLead", parameters, out RowsAffected);
                return (RowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ReassignAgentLead Lead {0}{1}", IdLead, IdAgent), ex));
            }
            return false;
            
        }
        [RequiresAuthentication]
        public static bool AddLeadActivity(int IdLead, int ActivityType,string Comments, int IdContact, string IdRecord = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            int IdAppUser = currentUser.IdAppUser;

            string lineBreak = "(\\r\\n)+";
          Regex reg = new Regex(lineBreak);
          Comments = reg.Replace(Comments, "--");
          List<SqlParameter> parameters = new List<SqlParameter>
                                        {
                                            new SqlParameter("@IdAppUser", IdAppUser),
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@ActivityType ", ActivityType),
                                            new SqlParameter("@IdAgent", IdAgent ),
                                            new SqlParameter("@Comments", Comments),
                                            new SqlParameter("@IdRecord", IdRecord)
                                        };
           if(IdContact>-1)
           {
               parameters.Add(new SqlParameter("@IdContact", IdContact));
           }
           try
            {
                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_AppendLeadActivity", parameters.ToArray(), out RowsAffected);
                return (RowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddLeadActivity Lead {0}{1}", IdLead, IdAgent), ex));
            }
            return false;

        }
       public static List<SavedEntry> GetSavedEntries(EntryType Type, int IdUser, Website Website)
        {
            List<SavedEntry> entries = new List<SavedEntry>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdUser", IdUser),
                                            new SqlParameter("@IdWebsite", Website.IdWebsite),
                                            new SqlParameter("@EntryType", (Type == EntryType.Listing)?"Listing":"Search")
                                        };
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetSavedEntries", parameters, (Type == EntryType.Listing) ? "Listing" : "Search");
                entries.AddRange(from DataRow row in result.Tables[0].Rows select new SavedEntry(row, Type, Website));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("GetSavedEntries IdUser={0} IdWebsite={1}", IdUser, Website.IdWebsite), ex));

            }
            return entries;
        }
       public static List<Activity> GetLeadActivities(int IdLead, bool EnableGTS)
        {
            List<Activity> activities = new List<Activity>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", IdLead)
                                        };
            try
            {
                DataSet activitiesData = DbHelperSQL.RunProcedure("usp_CRM_GetLeadActivities", parameters, "Activities");
                if (activitiesData != null)
                {
                    activities.AddRange(from DataRow record in activitiesData.Tables[0].Rows select new Activity(record, EnableGTS));
                   
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("GetLeadActivities Lead {0}", IdLead), ex));
            }
            return activities;
        }
       
       public static List<ContactListing> GetContactListings(int IdLead, Website Website)
       {
            List<ContactListing> contactListings = new List<ContactListing>();
            if (IdLead > 0)
            {
                SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", IdLead )
                                        };
                try
                {
                    DataSet listings = DbHelperSQL.RunProcedure("usp_CRM_GetContactListings", parameters, "ContactedListings");
                    if (listings != null)
                    {
                        contactListings.AddRange(from DataRow record in listings.Tables[0].Rows select new ContactListing(record, Website.WebsiteUrl));
                    }
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("LeadConteroller GetContactListings  IdLead={0}", IdLead), ex));
                }
            }
            
            return contactListings;
        }

        [RequiresAuthentication]
        public static List<MyPortfolioUser> GetPortfolioUsers()
       {
            var currentUser = AuthenticationManager.CurrentUser;
            if (currentUser.RecordType == RecordType.Agent)
                return new List<MyPortfolioUser>();

            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            int IdWebsite = currentUser.Website.IdWebsite;
            string WebsiteUrl = currentUser.Website.WebsiteUrl;
            List<MyPortfolioUser> users = new List<MyPortfolioUser>();
            
            //TODO: procedure for getting registered users
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdWebsite", IdWebsite),
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                        };
           try
           {
               DataSet websiteUsers = DbHelperSQL.RunProcedure("usp_CRM_GetMyPortfolioUsers", parameters, "Users");
               if (websiteUsers != null)
               {
                   users.AddRange(from DataRow record in websiteUsers.Tables[0].Rows select new MyPortfolioUser(record));
                   
               }
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("Getting MyPortfolio users for IdWebsite:{0}; Url:{1}", IdWebsite.ToString(), WebsiteUrl), ex));
           }
           return users;
       }
        [RequiresAuthentication]
        public static int ConvertPortfolioUserToLead(int IdUser)
       {

            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;            
            int IdWebsite = currentUser.Website.IdWebsite;

            int leadId = -1;
           //TODO: procedure for getting registered users
           SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdUser", IdUser),
                                            new SqlParameter("@IdWebsite", IdWebsite),
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                        };
           try
           {
               DataSet lead = DbHelperSQL.RunProcedure("usp_CRM_ConvertMyPortfolioUserToLead", parameters, "Lead");
               if (lead != null)
               {
                   DataRow r = lead.Tables[0].Rows[0];
                   leadId = Convert.ToInt32(r["IdLead"]);
               }
           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("ConvertPortfolioUserToLead:{0}", IdUser), ex));
           }
           return leadId;

           
       }

       public static bool UpdateLaunchStatus(int IdLead, int IdLaunchStatus, string DateCreated)
        {            
            List<SqlParameter> parameters = new List<SqlParameter>
                                        {
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@IdLaunchStatus", IdLaunchStatus),
                                            new SqlParameter("@DateCreated", string.IsNullOrEmpty(DateCreated) ? null : DateCreated)
                                        };
            try
            {
                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_GTS_UpdateCustomerLaunchStatus", parameters.ToArray(), out RowsAffected);
                return (RowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateLaunchStatus for {0} to new status[{1}]",IdLead, IdLaunchStatus), ex));
            }

            return false;
        }
       public static int CreateOpenHouseLead(Website Website, 
            int IdAccount, 
            int IdAccountGroup, 
            string Name, 
            string Email, 
            string Phone, 
            string IdRecord)
        {
            //TODO: Should we use usp_CRM_SaveLead procedure? Anyway I am passing all the parameters 
            //TODO: that we possible can have on the register form.

            return 1;
        }
        
        public static List<KeyValuePair<string,string>> GetLeadFlag(int IdAccount, int IdAccountGroup)
        {

            List<KeyValuePair<string, string>> leadFlag = new List<KeyValuePair<string, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet dealSSet = DbHelperSQL.RunProcedure("usp_Configuration_LeadFlag", parameters, "deals");
                if (dealSSet != null)
                {
                    leadFlag.AddRange(from DataRow record in dealSSet.Tables[0].Rows select new KeyValuePair<string, string>(Convert.ToString(record["LabelClass"]), Convert.ToString(record["LeadFlag"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetLeadFlag for {0}-{1} Error ", IdAccount, IdAccountGroup), ex));

            }
            return leadFlag;
            
        }

        #region CustomerInfo related calls
        public static CustomerInfo GetCustomerInfo(int IdLead)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", IdLead)
                                        };
            try
            {
                DataSet customerInfo = DbHelperSQL.RunProcedure("usp_GTS_GetCustomerInfo", parameters, "cInfo");
                if (customerInfo.Tables.Count > 0)
                {
                    DataRowCollection rows = customerInfo.Tables[0].Rows;
                    //the id is unique identifier we should have one lead
                    if (rows.Count > 0)
                    {
                        DataRow record = rows[0];
                        return new CustomerInfo(record);

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("GTS: Getting Customer Info for Lead {0}", IdLead), ex));
            }
            return new CustomerInfo();  
        }

        public static bool UpdateCustomerInfo(int IdLead, 
                                            string IdAgentSales, 
                                            string IdAgentCsm, 
                                            int IdContractTerm, 
                                            int IdWebsite,
                                            int ImplementationCycle,
                                            int ImplementationType,
                                            int? Monthly_AdvanceAgentWebsite = null,
                                            int? Powering_Affinity = null,
                                            int? Powering_Xcelerate = null,
                                            int? Implementation_Affinity = null,
                                            int? Implementation_Xcelerate = null,
                                            int? CustomerTier = null, 
                                            string BetaSiteUrl = null,
                                            string ProductionLaunchUrl = null,
                                            string EstimatedLaunchDate = null)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@IdAgent_Sales", IdAgentSales),
                                            new SqlParameter("@IdAgent_CSM", IdAgentCsm),
                                            new SqlParameter("@IdContractTerm", IdContractTerm),
                                            new SqlParameter("@IdWebsite", IdWebsite),
                                            new SqlParameter("@ImplementationCycle", ImplementationCycle),
                                            new SqlParameter("@ImplementationType", ImplementationType),
                                            new SqlParameter("@Powering_Affinity", Powering_Affinity),
                                            new SqlParameter("@Powering_Xcelerate", Powering_Xcelerate),
                                            new SqlParameter("@Implementation_Affinity", Implementation_Affinity),
                                            new SqlParameter("@Implementation_Xcelerate", Implementation_Xcelerate),
                                            new SqlParameter("@CustomerTier", CustomerTier),
                                            new SqlParameter("@BetaSiteUrl", BetaSiteUrl),
                                            new SqlParameter("@ProductionLaunchUrl", ProductionLaunchUrl),
                                            new SqlParameter("@EstimatedLaunchDate", EstimatedLaunchDate),
                                            new SqlParameter("@Monthly_AdvanceAgentWebsite", Monthly_AdvanceAgentWebsite)
                                        };
            try
            {
                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_GTS_UpdateCustomerInfo", parameters, out RowsAffected);
                return (RowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Update Customer Info Error {0}", IdLead), ex));
            }
            return false;
        }
        #endregion

        
        public static bool XcelerateConnect(int IdLead, string IdListingsList)
        {
            bool result = false;
           List<SqlParameter> parameters = new List<SqlParameter>
                                        {
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@IdListingsList", IdListingsList)
                                        };
            try
            {
                DbHelperSQL.RunProcedure("usp_CRM_AppendRecommendedListings", parameters.ToArray(), "ConnecteLead");
                result = true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("XcelerateConnect Lead {0}[{1}]", IdLead, IdListingsList), ex));
            }

            return result;
        }

        #region AssociateLeadListings
        public static bool AddLeadListingAssociation(int IdLead, 
                                                    string Message,
                                                    string IdListing,
                                                    string Title,
                                                    string PropertyThumbnail, 
                                                    string Channel
                                                    )
        {
            string strSqlProcedureLog = "";
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@Message", Message),
                                            new SqlParameter("@IdRecord", IdListing),
                                            new SqlParameter("@Title", Title),
                                            new SqlParameter("@PropertyThumbnail", PropertyThumbnail),
                                            new SqlParameter("@Channel", Channel)
                                        };
            try
            {
                strSqlProcedureLog = "usp_CRM_AppendLeadRecordAssociation " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_AppendLeadRecordAssociation", parameters, out rowsAffected);
                return (rowsAffected > 0);
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM AssociateLeadListings DB Error: [{0}]", strSqlProcedureLog), ex), true);
               
            }
            return false;

        }
        [RequiresAuthentication]
        public static bool DeleteLeadRecordAssociation(int IdLeadRecordAssociation)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            string strSqlProcedureLog = "";
            bool result = false;
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLeadRecordAssociation", IdLeadRecordAssociation),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                          

                                        };


            try
            {
                strSqlProcedureLog = "usp_CRM_DeleteLeadRecordAssociation " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                DbHelperSQL.RunProcedure("usp_CRM_DeleteLeadRecordAssociation", parameters.ToArray(), "LeadRecordAssociation");
                result = true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_CRM_DeleteLeadRecordAssociation DB ERROR  [{0}]", strSqlProcedureLog), ex));
            }

            return result;
        }
        #endregion



        [RequiresAuthentication]
        public static bool SaveCustomerAccountHealthSurvey(int IdLead,            
            int RatingOverall, 
            string CommentsOverall, 
            int RatingAffinity, 
            string CommentsAffinity,
            int RatingXcelerate,
            string CommentsXcelerate,
            int RatingCustomerService, 
            string CommentsCustomerService)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string IdUser = currentUser.IdUser;
            string strSqlProcedureLog = "";
            bool result = false;
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@CreatedBy", IdUser),
                                            new SqlParameter("@RatingOverall", RatingOverall),
                                            new SqlParameter("@CommentsOverall", CommentsOverall),
                                            new SqlParameter("@RatingAffinity", RatingAffinity),
                                            new SqlParameter("@CommentsAffinity", CommentsAffinity),
                                            new SqlParameter("@RatingXcelerate", RatingXcelerate),
                                            new SqlParameter("@CommentsXcelerate", CommentsXcelerate),
                                            new SqlParameter("@RatingCustomerService", RatingCustomerService),
                                            new SqlParameter("@CommentsCustomerService", CommentsCustomerService)
                                           
                                        };


            try
            {
                strSqlProcedureLog = "usp_GTS_SaveCustomerAccountHealthSurvey " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                DbHelperSQL.RunProcedure("usp_GTS_SaveCustomerAccountHealthSurvey", parameters.ToArray(), "Survey");
                result = true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("SaveCustomerAccountHealthSurvey DB ERROR  [{0}]", strSqlProcedureLog), ex));
            }

            return result;

        }
        [RequiresAuthentication]
        public static List<FollowUpLead> GetFollowUpLeads()
        {
            var currentUser = AuthenticationManager.CurrentUser;           
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;           
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

          
            List<FollowUpLead> leads = new List<FollowUpLead>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                           };
            try
            {
                DataSet followupLeads = DbHelperSQL.RunProcedure("usp_CRM_GetFollowUpLeadList", parameters, "FollowupLeads");
                if (followupLeads != null)
                {
                    leads.AddRange(from DataRow record in followupLeads.Tables[0].Rows select new FollowUpLead(record));                    
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM  Retrieving FollowupLeads for {0} Error ", IdAgent), ex));
            }

            return leads;
        }

        [RequiresAuthentication]
        public static bool ForwardLead(int IdLead , string Email)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            List<SqlParameter> parameters = new List<SqlParameter>
                                        {
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@Email", Email),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                        };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_ForwardLead", parameters.ToArray(), out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ForwardLead LeadId {0} to email [{1}] token [{2}]", IdLead, Email, AuthenticationToken), ex));
            }
            return false;
        }

        public static LogMPSEmail GetMPSEmailById(int idEmail)
        {
            
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdLogMPSEmail", idEmail)
                                           };
            try
            {
                DataSet logemail = DbHelperSQL.RunProcedure("usp_CRM_GetLogMPSEmailById", parameters, "emails");
                if (logemail != null && logemail.Tables.Count >0 && logemail.Tables[0].Rows.Count>0)
                {
                    LogMPSEmail email = new LogMPSEmail(logemail.Tables[0].Rows[0]);
                    return email;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM  Calling GetMPSEmailById for {0} Error ", idEmail), ex));
            }

            return null;
        }

        #region Lead ReferallInfo related calls
        public static List<KeyValuePair<int, string>> GetLeadReferralSources()
        {
            List<KeyValuePair<int, string>> categories = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@Type", 1)
                                        };
            try
            {
                DataSet leadtype = DbHelperSQL.RunProcedure("usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories", parameters, "category");
                if (leadtype.Tables.Count > 0)
                {
                    DataRowCollection rows = leadtype.Tables[0].Rows;
                    //the id is unique identifier we should have one lead
                    if (rows.Count > 0)
                    {
                        categories.AddRange(from DataRow record in rows select new KeyValuePair<int, string>(Convert.ToInt16(record["IdSource"]), Convert.ToString(record["Name"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Getting GetLeadReferralCategory error", ex));
            }
            return categories;
        }
        public static List<KeyValuePair<int, string>> GetLeadReferralCategory()
        {
            List<KeyValuePair<int, string>> categories = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@Type", 4)
                                        };
            try
            {
                DataSet leadtype = DbHelperSQL.RunProcedure("usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories", parameters, "category");
                if (leadtype.Tables.Count > 0)
                {
                    DataRowCollection rows = leadtype.Tables[0].Rows;
                    //the id is unique identifier we should have one lead
                    if (rows.Count > 0)
                    {
                        categories.AddRange(from DataRow record in rows select new KeyValuePair<int, string>(Convert.ToInt16(record["IdCategory"]), Convert.ToString(record["Name"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Getting GetLeadReferralCategory error", ex));
            }
            return categories;
        }
        public static List<KeyValuePair<int, string>> GetLeadReferralStatus()
        {
            List<KeyValuePair<int, string>> status = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@Type", 3)
                                        };
            try
            {
                DataSet leadtype = DbHelperSQL.RunProcedure("usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories", parameters, "status");
                if (leadtype.Tables.Count > 0)
                {
                    DataRowCollection rows = leadtype.Tables[0].Rows;
                    //the id is unique identifier we should have one lead
                    if (rows.Count > 0)
                    {
                        status.AddRange(from DataRow record in rows select new KeyValuePair<int, string>(Convert.ToInt16(record["IdLeadStatus"]), Convert.ToString(record["Name"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Getting GetLeadReferralStatus error", ex));
            }
            return status;
        }
        public static List<KeyValuePair<string, string>> GetLeadReferralAgents()
        {
            List<KeyValuePair<string, string>> status = new List<KeyValuePair<string, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@Type", 2)
                                        };
            try
            {
                DataSet leadtype = DbHelperSQL.RunProcedure("usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories", parameters, "brokers");
                if (leadtype.Tables.Count > 0)
                {
                    DataRowCollection rows = leadtype.Tables[0].Rows;
                    //the id is unique identifier we should have one lead
                    if (rows.Count > 0)
                    {
                        status.AddRange(from DataRow record in rows select new KeyValuePair<string, string>(Convert.ToString(record["Idagent"]), Convert.ToString(record["Name"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Getting usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories error", ex));
            }
            return status;
        }
        [RequiresAuthentication]
        public static bool DeleteLeadReferral(int IdReferral) {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<SqlParameter> parameters = new List<SqlParameter>
                                        {
                                            new SqlParameter("@IdReferral", IdReferral),
                                            new SqlParameter("@IdAppUser", IdAppUser)
                                        };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteLeadReferralById", parameters.ToArray(), out rowsAffected);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteLeadReferral Idreferral {0}", IdReferral), ex));
            }
            return false;
        }

        [RequiresAuthentication]

        public static FilteredTableSearchResult GetLeadReferrals(int ReferralType, 
            DateTime? start = null, 
            DateTime? end = null, 
            string service = null, 
            int RecordsFrom = 0, 
            int? RecordsTo = null,
            string SearchTerm = null, 
            string OrderBy = "Date", 
            bool OrderAscending = true)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;
            List<LeadReferralInfo> referrals = new List<LeadReferralInfo>();            
            var totalResults = 0;
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@ReferralType", ReferralType),
                                            new SqlParameter("@IdAppUser", IdAppUser),
                                            new SqlParameter("@RecordsFrom", RecordsFrom + 1),
                                            new SqlParameter("@RecordsTo", RecordsTo.HasValue ? (object) RecordsTo.Value : null),
                                            new SqlParameter("@SearchTerm", string.IsNullOrEmpty(SearchTerm) ? null : SearchTerm),
                                            new SqlParameter("@OrderBy", string.IsNullOrEmpty(OrderBy) ? null : OrderBy),
                                            new SqlParameter("@OrderAscending", OrderAscending)
                                        };
            try
            {
                string strSqlProcedureLog = "usp_CRM_GetLeadReferrals " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));
                DataSet leadreferrals = DbHelperSQL.RunProcedure("usp_CRM_GetLeadReferrals", parameters, "lrInfo");
                if (leadreferrals.Tables.Count > 0)
                {
                    DataRowCollection rows = leadreferrals.Tables[0].Rows;
                    //the id is unique identifier we should have one lead
                    if (rows.Count > 0)
                    {
                       referrals.AddRange(from DataRow record in rows select new LeadReferralInfo(record));
                       totalResults = (int)rows[0]["TotalResults"];
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Getting Lead Referrals  for  {0} type", ReferralType), ex));
            }
            return new FilteredTableSearchResult { Data = referrals, TotalResults = totalResults };
        }
        [RequiresAuthentication]
        public static LeadReferralInfo GetLeadReferralInfo(int IdReferral)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdReferral", IdReferral),
                                            new SqlParameter("@IdAppUser", IdAppUser)
                                        };
            try
            {
                DataSet leadreferralinfo = DbHelperSQL.RunProcedure("usp_CRM_GetLeadReferralsById", parameters, "lrInfo");
                if (leadreferralinfo.Tables.Count > 0 )
                {
                    DataRowCollection rows = leadreferralinfo.Tables[0].Rows;
                    //the id is unique identifier we should have one lead
                    if (rows.Count > 0)
                    {
                        DataRow record = rows[0];
                        return new LeadReferralInfo(record);

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Getting Lead Referral Info  IdReferral {0}", IdReferral), ex));
            }
            return new LeadReferralInfo ();
        }
        [RequiresAuthentication]
        public static bool AddLeadReferralInfo( int IdLead,
                                                string Date,
                                                string ReferralSource ,
                                                string ReferringAgent, 
                                                string ReceivingBroker,
                                                string BrokerContact ,
                                                string PhoneNo,
                                                string ClientName, 
                                                string ClientPhoneNo,
                                                string Service,
                                                string Address,
                                                string Category ,
                                                decimal? AgentFee ,
                                                string FollowUp ,
                                                decimal? ReferralDueOut ,
                                                string Notes ,
                                                string Status ,
                                                decimal? ContractPrice,
                                                string ClosingDate,
                                                decimal? SalePrice ,
                                                decimal? ActionCommission ,
                                                decimal? ReferralReceived,
                                                decimal? ReferralPaidOut ,
                                                string Property,
                                                decimal? PaidToCartus,
                                                decimal? PaidToAgent,                                                
                                                string CheckMailed,
                                                int? ReferralType,                                                
                                                string IdAgent,
                                                int? Registered 
                                                )
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<SqlParameter> parameters = new List<SqlParameter>
                                        {
                                            new SqlParameter("@IdAppUser", IdAppUser),
                                            new SqlParameter("@IdLead", IdLead),
                                            new SqlParameter("@Date", Date),
                                            new SqlParameter("@ReferralSource", ReferralSource),
                                            new SqlParameter("@ReferringAgent", ReferringAgent),
                                            new SqlParameter("@ReceivingBroker", ReceivingBroker ),
                                            new SqlParameter("@BrokerContact", BrokerContact),
                                            new SqlParameter("@PhoneNo", PhoneNo),
                                            new SqlParameter("@ClientName", ClientName),
                                            new SqlParameter("@ClientPhoneNo", ClientPhoneNo),
                                            new SqlParameter("@Service", Service ),
                                            new SqlParameter("@Address", Address),
                                            new SqlParameter("@Category", Category),
                                            new SqlParameter("@AgentFee", AgentFee ),
                                            new SqlParameter("@FollowUp", FollowUp ),
                                            new SqlParameter("@ReferralDueOut", ReferralDueOut),
                                            new SqlParameter("@Notes", Notes ),
                                            new SqlParameter("@Status", Status),
                                            new SqlParameter("@ContractPrice", ContractPrice),
                                            new SqlParameter("@ClosingDate", ClosingDate),
                                            new SqlParameter("@SalePrice", SalePrice),
                                            new SqlParameter("@ActionCommission", ActionCommission),
                                            new SqlParameter("@ReferralReceived", ReferralReceived),
                                            new SqlParameter("@ReferralPaidOut", ReferralPaidOut),
                                            new SqlParameter("@Property", Property ),
                                            new SqlParameter("@PaidToCartus", PaidToCartus),
                                            new SqlParameter("@PaidToAgent", PaidToAgent),
                                            new SqlParameter("@CheckMailed", CheckMailed),
                                            new SqlParameter("@ReferralType", ReferralType),
                                            new SqlParameter("@IdAgent", IdAgent)
                                        };
            try
            {
                SqlParameter p = new SqlParameter();
                p.SqlDbType = SqlDbType.Bit;
                p.Value = Registered;
                p.ParameterName = "@Registered";
                parameters.Add(p);

                string strSqlProcedureLog = "usp_CRM_AddLeadReferral " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_AddLeadReferral", parameters.ToArray(), out RowsAffected);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Add/Update Lead Referral Info Error {0}", IdLead), ex));
            }
            return false;
        }
        [RequiresAuthentication]
        public  static bool AddLeadReferralSources(string SourceNames)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            List<SqlParameter> parameters = new List<SqlParameter>
                                        {
                                            new SqlParameter("@IdAppUser", IdAppUser),
                                            new SqlParameter("@SourceNames", SourceNames)
                                        };
                try
                {
                    string strSqlProcedureLog = "usp_CRM_AddLeadReferralSources " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                    ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                    int RowsAffected = 0;
                    DbHelperSQL.RunProcedure("usp_CRM_AddLeadReferralSource", parameters.ToArray(), out RowsAffected);
                    return true;
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("Add/Update Lead Referral Sources Error {0}", SourceNames), ex));
                }
                return false;
            
        }
        #endregion
    }

}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;



namespace Gabriels.CRM.LeadManagement
{
    public class Broker : LoginUserBase, ILoginUser
    {
        #region Fields and Properties
        public override string Name
        {
            get { return !_EneRecord.ContainsKey("BrokerName") ? "" : Convert.ToString(_EneRecord["BrokerName"]); }
        }
        public override UserType UserType
        {
            get { return UserType.Broker; }
        }
        public override string Phone
        {
            get { return !_EneRecord.ContainsKey("Agent1Phone2") ? "" : Convert.ToString(_EneRecord["Agent1Phone2"]); }
        }
        public override string OfficePhone
        {
            get { return !_EneRecord.ContainsKey("BrokerPhonePrimary") ? "" : Convert.ToString(_EneRecord["BrokerPhonePrimary"]); }
        }
        #endregion

        #region Constructor
        public Broker(int IdAccountGroup, int IdAccount, string UserEmail, string Token, string UserFacebookUrl, string UserTwitterUrl, string UserLinkedInUrl,string UserLeadRoutingEnabled, Website Website, RecordType RecordType,  string FeatureConfiguration, bool GoogleSyncEnabled)
            : base(IdAccountGroup, IdAccount.ToString(), IdAccount, UserEmail, Token, UserFacebookUrl, UserTwitterUrl, UserLinkedInUrl,UserLeadRoutingEnabled, Website, RecordType,  FeatureConfiguration, GoogleSyncEnabled)
        {
        }
        #endregion

        #region Overrides

        public override ProcessActionResult GetLeads(int Mode, string IdLeads, string IdAgent)
        {
            if(string.IsNullOrEmpty(IdAgent))
            {
                //getting all broker leads
                return LeadController.GetLeads(null, this.IdAccount, this.IdAccountGroup, Mode, IdLeads);
            }
            else
            {
                //returning selected agent's leads
                return LeadController.GetLeads(IdAgent, this.IdAccount, this.IdAccountGroup, Mode, IdLeads);
            }
            
        }

        public override ProcessActionResult GetContacts(int Mode = 1, string IdContacts = null, string IdAgent = null)
        {
            return ContactController.GetContacts(IdAgent, this.IdAccount, this.IdAccountGroup, Mode, IdContacts);
        }

        public override List<MyPortfolioUser> GetPortfolioUsers()
        {
            return LeadController.GetPortfolioUser(Website, IdAccount, IdAccountGroup);
        }

        public override LeadRouting GetLeadRouting()
        {
            LeadRouting lRouting = LeadController.GetLeadRouting(IdAccount, IdAccountGroup);
            if (lRouting.RoutingAgentList.Count > 0)
            {
                foreach(string id in lRouting.RoutingAgentList)
                {
                    var a = Agents.FirstOrDefault(A => id == A.AgentId);
                    if (a != null) lRouting.Agents.Add(a);
                }
            }
            return lRouting;
        }

        public override Lead GetLead(int IdLead)
        {
            bool createSickOfficeEnvironment = Configuration.GetBool("allowAgentAccessBrokerContacts");
            Lead lead = LeadController.GetLead(IdLead, this.Token, createSickOfficeEnvironment ? "Y":"N") ;
            if(lead!=null)
            {
                AgentInfo agentInfo = LeadManagementHelper.AgentLookupById(this.Agents, lead.IdAgent);
                lead.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
            }
            return lead;
        }
        protected override List<AgentInfo> GetAgents()
        {
            return GetDBAgents();
            //return GetAgentsByBrokerEndecaId(this.LoginUserEndecaId);
        }

        protected override List<AgentInfo> GetBrokerAgents()
        {
            return GetDBAgents();
            //return GetAgentsByBrokerEndecaId(this.LoginUserEndecaId);
        }
        public override List<AgentInfo> GetRegisteredAgents()
        {
            return GetDBAgents(null, true);
            //return GetAgentsByBrokerEndecaId(this.LoginUserEndecaId);
        }
        


        #endregion
    }


    public class LeadRouting
    {
        public List<string> RoutingAgentList { get; set; }
        public bool Active { get; set; }
        public int RoutingMode { get; set; }
        public List<AgentInfo> Agents { get; set; }
        public LeadRouting()
        {
            RoutingAgentList = new List<string>();
            Active = true;
            RoutingMode = 0;
            Agents = new List<AgentInfo>();
        }
        public LeadRouting(DataRow Record)
        {
            string list = Convert.ToString(Record["RoutingAgentList"]);
            RoutingAgentList = String.IsNullOrEmpty(list) ? new List<string>() : new List<string>(list.Split(','));
            Active = Convert.ToChar(Record["Active"]) != 'N';
            RoutingMode = Convert.ToInt32(Record["RoutingMode"]);
            Agents = new List<AgentInfo>();
        }
    }

    
}

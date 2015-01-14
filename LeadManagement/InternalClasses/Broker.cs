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
        public Broker(int IdAccountGroup, int IdAccount, string UserEmail, string Token, string UserFacebookUrl, string UserTwitterUrl, string UserLinkedInUrl, Website Website, RecordType RecordType, string FileServiceUrl, string FeatureConfiguration, string GoogleSyncConfiguration, bool GoogleSyncEnabled)
            : base(IdAccountGroup, IdAccount.ToString(), IdAccount, UserEmail, Token, UserFacebookUrl, UserTwitterUrl, UserLinkedInUrl, Website, RecordType, FileServiceUrl, FeatureConfiguration, GoogleSyncConfiguration, GoogleSyncEnabled)
        {
        }
        #endregion

        #region Overrides

        public override ProcessActionResult GetLeads(int Mode, string IdLeads)
        {
            return LeadController.GetLeads(null, this.IdAccount, this.IdAccountGroup, Mode, IdLeads);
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
                    lRouting.Agents.Add(Agents.FirstOrDefault(A => id == A.AgentId));
                }
            }
            return lRouting;
        }

        public override Lead GetLead(int IdLead)
        {
            Lead lead = LeadController.GetLead(IdLead, Token);
            if(lead!=null)
            {
                AgentInfo agentInfo = LeadManagementHelper.AgentLookupById(this.Agents, lead.IdAgent);
                lead.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
            }
            return lead;
        }
        protected override List<AgentInfo> GetAgents()
        {
            return GetAgentsByBrokerEndecaId(this.LoginUserEndecaId);
        }
        protected override List<AgentInfo> GetBrokerAgents()
        {
            return GetAgentsByBrokerEndecaId(this.LoginUserEndecaId);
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

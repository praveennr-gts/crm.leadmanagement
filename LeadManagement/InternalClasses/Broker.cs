using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadCore.Exceptions;


namespace Gabriels.CRM.LeadManagement
{
    public class Broker : LoginUser
    {

        public string IdBroker { get; set; }
        private Dictionary<string, string> _EneBroker { get; set; }

        /// <summary>
        /// calls Endeca and checks if Agent exists in Endeca
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public bool Exists()
        {
            return _EneBroker.Count > 0;
        }


        private Website _Website;

        public int IdWebsite { get { return _Website.IdWebsite; } }
        public string WebsiteUrl { get { return _Website.WebsiteUrl; } }

        public int IdAccountGroup
        {
            get { return !_EneBroker.ContainsKey("IdAccountGroup") ? -1 : Convert.ToInt32(_EneBroker["IdAccountGroup"]); }
        }
        public int IdAccount
        {
            get { return !_EneBroker.ContainsKey("IdAccount") ? -1 : Convert.ToInt32(_EneBroker["IdAccount"]); }
        }

        public string BrokerName
        {
            get { return !_EneBroker.ContainsKey("BrokerName") ? "" : Convert.ToString(_EneBroker["BrokerName"]); }

        }

        /// <summary>
        /// EndecaBrokerId
        /// </summary>
        public string EndecaBrokerId { get; set; }

        public Broker(int IdAccount, Website Website)
        {
            _Website = Website;
            string EndecaAccountId = String.Format("{0}-b-{1}", this.IdWebsite, IdAccount);                       
            EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
            _EneBroker = EndecaUtility.GetRecordBySearchTerm(EndecaAccountId, "IdListing", RecordType.Broker);
        }

        public List<Agent> GetAgents()
        {
            List<Agent> agents = new List<Agent>();
            if (this.Exists())
            {
                EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
                List<Dictionary<string, string>> eneResult = EndecaUtility.GetBrokerAgents(this.IdBroker, new List<string>
                                                                 {
                                                                     "AdvertiserListingURL",
                                                                     "AdvertiserName",
                                                                     "Agent1Email",
                                                                     "Agent1Email2",
                                                                     "Agent1Name",
                                                                     "Agent1Phone1",
                                                                     "Agent1Phone2",
                                                                     "Agent1Photo",
                                                                     "AgentActiveListingsCount",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdAgentForeignKey",
                                                                     "IdBroker",
                                                                     "IdClient",
                                                                     "IdListing"
                                                                 });

                agents.AddRange(eneResult.Select(ENERecord => new Agent(ENERecord, _Website)));

            }
            return agents;
        }

        public List<Lead> GetLeads()
        {
            return LeadController.GetLeadsByBrokerId(this.IdBroker, this.IdAccountGroup);
        }

        public string GetName()
        {
            return this.BrokerName;
        }

        public List<Listing> GetListings()
        {
            return ListingController.GetListingsByBrokerId(this.EndecaBrokerId);
        }

    }

}

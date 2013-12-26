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
    public class Broker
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

        /// <summary>
        /// IdWebsite
        /// </summary>
        public int IdWebsite { get; set; }

        /// <summary>
        /// EndecaBrokerId
        /// </summary>
        public string EndecaBrokerId { get; set; }

        public Broker(string ID, int WebsiteId)
        {
            EndecaBrokerId = String.Format("{0}-b-{1}", WebsiteId, ID);
            IdBroker  = ID;
            IdWebsite = WebsiteId;
            EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
            _EneBroker = EndecaUtility.GetRecord(EndecaBrokerId);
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

                agents.AddRange(eneResult.Select(ENERecord => new Agent(ENERecord, this.IdWebsite)));

            }
            return agents;
        }
    }

}

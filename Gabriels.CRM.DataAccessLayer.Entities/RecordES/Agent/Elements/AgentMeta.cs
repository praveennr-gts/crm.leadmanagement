using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentMeta : AgentBrokerMetaBase
    {
        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("alias")]
        public string Alias { get; set; }

        [JsonProperty("contact")]
        public new AgentContact Contact
        {
            get { return base.Contact as AgentContact; }
            set { base.Contact = value; }
        }

        [JsonProperty("managedOffices")]
        public string[] ManagedOffices { get; set; }

        [JsonProperty("socialMedia")]
        public SocialMedia SocialMedia { get; set; }

        [JsonProperty("listings")]
        public new AgentListings Listings
        {
            get { return base.Listings as AgentListings; }
            set { base.Listings = value; }
        }

        public AgentMeta()
        {
            Listings = new AgentListings();
            Contact =  new AgentContact();
        }
    }
}
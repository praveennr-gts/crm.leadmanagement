using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract
{
    public abstract class AgentBrokerListingsBase
    {
        [JsonProperty("active")]
        public ListingCount Active { get; set; }

        [JsonProperty("rented")]
        public ListingCount Rented { get; set; }

        [JsonProperty("openHouses")]
        public ListingCount OpenHouses { get; set; }

        [JsonProperty("vacationRentals")]
        public ListingCount VacationRentals { get; set; }

    }
}
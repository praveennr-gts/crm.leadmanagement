using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract
{
    public abstract class AgentBrokerContactBase
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phones")]
        public Phone[] Phones { get; set; }

        [JsonProperty("fax")]
        public string Fax { get; set; }
    }
}
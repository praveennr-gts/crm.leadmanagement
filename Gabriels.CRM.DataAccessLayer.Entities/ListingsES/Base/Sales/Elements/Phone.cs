using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class Phone
    {
        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }

    public class PhoneType
    {
        public const string Primary = "primary";
        public const string Secondary = "secondary";
        public const string Office = "office";
        public const string Broker = "broker";
        public const string Home = "home";
        public const string Mobile = "mobile";
    }
}
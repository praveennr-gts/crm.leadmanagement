using Newtonsoft.Json;

namespace Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite
{
	public class Mls
	{
		[JsonProperty(PropertyName = "idMls")] 
		public int IdMls { get; set; }

		[JsonProperty(PropertyName = "name")] 
		public string Name { get; set; }
	}
}

using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class RenterESInfo : BasePreferenceESInfo
	{
		[JsonProperty("budget")]
		public decimal? Budget { get; set; }
	}
}
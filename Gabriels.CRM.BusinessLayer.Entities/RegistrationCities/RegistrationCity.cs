using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.RegistrationCities
{
	public class RegistrationCity : IBusinessEntity
	{
		public int IdCity { get; set; }
		public string DisplayName { get; set; }
		public bool IdMLSEnabled { get; set; }
		public bool EmailEnabled { get; set; }
	}
}

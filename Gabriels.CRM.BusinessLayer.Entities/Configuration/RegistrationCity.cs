using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class RegistrationCity : IBusinessEntity
	{
		public int IdAccountGroup { get; set; }
		public int IdAccount { get; set; }
		public int IdCity { get; set; }
		public string DisplayName { get; set; }
		public bool IdMLSEnabled { get; set; }
		public bool EmailEnabled { get; set; }
	}
}

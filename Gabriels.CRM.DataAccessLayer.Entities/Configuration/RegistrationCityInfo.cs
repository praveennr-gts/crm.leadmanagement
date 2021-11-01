namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class RegistrationCityInfo
	{
		public int IdAccountGroup { get; set; }
		public int IdAccount { get; set; }
		public int IdCity { get; set; }
		public string DisplayName { get; set; }
		public bool IdMLSEnabled { get; set; }
		public bool EmailEnabled { get; set; }
	}
}

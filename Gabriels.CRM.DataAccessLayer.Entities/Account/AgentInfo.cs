using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	public class AgentInfo : IEntity
	{
		public string IdAppUser { get; set; }
		public string IdAgent { get; set; }
		public string AgentName { get; set; }
		public string AgentPhonePrimary { get; set; }
		public string AgentPhoneOffice { get; set; }
		public string AgentPhoto { get; set; }
		public string AgentDecodeSpokenLanguages { get; set; }
		public string ProfileImageUrl { get; set; }
		public string AgentEmail { get; set; }
	}
}
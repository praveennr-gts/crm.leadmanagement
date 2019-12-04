using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class Agent : IBusinessEntity
	{
		public int IdAppUser { get; set; }
		public int IdAccountGroup { get; set; }
		public int IdAccount { get; set; }
		public string IdAgent { get; set; }
		public string AccountHierarchy { get; set; }
		public string AgentName { get; set; }
		public string AgentPhonePrimary { get; set; }
		public string AgentPhoneOffice { get; set; }
		public string AgentPhoto { get; set; }
		public string AgentDecodeSpokenLanguages { get; set; }
		public string ProfileImageUrl { get; set; }
		public string AgentEmail { get; set; }
	}
}
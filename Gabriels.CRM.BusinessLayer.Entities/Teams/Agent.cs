namespace Gabriels.CRM.BusinessLayer.Entities.Teams
{
	public class Agent
	{
		public string AgentName { get; set; }
		public string AgentId { get; set; }
		public string Email { get; set; }
		public string Token { get; set; }
		public string IdTeam { get; set; }
		public string TeamName { get; set; }
		public bool IsTeamLeader { get; set; }
		public string AgentDecodeSpokenLanguages { get; set; }
		public bool Active { get; set; }
		public int IdAppUser { get; set; }
	}
}

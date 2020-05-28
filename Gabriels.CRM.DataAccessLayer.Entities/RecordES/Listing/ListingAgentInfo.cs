using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing
{
	public class ListingAgentInfo : IEntity
	{
		public string AgentName { get; set; }
		public string AgentId { get; set; }
		public string Email { get; set; }
		public int IdTeam { get; set; }
		public string TeamName { get; set; }
		public bool IsTeamLeader { get; set; }
		public string AgentDecodeSpokenLanguages { get; set; }

		public string AddressStreet { get; set; }
		public string AddressCity { get; set; }
		public string AddressState { get; set; }
		public string AddressCountry { get; set; }
		public string AddressZip { get; set; }

		public int IdWebsite { get; set; }
		public string AgentPhoto { get; set; }
		public string AgentEmail { get; set; }

		public string AgentPhonePrimary { get; set; }
		public string AgentPhoneOffice { get; set; }
		public string AgentPhoneMobile { get; set; }
		public string AgentPhoneBroker { get; set; }

		public string AgentUrl { get; set; }
		public string AgentOfficeAccountWebsiteUrl { get; set; }
		public string AgentProfile { get; set; }
		public string AgentTitle { get; set; }
		public string AgentDestination { get; set; }

		public string AgentAddressHTML { get; set; }
		public string AgentAddress { get; set; }
		public string AgentAddressStreet { get; set; }
		public string AgentAddressCity { get; set; }
		public string AgentAddressState { get; set; }
		public string AgentAddressCountry { get; set; }
		public string AgentAddressZip { get; set; }
		public string AgentFax { get; set; }
		public string AgentDesignation { get; set; }

		public string FacebookUrl { get; set; }
		public string TwitterUrl { get; set; }
		public string LinkedInUrl { get; set; }
		public string InstagramUrl { get; set; }
		public string YoutubeUrl { get; set; }

		public string AgentNameFirst { get; set; }
		public string AgentNameLast { get; set; }
		public string BrokerName { get; set; }
		public string BrokerOfficeName { get; set; }
		public string BrokerPhone { get; set; }
		public string BrokerEmail { get; set; }
		public string MobileAppCode { get; set; }
	}
}

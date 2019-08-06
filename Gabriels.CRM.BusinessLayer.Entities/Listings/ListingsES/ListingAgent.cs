using System;
using System.Data;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES
{
	public class ListingAgent
	{
		public string AgentName { get; set; }
		public string AgentId { get; set; }
		public string Email { get; set; }
		public int IdTeam { get; set; }
		public string TeamName { get; set; }
		public bool IsTeamLeader { get; set; }
		public string AgentDecodeSpokenLanguages { get; set; }

		public int IdWebsite { get; set; }
		public string AgentPhoto { get; set; }
		public string AgentEmail { get; set; }

		public string AgentPhonePrimary { get; set; }
		public string AgentPhoneOffice { get; set; }
		public string AgentPhoneMobile { get; set; }

		public string AgentUrl { get; set; }
		public string AgentProfile { get; set; }
		public string AgentTitle { get; set; }
		public string AgentDestination { get; set; }
		public string AgentAddressHTML { get; set; }

		public string AddressStreet { get; set; }
		public string AddressCity { get; set; }
		public string AddressState { get; set; }
		public string AddressCountry { get; set; }
		public string AddressZip { get; set; }
		public string AgentFax { get; set; }
		public string AgentDesignation { get; set; }


		public string BrokerAddress1 { get; set; }
		public string BrokerAddressCity { get; set; }
		public string BrokerAddressState { get; set; }
		public string BrokerAddressCountry { get; set; }
		public string BrokerAddressZip { get; set; }

		public string FacebookUrl { get; set; }
		public string TwitterUrl { get; set; }
		public string LinkedInUrl { get; set; }
		public string InstagramUrl { get; set; }

		public ListingAgent()
		{
		}
		public ListingAgent(DataRow Record)
		{
			AgentName = (Record.Table.Columns.Contains("AgentName")) ? Convert.ToString(Record["AgentName"]) : "";
			AgentId = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
			TeamName = "";
			IdTeam = (Record.Table.Columns.Contains("IdTeam")) ? Convert.ToInt16(Record["IdTeam"]) : 0;
			Email = (Record.Table.Columns.Contains("AgentEmail")) ? Convert.ToString(Record["AgentEmail"]) : "";
			IsTeamLeader = (Record.Table.Columns.Contains("IsTeamLeader")) && Convert.ToString(Record["IsTeamLeader"]) == "Y";
			AgentDecodeSpokenLanguages = (Record.Table.Columns.Contains("AgentDecodeSpokenLanguages")) ? Convert.ToString(Record["AgentDecodeSpokenLanguages"]) : "";
			IdWebsite = (Record.Table.Columns.Contains("IdWebsite")) ? Convert.ToInt16(Record["IdWebsite"]) : 0;
			AgentPhoto = (Record.Table.Columns.Contains("AgentPhoto")) ? Convert.ToString(Record["AgentPhoto"]) : "";
			AgentEmail = (Record.Table.Columns.Contains("AgentEmail")) ? Convert.ToString(Record["AgentEmail"]) : "";
			AgentPhonePrimary = (Record.Table.Columns.Contains("AgentPhonePrimary")) ? Convert.ToString(Record["AgentPhonePrimary"]) : "";
			AgentPhoneOffice = (Record.Table.Columns.Contains("AgentPhoneOffice")) ? Convert.ToString(Record["AgentPhoneOffice"]) : "";
			AgentPhoneMobile = (Record.Table.Columns.Contains("AgentPhoneMobile")) ? Convert.ToString(Record["AgentPhoneMobile"]) : "";
			AgentFax = (Record.Table.Columns.Contains("AgentFax")) ? Convert.ToString(Record["AgentFax"]) : "";
			AgentUrl = (Record.Table.Columns.Contains("AgentUrl")) ? Convert.ToString(Record["AgentUrl"]) : "";
			AgentProfile = (Record.Table.Columns.Contains("AgentProfile")) ? Convert.ToString(Record["AgentProfile"]) : "";
			AgentTitle = (Record.Table.Columns.Contains("AgentTitle")) ? Convert.ToString(Record["AgentTitle"]) : "";
			AgentDestination = (Record.Table.Columns.Contains("AgentDestination")) ? Convert.ToString(Record["AgentDestination"]) : "";
			AgentAddressHTML = (Record.Table.Columns.Contains("AgentAddressHTML")) ? Convert.ToString(Record["AgentAddressHTML"]) : "";
			AddressStreet = (Record.Table.Columns.Contains("BrokerAddress1")) ? Convert.ToString(Record["BrokerAddress1"]) : "";
			AddressCity = (Record.Table.Columns.Contains("BrokerAddressCity")) ? Convert.ToString(Record["BrokerAddressCity"]) : "";
			AddressState = (Record.Table.Columns.Contains("BrokerAddressState")) ? Convert.ToString(Record["BrokerAddressState"]) : "";
			AddressCountry = (Record.Table.Columns.Contains("BrokerAddressCountry")) ? Convert.ToString(Record["BrokerAddressCountry"]) : "";
			AddressZip = (Record.Table.Columns.Contains("BrokerAddressZip")) ? Convert.ToString(Record["BrokerAddressZip"]) : "";
			AgentDesignation = (!Record.Table.Columns.Contains("AgentDesignation") || Record["AgentDesignation"] is DBNull) ? "" : Convert.ToString(Record["AgentDesignation"]);

			BrokerAddress1 = (!Record.Table.Columns.Contains("BrokerAddress1") || Record["BrokerAddress1"] is DBNull) ? "" : Convert.ToString(Record["BrokerAddress1"]);
			BrokerAddressCity = (!Record.Table.Columns.Contains("BrokerAddressCity") || Record["BrokerAddressCity"] is DBNull) ? "" : Convert.ToString(Record["BrokerAddressCity"]);
			BrokerAddressState = (!Record.Table.Columns.Contains("AgentDesignation") || Record["AgentDesignation"] is DBNull) ? "" : Convert.ToString(Record["AgentDesignation"]);
			BrokerAddressCountry = (!Record.Table.Columns.Contains("AgentDesignation") || Record["AgentDesignation"] is DBNull) ? "" : Convert.ToString(Record["AgentDesignation"]);
			BrokerAddressZip = (!Record.Table.Columns.Contains("AgentDesignation") || Record["AgentDesignation"] is DBNull) ? "" : Convert.ToString(Record["AgentDesignation"]);

			FacebookUrl = (!Record.Table.Columns.Contains("FacebookUrl") || Record["FacebookUrl"] is DBNull) ? "" : Convert.ToString(Record["FacebookUrl"]);
			TwitterUrl = (!Record.Table.Columns.Contains("TwitterUrl") || Record["TwitterUrl"] is DBNull) ? "" : Convert.ToString(Record["TwitterUrl"]);
			LinkedInUrl = (!Record.Table.Columns.Contains("LinkedInUrl") || Record["LinkedInUrl"] is DBNull) ? "" : Convert.ToString(Record["LinkedInUrl"]);
			InstagramUrl = (!Record.Table.Columns.Contains("InstagramUrl") || Record["InstagramUrl"] is DBNull) ? "" : Convert.ToString(Record["InstagramUrl"]);
		}
	}
}